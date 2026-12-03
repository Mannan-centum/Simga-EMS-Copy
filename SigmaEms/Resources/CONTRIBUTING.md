# SigmaEms � Inito Product Knowledge Base

## Overview

The **Inito** product is a medical diagnostic device manufactured on the SigmaEms production line. It consists of a PCBA (main board), camera module, optical sub-assembly (OSA), base cover, battery, and battery cover. Production is tracked via QR code scanning at each station, with automated stage-out through the Sigma EMS system.

The primary production form is **`InitoTestLogCapture.vb`** � a code-only WinForms form (no designer file) that handles QR scanning, test result evaluation, subassembly marriage, validation checks, and automated stage-out at every station.

---

## Production Flow (Station Sequence)

```
Camera QC ? Assembly (PCBA QC) ? Pre-EOL ? Manual QC 1 ? EOL ? Manual QC 2 ? Battery Cap Laser Etch ? Packaging
```

### Station-to-Stage Mapping

| Station Code | Stage Name (in DB) | Op Seq | Description |
|---|---|---|---|
| `camera` | Camera QC | � | Camera module incoming QC. Data stored in `Tbl_InitoIWRTestLogs` (raw QR in `QRData` column, timestamp in `EventStamp`). No stage-out � log only. |
| `assembly` | PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN | 320 | PCBA assembly + functional test. **Marries:** power board (`_PB`), SIB (`_SIB`), SSB (`_SSB`), camera (`CAM`). Main board serial = `parsed.ComponentId`. **Validates:** all 4 PCB serials share the same vendor prefix (check #7). |
| `preeol` | PRE EOL+QR SCANNING | 350 | Pre end-of-line test. **Marries:** OSA (`IN1NG001-005`), base cover (`BASE -SENSOR TRACKER`). Main board serial = `mappedQR("pcba")`. **Validates:** NG board (`main_board`) matches main board prefix+sequence (check #8). |
| `preeolqc` | MANUAL QC 1 | 360 | Manual visual QC. Supports **multi-select failure categories** via `MultiSelectDropdown`. No subassembly marriage. |
| `eol` | EOL + QR SCANNING | 390 | End-of-line test. No subassembly marriage. |
| `eolqc` | MANUAL QC 2 | 400 | Second manual QC. Supports **multi-select failure categories**. No subassembly marriage. |
| `packaging` | BATTERY PLACE & FIRM WARE FLASHING | 410 | Final packaging + firmware flash. **Marries:** battery (`Battery QR CODE`). Also validates battery cover match. |

> **Important � Stage Prefix Convention:** The `stationAndStagemap` in code stores values with the operation sequence prefix (e.g. `"320-PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN"`), but the `WorkOrderOperations.Stage` column in the database stores **only the stage name** without the prefix (e.g. `"PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN"`). Any function querying the `Stage` column must strip the prefix first using `stage.Substring(stage.IndexOf("-") + 1)`.

---

## QR Data Format

The Inito QR is a **comma-separated string** with 21 fields. Each station's test system generates a QR containing the full component tree:

| Index | Field Name | Example | Notes |
|---|---|---|---|
| 0 | `version` | `v1` | QR format version |
| 1 | `uuid` | `a1b2c3d4-...` | Unique identifier for this scan event |
| 2 | `station_type` | `camera`, `assembly`, `preeol`, etc. | Station that generated the QR |
| 3 | `created_at` | `2026-03-06 08:15:00` | Timestamp of the test |
| 4 | `status` | `PASS` or `FAIL` | Test result from the external test system |
| 5 | `component_id` | `CEN2604IW00003` | Primary DUT identifier � camera serial at camera station, main board serial at assembly |
| 6 | `camera` | Camera serial | Camera module serial number |
| 7 | `qc_camera` | QC camera serial | Camera used for QC inspection |
| 8 | `main_board` | Main board serial | |
| 9 | `power_board` | Power board serial | Subassembly linked at assembly |
| 10 | `strip_illumination_board` | SIB serial | Subassembly linked at assembly |
| 11 | `strip_side_board` | SSB serial | Subassembly linked at assembly |
| 12 | `pcba` | PCBA serial | **Key field** � main board serial used for stage-out at all stations except assembly |
| 13 | `osa` | OSA serial | Subassembly linked at preeol |
| 14 | `base_cover` | Base cover serial | Subassembly linked at preeol |
| 15 | `reserved_1` | (unused) | |
| 16 | `eol_device` | EOL device ID | |
| 17 | `reserved_2` | (unused) | |
| 18 | `battery` | Battery serial | Subassembly linked at packaging |
| 19 | `device` | Device ID | Used at packaging to trace back to preeol QR |
| 20 | `serial_number` | Customer serial | |

### How the Main Board Serial Is Resolved at Each Station

The main board serial number is the anchor for all stage-out operations. Different stations resolve it differently because the QR content varies by station:

| Station | Main Board Resolved From | Why |
|---|---|---|
| `assembly` | `parsed.ComponentId` (QR index 5) | At assembly, the scanned QR's component_id IS the main board |
| `preeol` | `mappedQR("pcba")` (QR index 12) | The preeol QR carries the PCBA serial directly |
| `eol` / `eolqc` / `preeolqc` | Lookup: `GetLatestQrByTokenAndStation(componentId, "preeol,")` ? then `mappedQR("pcba")` | These stations scan a device-level QR; the PCBA must be traced back through the preeol QR |
| `packaging` | Lookup: `GetLatestQrByTokenAndStation(device, "preeol,")` ? then `mappedQR("pcba")` | Packaging scans a device QR with battery info; PCBA traced via device ? preeol chain |

---

## InitoTestLogCapture � Complete Scan Flow

### Two Scan Modes

**CASE 1: Full QR Scanned** (input contains `,`)
- Parses the QR ? validates station match ? inserts log ? checks blocked status ? evaluates pass/fail ? executes station-specific stage-out

**CASE 2: DUT Identifier Only** (no commas)
- Looks up latest QR via `GetLatestQrByToken()` ? displays status and components (read-only, no stage-out)

### Full QR Processing Flow (CASE 1)

```
1. Parse QR ? extract station_type, component_id, status
2. Station mismatch check ? abort if QR station ? selected station
3. Insert into test log (InsertInitoLogs) ? catch duplicate (SqlException 2627/2601)
4. Resolve main board serial (varies by station � see table above)
5. BLOCKED CHECK ? mySig.BlockedSerialNb(mainBoardSerial) ? abort if blocked
6. Get pass/fail status ? mySig.IsLatestPassInitoNG(componentId, station)
7. If Nothing ? "NOT TESTED" (no stage-out)
8. If True (PASS) ? run station-specific PASS logic
9. If False (FAIL) ? run station-specific FAIL logic
```

### Station-Specific PASS Logic

#### Assembly (PASS)
```
1. Get subassembly list from clsAutoStageOut.getsubassembilesList()
2. Map QR fields to subassemblies: power_board?_PB, SIB?_SIB, SSB?_SSB, camera?CAM
3. CAMERA QC CHECK ? IsLatestPassInitoNG(cameraSerial, "camera")
   - Nothing ? "CAMERA HAS NO TEST LOG" ? abort
   - False ? "CAMERA FAILED AT CAMERA QC" ? abort
4. SUBASSEMBLY ALREADY-LINKED CHECK ? for each of: power_board, SIB, SSB, camera
   - If linked to different board ? block current board ? abort
5. Stage-out: updatePassFailInitoNG(componentId, "P", uuid, subassemblies)
```

#### Pre-EOL (PASS)
```
1. Get subassembly list, map: osa?IN1NG001-005, base_cover?BASE -SENSOR TRACKER
2. SUBASSEMBLY ALREADY-LINKED CHECK ? for OSA and base cover
3. Handle rejection flow if WIP stage contains "[" and "]"
4. Stage-out: updatePassFailInitoNG(pcba, "P", uuid, subassemblies)
```

#### EOL / EOLQC / PREEOLQC (PASS)
```
1. Trace back to preeol QR to get pcba serial
2. If in rejection flow (WIP stage contains "[...]"):
   - DoPassStageOutForRejectionFlow ? advance rejection flow
3. Else: normal stage-out via updatePassFailInitoNG(pcba, "P", uuid)
```

#### Packaging (PASS)
```
1. Extract battery, battery_cover (component_id), device from QR
2. Trace device ? preeol QR ? get pcba
3. Map battery to "Battery QR CODE" subassembly
4. SUBASSEMBLY ALREADY-LINKED CHECK ? for battery
5. BATTERY COVER MISMATCH CHECK ? getParentSerialNumberForSubAssemblySerialNumber(batterycover)
   must match current pcba
6. Stage-out: updatePassFailInitoNG(pcba, "P", uuid, subassemblies)
```

### Station-Specific FAIL Logic

#### PREEOLQC / EOLQC (FAIL) � Multi-Select Flow
```
1. Store QR as _pendingFailQr
2. Show failure category panel (BtnSelectFailures + BtnConfirmFail)
3. Operator clicks "Select Failure Categories..." ? opens MultiSelectDropdown
4. Operator selects one or more categories ? clicks "Confirm FAIL"
5. BtnConfirmFail_Click:
   a. BLOCKED CHECK on pcba
   b. EXCESSIVE FAIL CHECK (?3 at this stage ? auto-block)
   c. Stage-out: updatePassFailInitoNG(pcba, "F", uuid, Nothing, defectCodes, locations, details)
   d. Each selected category becomes a separate defect code entry
```

#### All Other Stations (FAIL)
```
1. EXCESSIVE FAIL CHECK ? GetFailCountForStageInitoNG(pcba, stage)
   - If ? 3 ? AppendBlockedSerialNb + InsertBlockedUnblockedSN ? abort
2. Stage-out: updatePassFailInitoNG(pcba/componentId, "F", uuid)
```

---

## Validation & Safety Controls (Detailed)

### 1. Blocked Serial Number Check
- **When:** After QR insert, before any pass/fail logic � at every station
- **How:** `mySig.BlockedSerialNb(mainBoardSerial)` returns a `DataTable`. If `Rows.Count > 0` ? board is blocked
- **Effect:** Shows stop message, aborts scan entirely. Board cannot stage out in either PASS or FAIL direction
- **Unblock:** Supervisor must use `FrmBlockUnblock` to remove the block
- **Why added:** Previously, fixing a duplicate marry and re-scanning would bypass the block � the board would stage out as if it was never blocked

### 2. Camera QC Pass Verification (Assembly only)
- **When:** During assembly PASS, after subassembly mapping but before stage-out
- **How:** Extracts camera serial from `mappedQR("camera")` or `mappedQR("qc_camera")`, then calls `IsLatestPassInitoNG(cameraSerial, "camera")`
- **Three outcomes:**
  - Camera serial missing from QR ? `"NO CAMERA SERIAL IN QR"` ? abort
  - `Nothing` (no test log exists) ? `"CAMERA HAS NO TEST LOG"` ? abort
  - `False` (latest status is FAIL) ? `"CAMERA FAILED AT CAMERA QC"` ? abort
  - `True` ? proceed

### 3. Subassembly Already-Linked Check (Assembly, Pre-EOL, Packaging)
- **When:** During PASS, after subassembly list is built but before stage-out
- **How:**
  1. `isSubAssySlNbAlreadyExist(subassySerial)` � pre-check guard (skip if never linked)
  2. `getParentSerialNumberForSubAssemblySerialNumber(subassySerial)` � get existing parent
  3. If parent ? current main board ? **block current board** via `AppendBlockedSerialNb` + `InsertBlockedUnblockedSN`
- **Checked subassemblies by station:**
  - Assembly: power_board, strip_illumination_board, strip_side_board, qc_camera
  - Pre-EOL: osa, base_cover
  - Packaging: battery
- **All QR field accesses use `ContainsKey` guard** to prevent `KeyNotFoundException`

### 4. Excessive Fail Auto-Block (All stations)
- **When:** During FAIL, before `updatePassFailInitoNG`
- **How:** `GetFailCountForStageInitoNG(pcba, stage)` counts `PassFail = 'F'` records in `WorkOrderOpSerialNbs` joined with `WorkOrderOperations` for that specific stage
- **Threshold:** ? 3 fails at the **same stage** (not across all stages)
- **Effect:** Auto-blocks the board, shows stop message
- **Critical implementation detail:** The stage parameter comes from `stationAndStagemap` which includes the op-seq prefix (e.g. `"320-PCBA QC+..."`). The function must strip this prefix before querying because `WorkOrderOperations.Stage` stores only the stage name

### 5. Battery Cover Mismatch (Packaging only)
- **When:** During packaging PASS, after subassembly mapping
- **How:** `getParentSerialNumberForSubAssemblySerialNumber(batterycover)` must equal `mappedQR("pcba")`
- **Effect:** Mismatch ? shows error, aborts stage-out (does NOT auto-block � this is a correctable mismatch, not a fraud scenario)

### 6. Station Mismatch Check
- **When:** First check after QR parse
- **How:** QR `station_type` (index 2) must match `CmbStation.Text`
- **Effect:** `"WRONG STATION"` ? abort

### 7. PCBA QC Mixed-Vendor Check (Assembly only)
- **When:** During assembly PASS, after the 4 board serials are captured, before the WIP-closed check
- **Why:** All 4 PCBs of a unit must come from the **same PCB vendor**. The vendor is encoded in the first 3 chars of each board serial (`CEN` / `HSX` / `WON` / `SUN`) - see Work Order release Flow A below.
- **How:** Compares `PcbVendorPrefix()` (first 3 chars) of `pcba` (MB), `power_board`, `strip_illumination_board`, `strip_side_board`. Empty board fields are skipped.
- **Effect:** Any populated board with a different vendor prefix ? `"MIXED PCB VENDOR"` + message `"Please use the same PCB vendor for all units."` ? abort (no stage-out)

### 8. NG-to-Main Board Match (Pre-EOL only)
- **When:** During pre-EOL PASS, after `osaVal`/`bcVal` are captured, before the WIP-closed check
- **Why:** The NG board married to a main board must be the matching pair (e.g. Main `CEN2622MB00001` ? NG `CEN2622NG00001`).
- **How:** Main = `mappedQR("pcba")` (the serial sent to `updatePassFailInitoNG`), NG = `mappedQR("main_board")`. Serial layout is 14 chars `[VENDOR:3][YYWW:4][TYPE:2][SEQ:5]`. Compares prefix `Left(s,7)` and sequence `Right(s,5)`; the 2-char type segment (`MB` vs `NG`) is expected to differ and is ignored. Skipped if the NG field is empty or either serial is shorter than 12 chars.
- **Effect:** Mismatch ? `"NG/MAIN BOARD MISMATCH"` ? abort (no stage-out, no auto-block - correctable)

### 7. Duplicate Scan Detection
- **When:** During `InsertInitoLogs(qr)` call
- **How:** Database unique constraint throws `SqlException` with error number 2627 or 2601
- **Effect:** `"DUPLICATE SCAN"` ? abort

---

## Stage-Out Engine (`clsAutoStageOut`)

### Constructor
```vb
Public Sub New(ByVal Move_To_Debug_Or_Rework As String, ByVal _technology As String)
```
- **PASS path:** `New clsAutoStageOut("", "")` � no rework routing
- **FAIL path:** `New clsAutoStageOut("Rework", "")` � routes to rework
- Always call `openConnection()` after construction

### Key Method: `updatePassFailInitoNG`
```vb
Public Sub updatePassFailInitoNG(
    slnb As String,           ' Main board serial number
    passFail As String,       ' "P" or "F"
    remarks As String,        ' UUID from QR
    Optional subassemblies As Dictionary(Of String, String) = Nothing,
    Optional defectCode As List(Of String) = Nothing,
    Optional componentLocation As List(Of String) = Nothing,
    Optional defectDetail As List(Of String) = Nothing
)
```
- Creates or updates `WorkOrderOpSerialNbs` record
- Links subassemblies via `WorkOrderOpSerialNbSubAssemblies`
- Creates rejection records via `WorkOrderOpSerialNbRejections`
- Advances WIP stage via `WorkOrderSerialNos.WipStage`

### Rejection Flow
When `wipstage` contains `[` and `]`, the serial is in a rejection flow:
1. `GetRejectionFlowId(pcba)` ? get current rejection flow ID
2. `GetRejectionFlowRejectCount(id)` ? get reject count
3. `DoPassStageOutForRejectionFlow(id, count)` ? pass stage-out within flow
4. Check for next rejection flow step or exit

---

## Database Tables

| Table | Purpose |
|---|---|
| `Tbl_InitoIWRTestLogs` | Raw camera QC logs. `QRData` = full CSV string, `EventStamp` = scan time |
| `Tbl_InitoTestLogs` | All station QR inserts via `InsertInitoLogs()`. Has unique constraint for duplicate detection |
| `Tbl_InitoDailyOutput` | Daily shift-wise production report (online + offline stages) |
| `WorkOrderOpSerialNbs` | Stage-out records: pass/fail, reject count, operator, OutDateTime |
| `WorkOrderOpSerialNbs_Temp` | Temp stage-out records for online counting in daily tracker |
| `WorkOrderOperations` | Stage definitions per work order. `Stage` column = stage name WITHOUT op-seq prefix |
| `WorkOrderSerialNos` | WIP tracking. `WipStage` = full prefixed stage (e.g. `"320-PCBA QC+..."`) |
| `WorkOrderOpSerialNbSubAssemblies` | Parent ? sub-assembly serial number links |
| `WorkOrderOpSerialNbRejections` | Defect records: defect code, component location, reject group number |
| `BlockedSerialNumbers` | Currently blocked serials with stage and remarks |
| `Tbl_BlockedUnblockedSN` | Audit trail: who blocked/unblocked, when |
| `MasterList` | `InitoNGOfflineStages` column for daily tracker offline stage names |
| `Tbl_ProgramSpecifics` | Config: shift targets, feature flags |

---

## Key SigmaDataHandler Functions (Inito-specific)

| Function | Returns | Purpose |
|---|---|---|
| `IsLatestPassInitoNG(componentId, station)` | `Boolean?` | Latest pass/fail for a component at a station. `Nothing` = not tested |
| `InsertInitoLogs(qr)` | void | Inserts raw QR. Throws SqlException 2627/2601 on duplicate |
| `GetLatestQrByTokenAndStation(token, station)` | `String` | Latest full QR string for a DUT at a station prefix (e.g. `"preeol,"`) |
| `GetLatestQrByToken(token)` | `String` | Latest QR for a DUT across all stations |
| `GetFailCountForStageInitoNG(serialNb, stage)` | `Integer` | Fail count at a specific stage. **Strips op-seq prefix internally** |
| `BlockedSerialNb(serialNb)` | `DataTable` | Blocked records. `Rows.Count > 0` = blocked |
| `AppendBlockedSerialNb(list, stage, remarks)` | void | Blocks serial numbers at a stage with remarks |
| `InsertBlockedUnblockedSN(list, action, user)` | void | Audit log for block (`"BLOCK"`) / unblock (`"UNBLOCK"`) |
| `getParentSerialNumberForSubAssemblySerialNumber(subAssy)` | `String` | Parent serial for a sub-assembly marriage |
| `isSubAssySlNbAlreadyExist(subAssy)` | `Boolean` | Whether a sub-assembly has any existing marriage |
| `getWipStageForASerialNb(serialNb)` | `String` | Current WIP stage (full prefixed format) |
| `getProductCodeForASerialNb(serialNb)` | `String` | Product code for a serial |
| `GetProductIdForProductCode(productCode)` | `String` | Product ID lookup |

---

## Related Forms & Modules

| File | Purpose |
|---|---|
| `InitoTestLogCapture.vb` | **Primary form** � QR scanning, stage-out, all validations. Code-only (no designer). |
| `InitoDailyTracker.vb` | Daily shift-wise production output tracker. Code-only. Online stages auto-fetch from DB; offline stages are manual entry. Shift 1: 06�14, Shift 2: 14�22, Shift 3: 22�06. |
| `FrmInitoLogData.vb` | Bulk import of test log data from Excel (used for historical data loading). |
| `MultiSelectDropdown.vb` | Reusable multi-select checklist popup with search, select all, clear all. Used for failure category selection at preeolqc/eolqc. |
| `FrmBlockUnblock.vb` | Serial number block/unblock management. Block requires `Sig_BlockSns` role; unblock requires `Sig_ReworkQualityApprover` role. |
| `FormMarryChange.vb` | Subassembly re-marry correction. Requires `Sig_ReworkQualityApprover` or `Sig_Admin` role. |
| `clsAutoStageOut.vb` | Core stage-out engine. `updatePassFailInitoNG()` is the Inito-specific method. Constructor: `New(moveToDebugOrRework, technology)` � always 2 args. |
| `SigmaDataHandler.vb` | Data access layer for all Inito DB operations. |

---

## Manual QC Failure Categories (preeolqc / eolqc)

Operators select **one or more** categories via `MultiSelectDropdown`. Each selected category becomes a separate defect code entry in `WorkOrderOpSerialNbRejections`:

- Mirror Change
- BS Change
- Calib Chart Assembly Issue
- Dust on BS (Major / Minor)
- Dust on Mirror (Major / Minor)
- Dust on IB Wall (Major / Minor)
- Dust on Calib Chart (Major)
- Dust on Guide Rider (Major)
- Dust on QC Strips
- Haze Issue (Major)
- Mirror Edge Issue (Major)
- Improper BS Assembly
- Quarantine
- Retest
- Light Hotspot / Right Side Light Hotspot
- Replace Guide Rider & Painted IB with Calib Charts
- Shutter Spring Improper Assembly / Shutter Spring Issue
- IB Bridge Cleaning
- No Image Available / No Strip Image
- OSA Replacement
- Focus Issue / Image Clarity
- FOV Issue (Major)
- Tint Issue (Major)
- Camera Focus
- Others (Major)

---

## Coding Conventions & Gotchas (Inito modules)

1. **VB.NET WinForms, code-only** � `InitoTestLogCapture` and `InitoDailyTracker` have no designer; all controls are created in `InitUI()` / constructor
2. **Dictionary key access** � Always use `mappedQR.ContainsKey("field")` before `mappedQR("field")`. QR fields may be empty/missing
3. **Stage prefix stripping** � `stationAndStagemap` values include op-seq prefix (`"320-"`). Strip before any DB query on `WorkOrderOperations.Stage`
4. **`clsAutoStageOut` constructor** � Exactly 2 string arguments required. Pass `("", "")` for PASS, `("Rework", "")` for FAIL
5. **String concatenation** � Use `&` operator, not `$""` interpolation, for VB.NET compatibility
6. **Avoid** `Imports DocumentFormat.OpenXml.Presentation` � it shadows `System.Drawing.Font` and causes cascading build errors
7. **`WithEvents`** � Any control referenced in a `Handles` clause must be declared `Private WithEvents`
8. **Default form instances** � Forms opened via `FormName.ShowDialog()` in `FrmSigmaEmsMain` use VB.NET default instances, so the parameterless `New()` constructor is required