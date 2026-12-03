# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**SigmaEms** is a WinForms desktop Manufacturing Execution System (MES) for Centum Electronics' Sigma production line, written in VB.NET targeting .NET Framework 4.0. It is deployed via ClickOnce to an Azure file share (`\\centumfileshare.file.core.windows.net\emsfs\Software\Sigma EMS\`).

Current version: **7.2.0.x** — auto-updates every 7 days; `MinimumRequiredVersion` in the `.vbproj` must be bumped on every published release.

## Build

Open `SigmaEms.sln` in Visual Studio 2022 and build normally (F6 / Build > Build Solution).

- **Debug output:** `SigmaEms/bin/Debug/`
- **Release output:** `SigmaEms/bin/Release/`
- Configurations: `Debug|AnyCPU`, `Release|AnyCPU`, `Debug|x86`, `Release|x86`
- There are no CLI build scripts; MSBuild via Visual Studio is the standard approach.

## Tests & Running

There is **no automated test suite**. `SigmaEms.sln` contains a single project
(`SigmaEms.vbproj`); the `Microsoft.VisualStudio.QualityTools.UnitTestFramework`
reference is stale and unused. Do not look for a test runner — there is none.

Verification is manual:
- **Run/debug:** F5 in Visual Studio 2022. Startup object is `SigmaEms.My.MyApplication`;
  the app opens at `FrmLoginForm`, then `FrmSigmaEmsMain`.
- Most logic is DB round-trips through `SigmaDataHandler.vb`, so behaviour is validated
  against a real/dev SQL Server, not in isolation. Exercise the affected form against a
  test work order rather than expecting unit coverage.

## Architecture

Three-layer monolith:

### 1. Data Access — `SigmaDataHandler.vb`
Single 528 KB class (~1,452 methods) that owns all SQL Server access. Uses raw ADO.NET (`SqlCommand`/`SqlConnection`) with parameterized queries — no ORM. Specialised handlers also exist: `baanLiveDbHandler.vb`, `CentumDbHandler.vb`, `clsSigmaLocalDbHandler.vb`.

### 2. Stage-Out Engine — `clsAutoStageOut.vb`
Handles WIP movement through production stages. All Inito-specific stage-out goes through `updatePassFailInitoNG()`. Constructor always takes exactly 2 string args: `New clsAutoStageOut("", "")` for PASS paths, `New clsAutoStageOut("Rework", "")` for FAIL paths. Always call `openConnection()` after construction.

### 3. Presentation — 300+ WinForms
Navigation hub is `FrmSigmaEmsMain.vb`, which controls role-based access. Forms use VB.NET default instances (`FormName.ShowDialog()`), so every form must have a parameterless `New()` constructor.

**Code-only forms** (no `.Designer.vb` / `.resx`): `InitoTestLogCapture.vb`, `InitoDailyTracker.vb` — all controls created programmatically in `InitUI()`.

## Searching This Codebase

No IDE "find references" is available — navigation is plain-text search only, so a few habits matter:

- **Case-insensitive, near-duplicate names are common.** VB doesn't distinguish case, and similarly-named-but-distinct identifiers exist side by side (e.g. `SerialNumber` vs `SerialNb` vs `SlNo` vs `SlNb`). `FrmStageOut.vb` even has a local variable named `islinkingrequired` that shadows the unrelated `SigmaDataHandler.islinkingrequired` method — grep for a name and verify it's actually the same thing before relying on it.
- **Definitions and call sites are usually in different files.** A `SigmaDataHandler.vb` method is typically called from one or more forms — check both sides before concluding you understand its behavior or blast radius.
- **Broad "find every place X is used" questions need a systematic sweep, not a quick grep.** `SigmaDataHandler.vb` alone has ~1,450 methods; a handful of searches is rarely exhaustive. Before a manual data change that touches a shared table (see the workspace-level `CLAUDE.md` Rule 3), map every table/column that stores the value as literal text first — missing one causes silent traceability gaps.

## Databases (App.config connection strings)

| Name | Database | Purpose |
|---|---|---|
| SigmaEms | CTMDB / SigmaEms | Primary production database |
| SigmaEms_Archive | Archive DB | Historical data |
| Centum | Centum DB | Cross-reference |
| LN | CENDBS\LNDB | ERP integration (Leonardo) |
| BAAN | — | Legacy manufacturing |
| COSEC | centumhrnew | HR system |

Local Access DBs: `TPP_DB.accdb`, `SigmaLocalDb.accdb`.

**Manual DDL — `SigmaEms/sql/`:** New tables/stored procedures are checked in here as `.sql` scripts but are **not** applied automatically — each one is run once, out of band, directly against the target SQL Server. When a change needs a new column, table, or proc, ship the script here and say so in the commit/PR; do not assume it has been run against any given environment.

**Deep-dive docs — `docs/`:** Longer technical write-ups that don't fit inline (e.g. `docs/Thales_SerialNumber_Generation.md` covers `FormThalesSerialNumbers.vb` and the `ThalesSerialNumberMaster`/`ThalesSerialNumbersMain` tables in full). Check this folder for a feature before assuming CLAUDE.md/CONTRIBUTING.md are the only sources.

## Inito Product Line (Primary Active Feature)

The Inito medical diagnostic device is the most actively developed workflow. Full details are in `CONTRIBUTING.md`. Key points:

**Production flow:**
```
Camera QC → Assembly → Pre-EOL → Manual QC 1 → EOL → Manual QC 2 → Battery Cap Laser Etch → Packaging
```

**Critical gotchas:**
- `stationAndStagemap` values carry an op-seq prefix (e.g. `"320-PCBA QC+..."`). The `WorkOrderOperations.Stage` DB column stores the name **without** the prefix. Always strip via `stage.Substring(stage.IndexOf("-") + 1)` before querying.
- The main board serial is resolved differently per station — at `assembly` it is `parsed.ComponentId` (QR index 5); at `preeol` and beyond it is `mappedQR("pcba")` (QR index 12), possibly traced back through a prior preeol QR lookup. At `eol`/`eolqc`/`preeolqc` that lookup goes through `ResolveMainBoard()`, which falls back to the `BASE -SENSOR TRACKER` marriage when the preeol log row is missing — otherwise a board with complete Sigma records but no preeol log is stranded.
- Always guard every `mappedQR` access with `ContainsKey` before indexing — QR fields can be absent.
- Duplicate scan detection relies on a DB unique constraint (SqlException 2627/2601), not application-level checks.
- **The stage-out remark is the scanned station's UUID — `parsed.UUID`, never `mappedQR("uuid")` after a preeol lookup.** At `eol`/`eolqc`/`preeolqc`/`packaging` (and their fail paths) `mappedQR` is the unit's **Pre-EOL** log, fetched only to resolve the main board; taking its `uuid` stamped Pre-EOL's UUID on every later stage, so `Report_InitoNG_Detailed_report` showed one UUID repeated (fixed Oct-2026). That report now reads each station's UUID/date/result from `Tbl_InitoIWRTestLogs` + `Tbl_InitoIWRTestLogs_Archive` (live table starts 2026-08-01), so history is right regardless of `Remarks`; script in `SigmaEms/sql/Report_InitoNG_Detailed_report.sql`. Station QR ids: assembly → main board; preeol → device (NG) with `pcba` = main board; preeolqc/eol/eolqc → device; packaging → IWR number with `device` field. **All three log-reading Inito reports share `dbo.fn_InitoUnitStationLogs`** (`sql/fn_InitoUnitStationLogs.sql` — the station → id mapping lives there): `Report_InitoNG_Detailed_report`, `Report_InitoNG_Details_with_UUID` (+ the camera's own latest test; the old version failed outright on a QR containing `<`/`&`), and `Report_INITO_Testing_Failure_Report` (UUID from the station's own failed-test log; a failure is `RejectCount > 0 OR 'F'` dated by `OriginalOutDateTime`, so a reworked failure no longer vanishes). Read only the window a unit was on the line — the live log table seeks it on `IX_InitoIWRTestLogs_EventStamp`; `Tbl_InitoIWRTestLogs_Archive` has **no index** and is read only when the unit started before the live table did. **Failed-test status is `FAIL` *or* `ERROR`** (eol logs most failures as `ERROR`); Manual QC also logs `REWORK`/`RETEST`/`QUARANTINE`. Parse QRs with `TRY_CAST` after stripping 0x04/0x1C–0x1F and escaping `& < >` — one archive QR carries a 0x1E and breaks a plain `CAST(... AS XML)`.

**Inito key tables:**

| Table | Purpose |
|---|---|
| `Tbl_InitoIWRTestLogs` | **All** station QR inserts (`InsertInitoLogs`) — not camera-only. Unique index `UK_QRData` on `QRData` is the dupe-detection constraint; also the source for `IsLatestPassInitoNG` / `GetLatestQrByToken`. `Tbl_InitoTestLogs` **does not exist** in CTMDB (verified Aug-2026) |
| `WorkOrderOpSerialNbs` | Stage-out pass/fail records |
| `WorkOrderOperations` | Stage definitions — `Stage` column has no op-seq prefix |
| `WorkOrderSerialNos` | WIP tracking — `WipStage` includes the op-seq prefix |
| `WorkOrderOpSerialNbSubAssemblies` | Parent ↔ sub-assembly marriages |
| `BlockedSerialNumbers` | Currently blocked serials |

## FrmPpRunVal.vb — PP Run / Component Traceability

Manages SMT paste printing run creation, component reel scanning, loading verification, and stencil/squeegee tooling code capture.

**Stencil & Squeegee save flow:**
- Stencil `Enter` → validates inline → `ReadOnly = True` → focus moves to squeegee. No save yet.
- Squeegee `Enter` → validates → `ReadOnly = True` → `saveData()` saves both fields together.
- `saveData()` calls `verifystencil()` / `verifysqueegee()` (both `Function As Boolean`) and aborts before hitting the DB if either returns `False`. Each field is guarded independently — squeegee is only validated when it has content.
- `verifystencil()` must not call `txtsqueegee.Focus()` — that belongs only in `txtstencil_KeyDown`. Putting focus logic in the validation function steals focus on every component reel scan.
- **Tooling codes are matched ignoring case and all whitespace** — `SigmaDataHandler.NormalizeToolingCode` / `FindToolingCode` / `GetStencilCode` / `GetSqueegeeList` (region "Stencil / Squeegee tooling code matching"), used by `FrmPpRunVal` and the `FrmStageOut` parameter grid. The master lists (`Tbl_SigStencilMasterList`, `Tbl_SqueegeeMasterList`) were pasted from Excel and carry NBSP (`CHAR(160)`), LF, tabs and doubled spaces that SQL `TRIM` doesn't strip; squeegee cells list alternatives split on the word `OR`. Never compare tooling codes with `=`/`Contains` again. On a match the scan box gets the master's cleaned spelling (at scan time only, not in `verifystencil`/`verifysqueegee`, which run on every save). The two master-list screens clean these fields on save (`CleanToolingCode(…, False)` keeps the user's case).

**Scanner input detection (50 ms threshold):**
- `isScannerInput` is set in each field's `KeyDown` handler: if inter-keystroke delay `< 50 ms` → scanner input.
- If no keystroke for `> 5000 ms`, `lastKeystrokeTime` resets so the first character of a new scan is also treated as scanner input.
- `txtstencil_TextChanged` / `txtsqueegee_TextChanged` clear the field on non-scanner input unless user has `Sig_StencilEngineer` or `Sig_Admin` role.

**Record navigation:** Always call `stsqreadnlu()` when the current record changes (`PP_RunBindingSource_CurrentChanged`) to restore `ReadOnly` state on stencil/squeegee fields from stored values.

## FrmDespatch.vb — Despatch Note

Manages finished-goods shipment: serial number scanning, Submit → Review → Approve workflow, and CoC/UL report generation.

**Workflow states and roles:**
```
Create → Submit (any operator) → Review (Sig_Despatch_Reviewer) → Approve (Sig_Despatch_Approver)
```
`disableControls()` must be called after every state change — it locks/unlocks scan input, grid columns, and PO/Qty/Invoice fields based on the current state. `DespatchBindingSource_CurrentChanged` is empty, so state is not restored on record navigation.

**Serial number validation chain** (same order for scan, box ID, and bulk Excel):
1. Blocked serial check
2. `extractSerialNb()` — strip product-specific barcode formats
3. Qty limit — scanned count must not exceed despatch qty
4. Customer SN → internal SN resolution (`prdRequiresCustSlNbLinking`)
5. FG gate entry check (post-2018, except T05/NeoElit)
6. Shopfloor block check
7. RMA serial resolution
8. Product match — serial's product must match despatch note
9. WIP stage must be `"Closed"`
10. T05 duplicate customer SN check
11. Duplicate despatch check

**`extractSerialNb()` barcode formats:**
- `933BSE...` (ABB/Trixell): reconstructed as `240{partNb}92{rev}21{serialNb}` — length and trailing suffix determine which slice positions to use.
- Contains `2REA` / `2RCA` (A13 products): strips suffix, validates product code match before returning the prefix as the serial number.

**`prdRequiresCustSlNbLinking`:** Set in `txtScanSlNbToAdd_GotFocus` for single scan, and re-evaluated inside the loop for bulk load. For AD4/AD7 customers, `GetAd4LogCustomerSN()` must be called to translate the scanned value before the internal SN lookup.

**Known inconsistency:** `BtnLoad_Click` passes `txtScanSlNbToAdd.Text` (cleared at that point in some paths) to `GetConcessionNO()` instead of `internalSlNb`. Single-scan path correctly uses `internalSlNb`. Fix bulk path to match.

**ESC/ECN WO series consistency check:**
- A serial's series is `"ESC"` / `"ECN"` from its WO number, or `"STD"` for every other WO (E26…) — `SigmaDataHandler.getWoSeriesForSerialNb`.
- `WoSeriesMismatchMessage` compares it with the series of the serials **already saved** in the despatch (`getSerialWoSeriesInDespatch`, from `DespatchSerialNumbers`), so ESC, ECN and regular serials can never be mixed, whichever was scanned first. Runs in `txtScanSlNbToAdd_KeyDown` (also used by both Box ID paths) and in the Excel `BtnLoad_Click` loop.
- `Despatch.WoSeries` is **derived, never set from a scan**: `RefreshWoSeries` → `refreshDespatchWoSeries` sets it from the saved serials (ESC/ECN or NULL) after each serial is saved, and in `saveData` when serial rows changed (grid deletions). `currentDespatchWoSeries` holds that value for the Delta FAI gate (`UpdateCocGateButtons`).
- Fixed Oct-2026: the old check stored the series *before* the product / WIP / duplicate checks (a rejected ECN scan labelled the despatch ECN — 30 despatches held only E26 serials but were marked ECN/ESC and so demanded Delta FAI), only blocked ECN-then-E26 (E26-then-ECN mixed freely — 70 mixed despatches), skipped the Excel load path, and never reset when serials were removed. Existing despatch rows were not rewritten; a despatch is corrected the next time its serials change.

## COC Gate Release — Planned Feature

**Problem:** Boards were physically moved to customer before COC approval, causing customer complaints. Root cause: WIP stage goes to `"Closed"` at last production scan — no system lock between COC approval and physical gate movement.

**Approved approach: QR Token Gate Lock (Approach 2)**

```
Quality side (FrmDespatch):
All approvals done → Quality clicks "Generate & Print COC"
→ System generates unique GateReleaseToken → renders LM1 COC.rdl to PDF via SSRS export URL
→ QR code of GateReleaseToken printed on COC hard copy
→ Quality physically hands hard copy to gate entry

Gate entry side (FrmGateRelease — new form):
Gate receives hard copy → scans QR code from paper
→ System verifies token → records GateReleasedAt + GateReleasedBy
→ Boards can move
```

**Why physical handover is mandatory:** Gate entry team cannot be trusted to operate system correctly without the paper. The QR on the hard copy is the only way gate can unlock release — they cannot act without receiving the physical COC from quality.

**DB columns to add to `Despatch` table:**
```sql
ALTER TABLE Despatch ADD
    DeltaFaiFilePath      VARCHAR(500) NULL,   -- ESC/ECN only
    DeltaFaiUploadedBy    VARCHAR(50)  NULL,
    DeltaFaiUploadedAt    DATETIME     NULL,
    DeltaFaiApprovedBy    VARCHAR(50)  NULL,   -- PQE role
    DeltaFaiApprovedAt    DATETIME     NULL,
    CocGeneratedAt        DATETIME     NULL,   -- one-time lock: disabled after first generation
    CocGeneratedBy        VARCHAR(50)  NULL,
    GateReleaseToken      VARCHAR(30)  NULL,   -- unique token, printed as QR on COC
    CocPrintedAt          DATETIME     NULL,
    CocPrintedBy          VARCHAR(50)  NULL,
    GateReleasedAt        DATETIME     NULL,
    GateReleasedBy        VARCHAR(50)  NULL
```

**COC PDF generation:** SSRS export URL rendered via `WebClient.DownloadData()` with `UseDefaultCredentials = True`. Report server: `http://centumts2012/ReportServer`. One-time only — `CocGeneratedAt` being non-null disables the Generate button permanently.

**Delta FAI gate:** For ESC/ECN series WOs only — COC cannot be generated until `DeltaFaiApprovedAt` is filled. Detection: `WorkOrder.StartsWith("ESC")` or `WorkOrder.StartsWith("ECN")` via `mySig.getWorkOrderNbForASerialNb()`.

**New buttons in FrmDespatch (after Approve):**
- `btnUploadFai` — ESC/ECN WOs only, uploads Delta FAI report file
- `btnApproveFai` — PQE role only, enabled after FAI uploaded
- `btnGenerateCoc` — enabled after FAI approved (or after Approve for non-ESC/ECN); disabled permanently once `CocGeneratedAt` is filled
- `btnPrintRelease` — enabled after COC generated; sets `CocPrintedAt`, generates `GateReleaseToken`, triggers PDF print

**New form:** `FrmGateRelease.vb` — gate operator scans `GateReleaseToken` QR → system validates → sets `GateReleasedAt` + `GateReleasedBy`. Shows "COC not printed by Quality" if `CocPrintedAt` is null.

**LM1 COC.rdl change needed:** Add QR barcode control bound to `GateReleaseToken` field from `DataSet1`.

## LM1 COC.rdl — Certificate of Conformance Report

SSRS report triggered from `FrmDespatch` via `LinkLabelPreviewCoC` (only active after `ApprovedBy` is filled). Single parameter: `DespatchNumber`.

**Datasets:**
| Dataset | Purpose |
|---|---|
| `DataSet1` | Despatch header — customer, dates, product, PO, qty, raw employee IDs |
| `DataSet2` | Serial numbers — appends `(ConcessionNumber)` in brackets if present |
| `DataSet3` | Product details block — `AssemblyDrawingNo & AssemblyDrawingRevNo` concatenated |
| `ForConcessionNumber` | Distinct non-null concession numbers — used only for Yes/No flag |
| `DatasetReview` | Joins `LoginNames` on `UserLoginName = ReviewedOrCertifiedBy` → full name, date, designation |
| `DataSetApprove` | Joins `LoginNames` on `ApprovedBy = UserLoginName` → full name, date, designation |

**Critical — LoginNames join:** `FrmDespatch` saves the employee login ID (e.g. `E12345`) into `ReviewedOrCertifiedBy` / `ApprovedBy`. The report resolves this to full name and `Designation + ' - ' + Department` via `LoginNames`. If the employee ID is missing from `LoginNames`, the reviewer/approver signature block prints blank.

**COC reference number:** `"LM1-" & Format(ShipmentDate,"yyMM") & "-" & Format(DespatchNumber,"0000")` — e.g. `LM1-2605-0042`.

**Concession flag:** `IIF(COUNT(ForConcessionNumber) > 0, "Yes", "No")` — shows Yes if any serial in the despatch has a concession number.

**Footer:** "Printed copy is valid for this date only — [ShipmentDate]" — CoC is not valid beyond the shipment date.

## FormSigStencilMasterList.vb — Stencil Master List

Slot counts (Total / Allocated / Available) all use `COUNT(DISTINCT RackNo)` — one physical rack slot = 1, regardless of how many product rows it has. Available uses `COUNT(DISTINCT CASE WHEN ProductCode IS NULL OR LEN(ProductCode) <= 1 THEN RackNo ELSE NULL END)`.

## FrmWorkOrder.vb — Inito serial-format flows (PCB Make + PO batch Lot)

`FrmWorkOrder.vb` is the shared release form for **every** product. Two Inito-only flows are resolved inside `CreateWorkOrder()` by `ResolveInitoSerialOverrides(productCode)` (gated on `IN1`), which sets module fields `pendingVendorPrefix` / `pendingBatchCode`. The override is then applied **at the very start of `appendWoSerialNbs()`** — `mySig.ApplyInitoSerialFormatOverride(fmt, vendorPrefix, batchCode)` transforms the format string, `mySig.UpdateWoSerialFormat(woNb, fmt)` persists it, and generation runs against the overridden pattern. This is critical: because the continuity counter (`eSig_GetLastFormattedSerialNbForASerialNbPattern`) keys off `WorkOrder.SerialNoFormat`, generating from the overridden pattern gives each vendor/lot its **own** running sequence — a post-generation rewrite would reuse numbers and create duplicates. No new DB columns.

- **Inito serial layouts** (from Product master):
  - PCBA board, e.g. `IN1NGR_MB_B.4.1` → `%CEN%$YYWW$%MB%!NNNNN!` → serial `CEN2622MB00001` (14 chars `[VENDOR:3][YYWW:4][TYPE:2][SEQ:5]`). Board type tokens: `MB`/`PB`/`IB`/`SB`/`OS`.
  - FG, e.g. `IN1NG000-001` → `%(01)89080275170018(21)CEN%$YYWW$%IW%!NNNNN!%(11)$YYMMDD$%(10)AG%` → ends `(10)<Lot>`.

- **Flow A — PCB Make (PCBA boards):** when the product code contains `_MB_`/`_PB_`/`_SIB_`/`_SSB_`, the `cmbPcbMake` combo (HSX / Wontech / Sunshine) is shown (`UpdatePcbMakeVisibility`). On release, the chosen make maps to a 3-char prefix (`HSX`/`WON`/`SUN`) and overrides the **leading `%CEN%` literal** (regex `^%[A-Za-z]{3}%`). The vendor is then traceable from the serial's first 3 chars — which is what the PCBA QC mixed-vendor check (CONTRIBUTING.md check #7) compares.

- **Flow B — PO batch Lot (Inito FG):** when the format contains `(10)` AND `(21)CEN`, release requires the customer PO PDF. `ParseInitoPo` (iTextSharp) extracts `"<XX> Batch - <n,nnn> U"` lines and requires the FG core code (product code minus `IN1` and trailing `_rev`) to appear in the PO. The entered `txtWoQty` must equal one batch's units → that batch's Lot code (`AH`/`AI`/…) overrides the `(10)` group (regex `\(10\)[A-Za-z0-9]{2}`). `IsPoLotAlreadyReleased(fgProductCode, poNumber, lotCode)` blocks re-releasing a Lot (detected via an existing `WorkOrderSerialNos.SerialNumber LIKE '%(10)<lot>%'` for that `PurchaseOrderNo`+`ProductCode`). **If the FG appears in the PO with no batch breakdown (e.g. kit boxes), release proceeds with the product-master default `(10)` lot** (no override, no block). PO number reuses the existing `txtCustPoNb` → `WorkOrder.PurchaseOrderNo`. Each Lot keeps its own `(21)` device-serial counter (per-lot numbering).

- **Non-Inito products:** `ResolveInitoSerialOverrides` gates on `productCode.StartsWith("IN1")` first, then is a no-op (returns True), so the form behaves exactly as before — and a non-Inito code containing `_PB_`/`_MB_` or a `(10)`/`(21)CEN` format can't be mis-detected.

## FrmInitoLaserEtchPlanning.vb — Laser-Etch WO gating

Code-only form (built in `InitUI()`, default-instance access) for Quality / Line-lead, gated on role **`Sig_LaserEtchPlanner`** (or `Sig_Admin`). **Exactly one (product, work order) is enabled for laser etching across the whole system at any time** — enabling a new one replaces the previous. The planner picks a product to browse its WOs in a grid (with a **Lot** column = the `(10)` code) and checks one WO (single-checkbox enforced).

- **Persistence:** table `InitoLaserEtchWoSelection(ProductCode PK, WorkOrderNumber, SelectedBy, SelectedAt)`. `SaveInitoLaserEtchWo` **deletes all rows then inserts one** → only one global active selection ever exists. DDL ships in `SigmaEms/sql/InitoLaserEtchWoSelection.sql` (run once — prod DDL is not applied from code).
- **Data:** `GetWorkOrdersForInitoProduct(productCode)` fills the grid (incl. derived `Lot`); `GetActiveInitoLaserEtchWo()` returns the single active row (ProductCode, WorkOrderNumber, derived Lot) for the banner / pre-check.
- **Etch side (`InitoLaserEtching`):** the FG dropdown is **removed** (hidden); on load it calls `GetActiveInitoLaserEtchWo()` + `getSerialnumbersForActiveInitoLaser()` and shows the operator the enabled **product / WO / Lot**. If nothing is enabled, scan fields stay disabled with a "contact Quality / Line-lead" message. The Lot is derived from the `(10)` group of the WO's serials.
- **Menu:** the tree node `NodeInitoLaserEtchPlanning` is added in the `FrmSigmaEmsMain` designer node editor (visible to all). The `treeSigma_AfterSelect` Case gates the **open action** on `Sig_LaserEtchPlanner` or `Sig_Admin` (else "Access Denied"). Roles live as a comma list in `Login.AccessibleRoles`.

## Inito FG packaging — label print-control + validation scans (IN1NG000-001)

The FG box-assembly routing (`100 KIT ID · 110 BATTERY CAP QR · 155 LABEL PLACEMENT · 160 ACCESSORIES PACKING ·
170 FVI · 180 FINAL PACKING · 190 DOCK AUDIT · 200 SAMPLE INSPECTION`) runs through the generic `FrmStageOut`.
The marriage grid (`OperationSubAssemblies` → grid → `appendSubAssemblySerialNbs`) already marries IWR Number /
GS1 Number / Strip Supplier GS1 (160) and Accessories (170) — unchanged. Two things were added:

- **Generic label print-control** (`Tbl_StageLabelPrint.IsStagedOut BIT`): CentumLabelprint logs each print
  with `IsStagedOut=0`; `CLPDataHandler.HasUnstagedPrint(labelId)` blocks the next print while an un-staged
  print exists for that label (enabled for `IN1NG000-001` in `buttonprint_Click`; reprint role/box-labels
  bypass; fail-open if the column is missing). SigmaEms flips it at stage-out via
  `SigmaDataHandler.MarkLabelStagedOut(serial, bookingStage)`, called in `FrmStageOut.markStageOut`'s success
  block for **every** product (harmless no-op when no label was printed). The print log's `StageName` carries
  an op-seq prefix (`155-LABEL PLACEMENT`) while `bookingStage` is plain, so the UPDATE matches
  `StageName=@s OR StageName LIKE '%-'+@s`. DDL + backfill (`UPDATE … SET IsStagedOut=1`) ships in
  `SigmaEms/sql/Tbl_StageLabelPrint_IsStagedOut.sql` (run once; backfill so the gate only governs new prints).
- **Validation scans** (`#Region "Inito FG Packaging Validation (IN1NG000-001)"` in `markStageOut`, gated on
  product + `bookingStage`, Pass only): **155** scan the printed label, its `(21)` must equal the unit's;
  **170 FVI / 190 DOCK AUDIT** scan QR Matrix (= unit's `(21)`), IWR Number (= unit's `(21)`), White Box Serial
  (if a married sub-assembly, its parent must be this unit). Uses helper `InitoExtract21(value)` and
  `getParentSerialNumberForSubAssemblySerialNumber`. The unit is the full FG GS1 serial; `txtSerialNb_KeyDown`
  resolves a scanned IWR `(21)` to it via `GetInitoSubassemblyforstageout`.

## Selective Line Qualification — Inito selective soldering

Inito selective-soldering boards must be processed on an **approved line**. Two layers, mirroring the SMT-line design:

- **`Products.SelectiveLine`** (product-master template) — set on the **Selective Line** tab of `FrmProductMaster` (`Button5_Click` opens a `MultiSelectDropdown` of `Selective Line 1…5`, bound to `ProductsBindingSource."SelectiveLine"`). `;`-separated, e.g. `Selective Line 1;Selective Line 2`.
- **`WorkOrder.SelectiveLine`** (per-WO enforced value — **newly added column**) — what stage-out actually checks. WOs released before the column existed are `NULL` → not gated.

**`SigmaDataHandler` (parallels SMT):**
- `GetSelectiveLineForWoNb(woNbOrSerial)` → `WorkOrder.SelectiveLine` (matches `WorkOrderNumber` **or** resolves a serial → WO). Mirror of `GetSmtLineForWoNb`.
- `UpdateWorkOrderSelectiveLine(woNbOrSerial, value)` → writes it. Mirror of `UpdateWorkOrderSmtLine`.

**Stage-out gate (`FrmStageOut.txtSerialNb_KeyDown`):** inside the existing `getProgramSpecifics("FrmStageout", "SelectiveSolderingData", …)` block, after the parameter grid's **Line** row is read as `Selective Line 4`/`5`: if `GetSelectiveLineForWoNb(cmbWoNb.Text)` is non-blank **and** the detected line isn't in it (normalized: strip `SELECTIVE`/`LINE`/`-`/spaces) → message, clear scan, **`Exit Sub`**. Blocks **before** `markStageOut()` and **before** fetching machine params (`Getseletiveline4parameters` / `Getselectivesolderingline5parameters` run only after the check passes). Blank value = no restriction.

**Quality override (`FrmBlockUnblock` — "Selective Line" tab):** mirrors the SMT Line tab. `Getdata()` loads the current value via `GetSelectiveLineForWoNb`; the picker button (`Button2`) opens `Selective Line 1…5`; the Update button (`Button3`) is role-gated (**`Sig_ReworkQualityApprover`** / **`Sig_Admin`**), persists via `UpdateWorkOrderSelectiveLine`, and logs an audit row via `InsertBlockedUnblockedSN(… "SELECTIVELINE UPDATE" …)`.

`Products.SelectiveLine` and `WorkOrder.SelectiveLine` are added to SQL Server out-of-band (prod DDL not applied from code).

## Backend Traceability — reel→serial linking at stage-out

At stage-out, products with `Products.BackendTrace = 1` link each board's serial to the component reels it consumed. Gated in `FrmStageOut` (~line 3497) on `IsuseNewbackendtraceenabled(productId)` **and** `SNbdata(7) = "03-BACKEND"` (WipStageGroup) **and** Pass. `SNbdata` index map (`getSNbdata`): `0`=ProductID, `1`=ProductCode, `2`=Serial, `3`=WONumber, `4`=WipStage (prefix-stripped), `5`=Project, `6`=raw WipStage, `7`=WipStageGroup.

**Flow:** `isbackendtraceenabledforstage` → `isBackendtraceAvailable` (all mandatory fields filled, else block) → loop reels; for each component where `islinkingrequired` is true, `CheckConsumedQty` returns `0` when the reel is exhausted (loaded qty ≤ linked-serials × qty-per-board). Any exhausted CPN collects into `exhaustedCpns`; if that list is non-empty stage-out is **blocked** (message names all CPNs, `Exit Sub`), otherwise `LinkBackendTraceforSlnb` writes the links via `esig_LinkNewBackendTraceForSerialNumber`. Earlier the block only tracked the last CPN and had its `Exit Sub` commented out (silent traceability gap) — now fixed.

**Stage-name substring-collision bug (fixed).** Both the app-side `islinkingrequired` and the SP `esig_LinkNewBackendTraceForSerialNumber` decide which components belong to a stage by matching `@Stage` against the comma-joined `ProductBom.OperationName` list. The original SP used `OperationName LIKE '%' + @Stage + '%'` — a substring match — so staging out at the **generic** `HAND LOADING` stage also linked components whose BOM operation is `HAND LOADING 1` (`'HAND LOADING 1' LIKE '%HAND LOADING%'`), double-writing `BackendTraceabilityLinkSlnbs` rows and falsely exhausting reels. Fix: exact list-element match `',' + REPLACE(REPLACE(OperationName, ', ', ','), ' ,', ',') + ',' LIKE '%,' + LTRIM(RTRIM(@Stage)) + ',%'` — identical to `SigmaDataHandler.islinkingrequired`. **Any new stage-name comparison against `OperationName` must use this pattern, never a bare `LIKE '%…%'`.** Corrected proc lives in `SigmaEms/sql/esig_LinkNewBackendTraceForSerialNumber.sql` (run once with ALTER). The SP fix stops **new** bad links only — rows already written wrong are cleaned up per-WO by deleting the generic-stage links from `BackendTraceabilityLinkSlnbs`.

**Key tables:** `WorkOrderBackEndTrace` (loaded reels per WO — `ComponentPartNb`, `LoadedQty`, `IgaReceiptNumber`, …), `BackendTraceabilityLinkSlnbs` (serial↔reel links, keyed by `WorkOrderBackEndPartID` + `WorkOrderOperationID` + `SerialNumber`), `ProductBom.OperationName` (comma-joined stage list per component).

## Serial number suffix by MPN (DN11202-036)

Some products need a letter in the serial that says which manufacturer's part was fitted: `1202-036 REVH 4089-Y-2644-01618` (sensor `516-027` from YAGEO `32208499_VAL`) or `…4089-T-…` (TE `NB-PTCO-101`). The MPN is only known when the reel is scanned, so serials are released **without** the letter (`1202-036 REVH 4089-2644-01618`) and it is put in later. (The first version appended it at the end, `…-01618-Y`; the customer format has it after `4089-`.)

- **Rules:** `Tbl_ProgramSpecifics` rows, `FrmBackEndTrace` / `SerialSuffixByMpn`. `SpecificValue` = product code (**exact** match, so `_RW` / ` Validation` variants are out), `SpecificConditions` = `CPN|MPN`, `SpecificReturnValue` = `Letter|yyyy-MM-dd|After`. `After` is the text the letter goes behind (`4089-` gives `4089-Y-`, first occurrence); left out, the letter goes at the end (`-Y`). Use the same `After` on every row of a product. Work orders dated before that date are never touched. One CPN per product. Script: `SigmaEms/sql/SerialSuffixByMpn_Config.sql` (run once).
- **Backend Traceability (`FrmBackEndTrace`):** `btnCreateBackendTrace` adds the suffix part's row (`EnsureSerialSuffixTraceRows`) — `eSig_CreateBackendTrace` leaves out BOM category `PCB`, which is how `516-027` is classed. A scan of that CPN is refused if the MPN has no rule, or if another reel of it on the same WO has a different MPN (`ValidateSerialSuffixMpn`, both the data-matrix and the field-by-field path). After every save `ApplySerialSuffixIfReady` → `ApplySerialSuffixForWo`: when **every** row of the CPN has Receipt, Lot, MPN, Date Code and Loaded Qty, one `UPDATE` puts the letter into the WO's serials (`STUFF` after the `After` text, or appended as `-<letter>` when there is none). Serials that already carry a rule letter or already have a stage-out are skipped.
- **Only `WorkOrderSerialNos.SerialNumber` changes — never `FormattedSerialNumber`.** `appendWoSerialNbs` reads the running number from `FormattedSerialNumber` and resets the counter to 0 when its group count differs from the product format; a suffix there would restart the next release at 00001.
- **Stage Out:** `IsBlockedBySerialSuffix` → `GetSerialSuffixBlockReason`, in `txtSerialNb_KeyDown` and `markStageOut`. At the WO's **first routing stage only**, a serial of a WO under a rule must carry a rule letter in its place (`SerialHasSuffixLetter`: contains `After + Letter + "-"`, or ends in `-Letter` when there is no `After`). A DB error does not block. Not gated: `FormStageOutBulk` and the auto-stage-out forms.
- Labels for this product are printed from an external tool, not CentumLabelprint; it must read `SerialNumber` after the letter is applied.
- If a WO's serials do not contain the `After` text, nothing is changed and Backend Traceability says so; stage-out then stays blocked until the rule or the serials are corrected.

## PCB batch traceability — bare-PCB identity per serial (Rafael)

**Problem.** SMT traceability is *run*-scoped. The bare PCB was modelled as a pseudo-feeder row in
`PP_RunItems` (`appendPpOtherComp(traceNb, "PCB", prdCode)` → `eSig_PpAppendNewRunOtherComponents`,
sourced from `ProductBom.ComponentCategory = 'PCB'`), and `getRunitemsandlinkSerialNo` blanket-links
**every** live run item to **every** serial. A WO of 200 boards built from 4 date-code batches of 50
therefore reported one date code for all 200 — the wrong data Rafael raised.

**Why a run-level fix can't work:** after baking, the boards are physically shuffled. Scan order at
linking carries no batch information. The association is only knowable at bake-in.

**Parameters at `PCB BAKING IN` — reuse, don't duplicate.** Four already existed and are kept
(`PCB Supplier`, `PCB Lot code`, `PCB GRN Number`, `PCB Part Number` = OpParameterIDs 88/89/91/409);
three stop being hand-typed and are filled from the scan. **`PCB Lot code` has always held the DATE
CODE in practice** (observed values like `072026`), not a lot number — so it keeps that meaning and
takes data-matrix field 4, leaving existing reports and history consistent. The genuine LN lot gets
its own new `PCB Baan Lot` rather than being conflated into it. New rows: `PCB Batch No.` (the join
key back to `Tbl_PcbBakingBatch` — the one field that makes every other attribute recoverable later),
`PCB Supplier Lot` (field 1 — the fab's own lot, what a fab recall is issued against), `PCB Baan Lot`
(field 2). `FillPcbBatchParameters` matches these names **exactly**; renaming one silently stops that
field being captured.

**Capture — `PCB BAKING IN` (`FrmStageOut`).** Boards are serialised before baking (all products).
The operator scans the PCB batch data matrix **once per batch** —
`Part!SupplierLot!BaanLot!GRN!DateCode!MfrPart!Qty`, the standard Centum label documented at
`FrmPpRunVal.vb:416-418` — then scans that batch's boards. `ResolvePcbBakingBatch` reuses that
form's proven validations (mandatory Lot/GRN/DateCode/MfrPart; date code 4-numeric or `CAPD`/`MECH`
or 6 chars; GRN starts `R` or `EST`). Those matter *more* here than on the reel path: a malformed
batch scan is inherited by every board in the batch, so it would mis-stamp 50 boards, not one.
`ResolvePcbBakingBatch()` also resumes the WO's open batch from the DB — so a restart or shift change
mid-batch does *not* reset the ceiling — and `BatchQty` caps it: board 51 of a 50 batch closes the
batch and demands the next data matrix. `FillPcbBatchParameters()` fans the batch into the
process-parameter grid, so all seven fields persist per serial through the existing
`appendProcessParameters` loop. Previously the whole matrix was scanned, the date code used only to
validate shelf life, and everything except `dmStrArr(0)` discarded.

**Replay — PP linking (`FrmPpRunSerialNbLinkNew.markTraceability`).** `LinkPcbBatchForSerial` runs
**before** the blanket fan-out: serial → `Tbl_PcbBakingSerial` → `BatchID` →
`eSig_GetOrCreatePcbRunItemForBatch` get-or-creates one `PP_RunItems` row per batch **per run**, and
links only that row to this serial. A run ends with as many PCB rows as batches actually consumed.
No bake-in record → the scan is rejected outright (running first means no half-linked serial).
The report shape is unchanged — still `PP_TraceabilityLinkNew` — so the Rafael report needed no rewrite.

**Three traps this had to defuse (do not undo these):**
- `getRunitemsandlinkSerialNo` gained `AND PcbBatchID IS NULL`. Without it, batch 2's row is
  blanket-linked to every serial and you are straight back to the original bug.
- `eSig_GetOrCreatePcbRunItemForBatch` stamps **`VerifiedBy`** at creation.
  `isLoadingVerificationCompleted` blocks *all* linking while any `PP_RunItems.VerifiedBy IS NULL`,
  so a lazily-created row would freeze the line on the first board of the second batch.
- `AllowReelChange` gained `AND PcbBatchID IS NULL` — an exhausted PCB batch is not a reel change.
- Also: the consumable `.Contains("PART")` branches in `OperationParametersListDataGridView_CellEnter`
  and `cmbPrmOptions_SelectedIndexChanged` are guarded by `Not IsPcbBatchStageActive()`, else
  `PCB Part No.` / `Mfr Part No.` drag the operator into the LN shelf-life flow (which `Exit Sub`s
  for a PCB part with no shelf life defined).

**Scope: Rafael only** — product codes beginning `R01`. Every R01 product currently in production
routes through `PCB BAKING IN`; the four on the plain `PCB BAKING` stage were last built March 2025.
(`PCB BAKING` *is* still live for non-Rafael products — 593 WOs — so widening scope later means
handling that stage name too.)

**The gates are PREFIX rows — one `'R01'` row each, not per-product lists.** A derived list of
product codes is a snapshot of the day it ran: a Rafael product released later would have no row,
capture would never run, and its boards would silently carry *no* PCB traceability — the original
defect reintroduced quietly on the products nobody is watching yet. "Remember to re-run the inserts"
is not a control. The scope genuinely *is* a prefix, so it's stored as one.

`SigmaDataHandler.TryGetPcbGate` matches `CHARINDEX(SpecificValue, @ProductCode) = 1` — the **stored**
value must be at the **start** of the product code. Note this is the opposite direction to the
ordinary `getProgramSpecifics` helper, which looks for the passed value *inside* the stored one and
therefore cannot express a prefix; don't "simplify" one into the other. **Longest match wins**, so a
full product code row overrides the prefix row — that's how you carve out a single product or give it
a different effective date without touching code (worked examples at the foot of the config script).

**Three gates** (`Tbl_ProgramSpecifics`, `FrmStageout` / … / `<ProductCode>` / `none`):
- **Capture — `PcbBatchTrace`, opt-in.** Makes the batch data-matrix scan mandatory at
  `PCB BAKING IN` and fills the parameters from it. **No effective date** — capture only *adds* a
  record, never rejects a board, so there's nothing in flight for it to break. Filled cells are
  `ReadOnly` so a date code can't be hand-typed or blanked; `PCB Supplier` stays editable because
  the supplier *name* isn't in the data matrix. Not plant-wide yet only because a product whose PCBs
  carry no scannable label would be blocked by a scan that can't be performed, unverified outside
  Rafael.
- **Linking — `PcbBatchLink`, opt-in per product** (`IsPcbBatchLinkEnabledForWo` / `…ForRun`). This is
  the sharp end: it drops the PCB pseudo-feeder from new runs and makes linking hard-reject a board
  with no bake-in record. Rafael first. Deleting the row is the instant rollback.

  **Effective-dated like `AoiTraceabilityGate`** — cutoff in `SpecificReturnValue` (`2026-08-12`),
  compared against `WorkOrder.WorkOrderDate`. Both call sites key on the **work order**, not just the
  product — `FrmPpRunVal`/`FrmPpRun` at run creation and `FrmPpRunSerialNbLinkNew` at linking — so a
  pre-cutoff work order keeps the old behaviour *end to end*: pseudo-feeder row **and** blanket
  linking. That pairing is the point; gating only one of the two would leave a run with no PCB row
  and no per-batch row, i.e. no PCB record at all. A work order whose date can't be resolved is
  treated as pre-cutoff — never start hard-rejecting on a WO that can't be classified. An
  unparseable cutoff is logged and also treated as pre-cutoff (fails safe, unlike the AOI gate where
  the safe direction is the opposite).

**Tables/scripts** (run once, out of band): `SigmaEms/sql/Tbl_PcbBakingBatch.sql`
(`Tbl_PcbBakingBatch`, `Tbl_PcbBakingSerial` keyed on `SerialNumber` so a re-record supersedes,
`PP_RunItems.PcbBatchID`), `eSig_GetOrCreatePcbRunItemForBatch.sql`, `PcbBatchTrace_Config.sql`
(product gate rows + the `ParametersMaster` rows for `PCB BAKING IN` — names must match
`FillPcbBatchParameters` exactly).

**AOI traceability gate (`FrmAutoStageAOINew` + `FrmAutoStageOutTriAoi`).** These are the two AOI
auto-stage-out forms actually in use — tree nodes `NodeFormAutoStageOutAOINew` and `nodeTriAoi`
(`FrmSigmaEmsMain.vb:585` and `:406`). `FrmAutoStageOutTriPTHAoi` and `FrmPTHAOI2` are **not** gated;
gate them too if they are ever brought back into service, or boards route around the check. A board must not leave AOI if its traceability was
never captured — otherwise the gap surfaces at despatch, when the boards are gone. Opt-in per product
(`AoiTraceabilityGate`); blocks on a missing PP header row, and additionally on a missing PCB batch
record for products on `PcbBatchLink`. Self-clearing — re-checked on each 10s tick, so the board
proceeds by itself once quality completes the records. Distinct from the existing Rafael
*approval* check at `FrmAutoStageAOINew.vb:68-105`, which is work-order-level; this one is per serial.

**Effective-date rule — this is what makes it safe to switch on mid-flight.** The gate applies only
to work orders whose `WorkOrder.WorkOrderDate` is on or after the cutoff carried in the
`AoiTraceabilityGate` row's `SpecificReturnValue` (set to `2026-08-12`). Boards from earlier work
orders were built under the old rules — no PCB batch record, possibly no pool row — and are passed
through untouched, so nothing in flight jams. Same shape as the existing pre-`2025-12-17` carve-out
at `FrmAutoStageAOINew.vb:102`. Resolved **first** in the proc and short-circuits the rest, so an
exempt board costs one seek; a serial whose work order can't be resolved is treated as exempt —
never block a board that can't be classified. Blank cutoff = applies to every work order; an
*unparseable* one is logged rather than silently ignored.

**Keeping it off the server's back.** `PP_TraceabilityLinkNewSerialNbs` is ~6.2M rows. When this
was written its index `PcbaSerialNumber_With_IncludedColumns` was keyed
`(TraceabilityNumber, LinkedDate, PcbaSerialNumber)`, so a lookup by serial alone scanned. **As of
Nov-2026 it is keyed `PcbaSerialNumber`** (a seek), and `UX_PP_TLNSN_TraceNb_Serial`
`(TraceabilityNumber, PcbaSerialNumber)` also exists — see "Duplicate link headers" below. The gate
still reads a **recent-link pool**:
- `Tbl_TraceabilityLinkPool(SerialNumber PK, LinkedAt)` — written by the linking path **in the same
  transaction as the link itself**, so it can never claim a board the link failed for. Linking runs
  minutes-to-hours before AOI, so the fast path hits and the big table is never touched.
- **A hit is a definite yes; a miss means "ask the real table", never "not linked"** — that fallback
  is what stops a board returning from rework, after its pool row was purged, being falsely blocked.
  The pool is a cache, not a second source of truth.
- Self-clearing: `eSig_PurgeTraceabilityLinkPool` (14-day default, bounded `DELETE TOP` so it can
  never become a long lock) is called once per session when the PP linking form opens — no Agent job.
- **Remaining scan case:** a board that genuinely *isn't* linked is in neither table, so it takes the
  fallback each time. Bounded by a 60s per-serial re-check cooldown (`traceGateLastChecked`) instead
  of every 10s tick. `IX_PP_TLNSN_PcbaSerialNumber` removes this case entirely — with the pool it is
  no longer a prerequisite for enabling the gate, just the fix if the fallback shows up in a slow
  query report.
- **All indexes live in `sql/PcbBatchTrace_Indexes.sql` and nowhere else** — the table and proc
  scripts deliberately create none, so index timing stays the DBA's call. Only PK/FK constraints are
  inline, because those are correctness (one bare PCB per board), not tuning.
- `eSig_CheckSerialTraceability` returns two bits from two `EXISTS` seeks — no joins, no aggregation.
- A **pass is cached permanently** (`traceGatePassedSerials`) since records are never un-created; a
  **fail is never cached**, so a quality fix clears the block unaided. Gate state is cached per
  product code, so a disabled product costs nothing after the first file.
- A DB error returns False from `GetSerialTraceabilityStatus` and does **not** block — only a
  definite "no records" stops a board. Never halt the line over a transient error.

**Partial-link fix (same change).** `getRunitemsandlinkSerialNo` was a SELECT plus a row-by-row
insert loop with **no transaction**, which `Return False`d on the first failure — committing a
*partial* link set — and the caller `Exit Sub`d before writing the `PP_TraceabilityLinkNewSerialNbs`
header row, so the operator saw nothing at all (no message, no grid row, linked-qty unchanged) and
would rescan. `PP_TraceabilityLinkNew` has **no unique key** on `(PcbaSerialNumber, RunItemID)` —
only the non-unique `IX_RunItemID` — so the rescan duplicated whatever had already succeeded. The
missing header row also defeats the duplicate guard, since `markTraceability` seeds
`pcbaSerialNumbersSet` from that table (`FrmPpRunSerialNbLinkNew.vb:410-419`).
Now one set-based `INSERT ... SELECT` with `NOT EXISTS`: all-or-nothing, idempotent (a rescan
repairs instead of doubling), parameterized, and one round trip per board instead of N. The
function takes `ByRef errMsg` and the caller shows it. `appendSlNowithRunItems` is left in place
but is no longer on the linking path — it still swallows its exception, so don't put it back in a loop.
Probed on CTMDB: last 2000 linked serials showed 0 duplicate pairs, so the failure is rare, not routine.

## FormWorkOrderOperationChange.vb — Operation Change Undo Journal

`BtnConfirm_Click` rewrites a WO's routing tail by deleting and re-inserting operations, because `WorkOrderOperationID` is `IDENTITY` — a stage inserted mid-routing can never get an ID that sorts into place (`GetWorkorderoperationidlist` and friends order by ID, not `OperationSequenceNumber`). That rewrite used to be unrecoverable: `eSig_UnLinkOperationFromStageBooking` overwrites `WorkOrderOperationID`/`WipStage` without recording the prior values, so `revert_Click` had to *infer* the old links by pairing booking #i with operation #i — unsafe, since any rework/skipped stage/stage-less op shifts the chain and silently rewrites bookings to the wrong operation.

**Fix — capture before-state at Confirm time, replay deterministically on revert:**
- `Tbl_WoOperationChangeUndo` — one batch per Confirm, with `OPMOVED` / `OPADDED` / `BOOKING` / `WIPSTAGE` row kinds. DDL in `SigmaEms/sql/Tbl_WoOperationChangeUndo.sql` (run once).
- `eSig_BeginOperationChangeUndo` / `eSig_CaptureOperationChangeUndo` / `eSig_CaptureAddedOperations` record the batch; `eSig_RevertOperationChange` replays it in one transaction under `XACT_ABORT`. Procs in `SigmaEms/sql/eSig_WoOperationChangeUndo.sql`.
- `BtnConfirm_Click` snapshots each operation immediately before it is moved/unlinked, then records the re-inserted rows.
- `revert_Click` reads the WO from the selected grid row, shows who changed it and what will be restored, then calls `eSig_RevertOperationChange`.
- Stage-outs booked on the new routing after the change are re-pointed to the restored row for the same `OperationName` rather than deleted. A stage the change *added* that doesn't exist in the restored routing is parked on the dummy WO with its bookings intact (count reported) — a real scan record is never destroyed.
- **Journal-only by design:** changes made before this feature shipped have no journal row, so revert reports nothing to restore rather than guessing.

## FormKittingStatus.vb — FG Moved Date

`FG Moved Date` shows when 80% of a work order's serials reached `WipStage = 'Closed'`. Computing this live from `WorkOrderOpSerialNbs` (the 80M+ row plant-wide stage-out history log, indexed only by `SerialNumber`) timed out in production on every grid load. Fix: `WorkOrderSerialNos.ClosedDate` is now stamped once at close time by `eSig_UpdateWipStageForASlNb` — the single shared proc every stage-out path already calls through — so the tracker's read is a cheap column lookup instead of a live aggregation. DDL/backfill in `SigmaEms/sql/WorkOrderSerialNos_ClosedDate.sql` + `..._Backfill.sql` and `SigmaEms/sql/eSig_UpdateWipStageForASlNb_ClosedDate.sql`. The WO-number join also had to account for Sigma's `"-NN"` split-batch suffix, which Baan's raw Production Order number doesn't carry.

## FrmStageRevertBulk.vb — Stage Revert Request

Request/approval screen replacing the shop-floor "Serial Number / Current Stage / Revert Back Stage" Excel sheets that used to be keyed in one-by-one via Clear Last Operation. Code-only form (no `.Designer.vb`), default-instance access, opened from `FrmSigmaEmsMain` tree node `NodeStageRevertBulk` (under **Operation**, labelled "Stage Revert Request") — **no role check to open it**; any Sigma user can submit a request. Only the "Pending Approvals" tab (added at all only if the current user holds **`Sig_QualityRevertApproval`** or `Sig_Admin`) can actually revert or reject — grant the role via `SigmaEms/sql/StageRevertBulk_Role.sql` (run once per approver).

**Three tabs (`tabMain`):**
- **Submit Request** — everyone. Upload the sheet, `Preview` runs the same read-only `ValidateRow` checks the approver will later re-run (so obvious problems — serial not found, missing columns — surface immediately), pick an approver from `cmbApprover` (populated by `GetStageRevertApprovers`: anyone with `Sig_QualityRevertApproval` or `Sig_Admin`), then `Submit Request` calls `SubmitStageRevertRequest` — inserts the header (`Tbl_StageRevertRequest`) plus every row (`Tbl_StageRevertRequestRow`) in one `SqlTransaction`, never leaving a header with no rows or vice versa. Rows are parsed and stored at submission time, not the raw `.xlsx` — the approver's screen loads them exactly like a browsed Excel file, with no file-share/path management and no dependency on the requester's copy of the sheet surviving.
- **My Requests** — everyone. `GetMyStageRevertRequests` lists every request the current user submitted (any status); selecting one drills into its rows (`GetStageRevertRequestRows`) showing per-serial `RowStatus`/`RowMessage` — lets a requester check progress without asking Quality directly.
- **Pending Approvals** — approvers only. `GetPendingStageRevertRequests` lists `Pending`/`InProgress` requests assigned to the current user by name, or **every** such request if they hold `Sig_Admin` (oversight/reassignment cover if the named approver is out). `Open Selected Request` calls `MarkStageRevertRequestInProgress` (flips `Pending` → `InProgress` so the requester/other approvers can see it's being worked, a no-op if already past `Pending`) and loads its rows into the same validate/revert workspace an approver can also reach by directly browsing their own Excel file (`btnBrowse`, ad-hoc — `currentRequestId` stays `-1`, not tied to any request). Both paths converge on the same `rowsToProcess`/`dgvResults` grid so the revert/undo logic below is never duplicated. `Reject Request` (only enabled with a request open) prompts for a reason via `Microsoft.VisualBasic.Interaction.InputBox` and calls `RejectStageRevertRequest`.

**Request lifecycle (`Tbl_StageRevertRequest.Status`):** `Pending` → `InProgress` (as soon as an approver opens it) → `Completed` (once every row's `RowStatus` = `Reverted`, set by `UpdateStageRevertRequestProgress` after each Revert pass — computed set-based in SQL, not assumed from the in-memory grid, so it's correct even if the approver reopens a partially-processed request later) or `Rejected` (terminal, with `RejectReason`). A request that still has `Failed` rows after a revert pass stays `InProgress` and remains in the approver's queue for retry — same retry semantics as before, just now persisted per-row (`UpdateStageRevertRequestRowStatus`) so closing and reopening the request (or the whole app) resumes from what was actually done. `Tbl_StageRevertRequest.BatchID` is stamped from the same undo-journal `BatchID` once a revert pass runs against the request, linking it back to `Tbl_StageRevertUndo` for Undo/History purposes — a request is authorization plumbing in front of the same `clearLastOp`-based revert flow, not a separate mutation path.

**Expected Excel columns** (position-matched; header row optional — a first-column value of `SERIAL NUMBER` is skipped): `SERIAL NUMBER`, `CURRENT STAGE`, `REVERT BACK STAGE`.

**Template download (`btnDownloadTemplate`, Submit Request tab):** the blank sheet is shipped as a binary resource embedded in the assembly — `SigmaEms/Resources/Templates/RevertBackStageTemplate.xlsx`, wired via `My Project/Resources.resx` (`RevertBackStageTemplate`, `System.Byte[]`) and exposed as `My.Resources.RevertBackStageTemplate` (`My Project/Resources.Designer.vb`), same `ResXFileRef` mechanism the form's `.png` resources already use, just with a byte-array type instead of `System.Drawing.Bitmap`. Deliberately **not** a machine-local path or a fileshare path (the pattern `FormMarryChange.vb`/`FrmComponentMaster.vb` use for their templates) — because it's checked into the repo and compiled into the assembly, every build carries its own copy and every user gets the identical file with no dependency on a network path being reachable or a personal folder surviving a reimage. `btnDownloadTemplate_Click` writes the bytes to wherever the user picks via `SaveFileDialog`.

**Why this isn't a thin wrapper around the existing bulk tool (`FormRevertSerialNumbers.vb`):** that tool ignores the sheet's Current Stage / Revert Back Stage columns entirely and just calls `clearLastOp()` once per serial with no validation or per-row reporting. It's left untouched (still reachable from `FrmViewUnitLocation`'s "Clear Last Operation Bulk" button, still gated by hardcoded Windows usernames) — this is a separate, safer path for quality's actual workflow, not a replacement.

**`clearLastOp` (→ `eSig_ClearLastOperation`) only reverts one stage per call and has no target-stage parameter** — the proc itself isn't checked into `sql/` (predates that convention). Its live definition was pulled from CTMDB (2026-09-08) and confirmed: it **ignores the `@LastOpSlNbID` argument passed in** and recomputes `MAX(WorkOrderOpSerialNbID) WHERE SerialNumber = @SerialNumber` itself, rolls `WorkOrderSerialNos.WipStage`/`WipStageGroup` back to that row's stage, then **unlinks that row in place** — `UPDATE WorkOrderOpSerialNbs SET WorkOrderOperationID = -1, SerialNumber = SerialNumber + '(ULK)'` — it does **not** delete the row or touch any secondary table. (A commented-out "Old Method" block at the foot of the proc does delete-and-cascade into `WoReworkChecklist`/`WorkOrderRejectionRemarry`/`WorkOrderOpSerialNbRejections`/`WorkOrderOpSerialNbSubAssemblies`/`WorkOrderOpSerialNbParameters`, but it's dead code, not executed.) To reach an arbitrary "Revert Back Stage", `RevertOneRow` calls it repeatedly, re-reading the actual current stage (`eSig_GetCurrentStageForASerialNumber` via `getCurrentStageForASerialNb`) after every call, until the target is reached — bounded by a **20-step safety cap** and an immediate abort if the stage doesn't change between calls (stuck/proc-failure detection). Neither condition is guessed past silently: the row is marked `Failed` with the point it stopped at.

**Per-row validation before any DB mutation** (`ValidateRow`, run by "Validate File" — a dry run, no writes): the serial must exist (`getWorkOrderIdForASerialNb`) and must not be `Closed`/short-closed or carry any `(...)` marker other than the Fail markers `(Rework)`/`(ReInspection)` (`getWipStageForASerialNb` check). Rework/ReInspection units **are** revertable: `eSig_ClearLastOperation` unlinks the Fail row in place and resets `WipStage` from that row's stage, dropping the marker. `RevertOneRow` keeps stepping while `WipStage` still carries a Fail marker, even when the computed stage already equals the target. Its stuck check also counts a changed raw `WipStage` as progress, because undoing a Fail can leave the computed stage unchanged — both are **hard rejections** (status `Rejected`, `IsReady = False`). It also checks the unit's actual current stage against the sheet's "Current Stage" column, but a mismatch is **not** a rejection — it's flagged status `Mismatch` (shown orange in the grid, `IsReady = True`) so the approver can see the sheet is stale/wrong before confirming, while still being allowed to proceed: `RevertOneRow` always re-reads and steps back from the unit's **actual** stage, never the sheet's claimed one, so a mismatched row can never cause the wrong starting stage to be reverted from. Stage names are compared with `NormalizeStage`. It drops a leading op-seq, whether it is followed by `-` or a space, then drops every non-alphanumeric character. So `"220 X- RAY INSPECTION PTH"`, `"220-X-RAY INSPECTION PTH"` and `"X-RAY INSPECTION PTH"` all compare equal, and a hyphenated name like `"KIT BOX - IWR PACKING"` is not corrupted. **The Revert Back Stage is resolved against the work order's routing (`GetWoRoutingForSerialNb`) during validation, before anything is reverted.** A target that is not in the routing, or is not before the current stage, is **Rejected**. `RevertOneRow` stops on the resolved `TargetSeq`/`TargetNorm`, never on the raw sheet text. An overshoot guard refuses to step below `TargetSeq`. Before this fix, a target that never matched the loop's comparison (a space instead of `-` after the op-seq, e.g. `"220 X- RAY INSPECTION PTH"`) reverted the unit step by step until the 20-step safety cap, all the way back to Kitting.

**Export to Excel (`btnExportResults`, Pending Approvals tab):** dumps `dgvResults` — the grid the approver is currently looking at, from either an opened request or an ad-hoc browsed file — to a new `.xlsx` via `ClosedXML`, header row bold, one row per grid row, columns auto-sized. Exports whatever the grid holds at click time, so run after a revert pass (`AddOrUpdateGridRow` updates `Status`/`Message` in place) to capture actual outcomes rather than just the pre-revert validation preview.

**Audit trail:** every successful revert logs to the existing `BlockedUnblockedSerialNumbers` table (`InsertBlockedUnblockedSN`, `Action = "STAGE REVERT BULK"`) with from/to stage and step count — same generic audit table the Selective Line override uses, no new table needed. Failed/rejected rows are never logged as reverts.

**Retry after a partial run:** "Revert Validated Rows" stays clickable (re-enabled via `HasActionableRows()`) after a run instead of being disabled for the rest of the session — rows already `Reverted` are excluded from the next click's batch (no re-running `clearLastOp` or re-logging a duplicate audit row for a unit already done), but `Failed` rows are retried automatically since `RevertOneRow` re-reads the actual current stage fresh each call, so a retry resumes correctly from wherever it actually got stuck rather than re-doing completed steps.

**Undo — `Tbl_StageRevertUndo` (`sql/Tbl_StageRevertUndo.sql`, procs in `sql/eSig_StageRevertUndo.sql`):** mirrors `FormWorkOrderOperationChange.vb`'s existing undo-journal pattern (capture the before-state at mutation time, replay deterministically). The capture basis is the codebase's own established "last operation for a serial" convention (`GetWorkorderOpsrialnumid`: `MAX(WorkOrderOpSerialNbID) WHERE SerialNumber = @SerialNumber`, used elsewhere e.g. `SigmaDataHandler.vb:6124`) — confirmed exact, since `eSig_ClearLastOperation`'s live definition (pulled from CTMDB) recomputes that identical query itself rather than trusting its own `@LastOpSlNbID` argument, so the app's capture and the proc's target are always the same row. Before every `clearLastOp` call, `RevertOneRow` looks up that row's ID, snapshots the full `WorkOrderOpSerialNbs` row (`GetWorkOrderOpSerialNbSnapshot`) plus the serial's raw `WipStage` (`getWipStageForASerialNb`), and journals it (`InsertStageRevertUndoStep`) under a per-run `BatchID` (`eSig_BeginStageRevertBatch`, allocated once per "Revert Validated Rows" click, same `MAX(BatchID)+1` under `TABLOCKX` pattern as `eSig_BeginOperationChangeUndo`) — **if the journal write fails, the row aborts as `Failed` without calling `clearLastOp`**, so a mutation is never made without its undo record. "Undo / History" (a modal opened from the Pending Approvals tab, not menu-wired — only approvers see that tab) lists every batch ever run through this form (persisted, so it survives closing the form — the mistake may not be noticed until later) and replays one backwards via `eSig_UndoStageRevertBatch`, which re-inserts the captured rows with their **original** `WorkOrderOpSerialNbID` (`IDENTITY_INSERT`, so anything else referencing that ID and untouched by `clearLastOp` stays valid) and restores each serial's `WipStage` to the value captured at its first step in the batch, all in one `XACT_ABORT` transaction; a batch can only be undone once (`IsUndone` flips for the whole batch atomically). After a successful undo, `RevalidateLoadedRows()` re-runs `ValidateRow` against whatever sheet is still loaded so the main grid reflects the restored state.

**Limitation resolved (was documented as open in `Tbl_StageRevertUndo.sql`, confirmed closed 2026-09-08):** `eSig_ClearLastOperation`'s live proc body never deletes the `WorkOrderOpSerialNbs` row — it only sets `WorkOrderOperationID = -1` and suffixes `SerialNumber` with `(ULK)`, an unlink-in-place, not a delete — and touches no secondary table (`WorkOrderOpSerialNbRejections`, `WorkOrderOpSerialNbSubAssemblies`, `BackendTraceabilityLinkSlnbs`, `Tbl_StageLabelPrint`). So there is nothing keyed to that row for the undo journal to miss; its core-row-+-`WipStage` scope is already complete for the proc as it actually runs today. (The delete/cascade path only exists as commented-out dead code in the proc — if `eSig_ClearLastOperation` is ever changed to run that path for real, this journal would need to be revisited.)

**Correction (Oct-2026) — two gaps the "resolved" note above missed:**
- **Sub-assembly marriages.** Leaving `WorkOrderOpSerialNbSubAssemblies` untouched is *not* harmless: `isSubAssySlNbAlreadyExist` matches on `SubAssemblySerialNb` alone, so a reverted unit's own sub-assemblies read "already linked" (to its dead `(ULK)` booking) when it is staged out again at the marriage stage — LM2853-A93171-002 at LABEL PLACEMENT, batch 47. `RevertOneRow` now calls `ReleaseStageRevertSubAssemblies` → `eSig_ReleaseStageRevertSubAssemblies` after the loop (even at 0 steps, so a retry finishes it): suffixes `SubAssemblySerialNb` with `(ULK)` on marriages whose parent is `serial + '(ULK)'` with `WorkOrderOperationID = -1`, journalled in `Tbl_StageRevertUndoSubAssy` in the same transaction. Idempotent; also sweeps leftovers from earlier reverts/Clear Last Operation. A release failure marks the row `Failed` ("stage reverted but marriages not released") for retry. Scripts: `sql/Tbl_StageRevertUndoSubAssy.sql`, `sql/eSig_StageRevertSubAssyRelease.sql`.
- **Undo never re-linked the booking.** Its `IDENTITY_INSERT` re-insert is guarded by `NOT EXISTS`, and since the row is never deleted it never fired — Undo restored `WipStage` but left every booking `(ULK)`. `eSig_UndoStageRevertBatch` now UPDATEs the row back to its captured `WorkOrderOperationID`/`SerialNumber`, restores released marriages whose parent is live again, and refuses (no changes) if a serial was staged out again since the revert, a later not-undone batch reverted the same serial, or a released sub-assembly is now married to a live booking.

**Email notifications (`Mailer.vb`):** three functions follow the file's existing per-recipient pattern (`itadmin@centumelectronics.com` sender, `automail.centum.in:25`, HTML table body) rather than the fixed-distribution-list pattern most other `Mailer` functions use, since the recipient here is a specific individual, not a standing list. `sendStageRevertRequestSubmittedMail` fires on submit (to the assigned approver), `sendStageRevertRequestClosedMail` fires when a request reaches `Completed`/`Rejected` (to the requester), `sendStageRevertRequestReassignedMail` fires on reassignment (to the new approver). Each returns `Boolean`, and every call site in `FrmStageRevertBulk` checks it: a notification failure (no email resolvable, or the send itself throwing) never blocks or is mistaken for the underlying DB action (submit/revert/reject/reassign) having failed — that action already committed — but the user performing the action gets an explicit warning naming who couldn't be reached, so they know to follow up manually rather than assume the other person was told. `NotifyRequesterClosed` / `CheckAndNotifyIfRequestCompleted` mirror this: they return `Boolean` (`True` = nothing to report, or notified fine; `False` = a real recipient existed but couldn't be reached) rather than silently swallowing, for the same reason.

**Email/display-name resolution — `LoginNames` join key gotcha, and the `EmpMasterList` fallback:** `LoginNames.UserLoginName` is the actual Sigma login ID (matches `Login.UserName`/`currentUserName`); `LoginNames.UserName` is confusingly the **display name**, not a login id — confirmed by the existing `SigmaDataHandler.GetUserName(UserLoginName)`, which returns `LoginNames.UserName` for a given `UserLoginName`. `GetEmailForLogin` and `GetDisplayNamesForLogins` both join on `UserLoginName` — joining on `UserName` instead would silently return zero rows rather than error. As of 2026-09, `LoginNames.EmailID` is blank for every account checked, so `GetEmailForLogin` falls back to `CentumEMS.dbo.EmpMasterList` (a **different database**, reached via three-part naming on the same `SigmaEmsConn` connection — same server, same `mis` login, no second connection needed). There is **no shared key** between Sigma's `Login`/`LoginNames` tables and `EmpMasterList` at all — `EmpMasterList.EMID` is an unrelated internal employee id (e.g. login `E13549`'s `EMID` is `1174`, not `13549`) — so the fallback is a best-effort **name** match: exact (`LoginNames.UserName` vs `EmpMasterList.Name`) first, then a first-name-word `LIKE` match, since `LoginNames.UserName` is sometimes an abbreviated form of the full name (e.g. `"Devesh T"` vs `EmpMasterList`'s `"Devesh Thakur"`). **Accepted risk, explicit product decision:** the `LIKE` fallback can match the wrong person if two employees share a first name — there's no way to guarantee correctness without an actual shared key, which doesn't exist today. `GetStageRevertApprovers` returns a `DisplayText` column (`"Full Name (LoginID)"`, falling back to just the login ID via `COALESCE` when `LoginNames` has no match — this part is unaffected, since `LoginNames.UserName` itself is populated) for `cmbApprover`'s `DisplayMember`/`ValueMember` binding; grids showing raw login IDs (`My Requests`, `Pending Approvals`) resolve them via `GetDisplayNamesForLogins` (one bulk query, not one per row) through the form-local `DisplayNameFor` helper. `GetStageRevertApprovers`'s `WHERE` is **`Sig_QualityRevertApproval` only** — deliberately not `OR Sig_Admin`, since `Sig_Admin` is a broad catch-all many people already hold for unrelated things and previously flooded the dropdown with non-approvers; `Sig_Admin` still sees every request in the Pending Approvals **queue** (`GetPendingStageRevertRequests`, `isAdmin` param) as oversight — a different concern from who a *new* request can be assigned to.

**Partial/bulk reject (`RejectStageRevertRequestRows`):** an approver can select specific rows in the results grid (`dgvResults.MultiSelect = True`) and reject just those via "Reject Selected Rows", instead of only being able to reject (or not) the whole request — useful for a mixed-quality sheet where some serials are fine and some are wrong/duplicate. Rejected-selected rows get `IsReady = False` so they drop out of `HasActionableRows`/the next revert pass without being deleted from the request. `UpdateStageRevertRequestProgress`'s completion predicate treats a row as terminal when `RowStatus` is `Reverted` **or** `Rejected` (not just `Reverted`) — a request can reach `Completed` with a mix of both, meaning "nothing left for the approver to do," not "every row succeeded." The method's `batchId` parameter is `Optional ... As Integer?` specifically so a per-row reject (no `clearLastOp` call, no batch) does not overwrite a real `BatchID` an earlier revert pass may have already recorded on the same request. The predicate uses `ISNULL(RowStatus, '')`, because untouched rows are `NULL` and a bare `NOT IN` treats them as terminal. Without it, rejecting a few rows before any revert pass closed the whole request. When an approver reopens a request, approver-`Rejected` rows stay `Rejected` (`IsReady = False`); they are not re-validated back to Ready.

**Raising rejected rows again (`btnRaiseAgain`, My Requests tab):** rejection is terminal on the original request. "Raise Rejected Again" copies that request's `Rejected` rows into a **new** request for an approver the requester picks. If the whole request was rejected, it copies every row not already `Reverted`. The new rows start with `RowStatus NULL`, are validated fresh, and can be reverted normally.

**Reassignment (`ReassignStageRevertRequest`):** "Reassign..." in the Pending Approvals tab opens a small picker (same `GetStageRevertApprovers` list) and updates `Tbl_StageRevertRequest.AssignedTo` only — `Status` and whatever rows are already `Reverted`/`Rejected` are untouched, so reassigning mid-request doesn't lose progress. Available to whoever currently has the request open (they got there through the same role-gated tab, so no extra permission check is needed) — including `Sig_Admin`, who can open and reassign any pending/in-progress request as oversight cover if the named approver is out.

## Rejection-flow retest failure (Fail at a `[...]` stage in FrmStageOut)

A board that failed a stage, was reworked and is in a retest loop has `WipStage = 410-FINAL VISUAL INSPECTION[390-FUNCTIONAL TEST]` (one open `TblRejectionFlow` row per remaining retest stage; `GetRejectionFlowId` picks the lowest open one). **Failing it used to be impossible:** `DoFailStageOutForRejectionFlow` opened a transaction but never attached it to its commands (the driver rejected every UPDATE), and the screen passed an empty defect table — only one rejection-flow fail was ever saved (2018). That method is gone.

**Design — the fail is recorded on the ORIGINAL booking, so ReInspection / Debug / Rework work unchanged:**
- `SigmaDataHandler.FailRejectionFlowToOriginalBooking` (one transaction): inserts the on-screen defects into `WorkOrderOpSerialNbRejections` against the booking that started the flow (`TblRejectionFlow.WorkOrderOpSerialNbID`) as a new `RejectGroupNumber`, with **`FailedAtStage`** = the retest stage (`390-FUNCTIONAL TEST`); sets that booking `PassFail='F'` / `RejectCount`; sets `WipStage` to `410-FINAL VISUAL INSPECTION[390-FUNCTIONAL TEST (ReInspection)]`. The retest `TblRejectionFlow` row is **left open and untouched** — the board retests at the same stage afterwards, and Failure Analysis does not see it as a second failure. DDL: `sql/WorkOrderOpSerialNbRejections_FailedAtStage.sql` (`FailedAtStage NVARCHAR(200) NULL`, run once; NULL = failed at the booking's own stage).
- Marker: `(ReInspection)` when the retest stage's group is `04-TEST` (looked up **without** the `390-` prefix — `OperationMasterList.BookingStage` has none), else `(Rework)`. The marker sits **inside** the brackets.
- A pending board scanned again at Stage Out gets "failed at … and is pending ReInspection/Debug/Rework".
- **ReInspection** is unchanged (eligibility = status contains `ReInspection`; Pass → `(Debug)`, Fail → `(Rework)` by text REPLACE, which works inside the brackets). **Debug**: for a retest failure (`GetLatestRejectGroupFailedAtStage`) a fault needs a Repair Action + description (Rework is skipped), and completing Debug — fault found or NDF — closes the retest-failure defects (`CompleteRejectionFlowDefects`) and strips ` (Debug)`, so the board is back at `…[390-FUNCTIONAL TEST]`. **Rework** (reached via ReInspection Fail): completing it only strips ` (Rework)` — **no new retest loop** (`RejectionFlowEntry` returns early) and no Lam test-routing (`DecideRouteForLAMTest` reads the first 3 chars of WipStage, which would now be the FVI seq). Normal failures (no `FailedAtStage`) behave as before. The three forms show the retest stage in the title bar and a one-time popup.
- Failure Analysis Section 1 shows these defects under the `FailedAtStage` stage (not the FVI booking's). **View Unit Location** (`FrmViewUnitLocation`) has a code-added **"Failed At"** column on the rejections grid (the typed `DataSetReports` table has no `FailedAtStage`, so it is filled after each grid fill by `ShowFailedAtStages` from `GetFailedAtStagesForBooking`, matched on `RejectedDate` + `DefectCode` + `ComponentLocation`): normal defects show the booking's own stage, retest failures show "Rejection flow: 390-FUNCTIONAL TEST" in orange.
- Not counted towards the Lam "more than 2 Functional Test rejects → scrap" rule (that reads `RejectCount` of the FT booking); the Scrap checkbox in Rework still works.
- **WipStage length:** `WorkOrderSerialNos.WipStage` is NVARCHAR(200), and these statuses reach ~63 characters (`410-FINAL VISUAL INSPECTION[390-FUNCTIONAL TEST (ReInspection)]`). The typed datasets capped `WipStage` at **50** (`DataSetReports`: `WorkOrderWipQty`, `WorkOrderWipStageSerialNbs`, `WorkOrderDetailsForSerialNb`; `DataSetPPC`: one table), and a value over the limit makes `Fill` throw `ConstraintException: Failed to enable constraints` (Cook Book, View Unit Location). All four are now 200 in both the `.xsd` and the generated `.Designer.vb` (`columnWipStage.MaxLength`) — when adding a typed table that carries WipStage, use 200, not 50.
- **Orphaned flow rows:** `GetRejectionFlowId` joins `WorkOrderOpSerialNbs` and skips open rows whose booking was deleted (an old delete-based stage revert leaves them open). Picking one made every retest Fail hit `FK_WorkOrderOpSerialNbRejections_WorkOrderOpSerialNbs` (CTMB26220692, Oct-2026). A board whose WipStage bracket was set from such a row still needs its WipStage corrected to the live row's stage.
- Needs the column: where the DDL has not been run, the Failure Analysis screen errors (and the Lam FVI validation gate, which opens it, blocks); the helper lookups swallow the error and return "".

## FrmCTBInput.vb — Credit Plan Upload

Menu: Planning → Credit Plan Upload, role-gated on `Sig_CreditPlanUpload` (`FrmSigmaEmsMain.vb`'s `Case "NodeCreditPlanUpload"`).

Browse an `.xlsx` (ClosedXML) → preview in `dgvPreview` → Upload does a full **replace-all**: `SigmaDataHandler.SaveCreditPlanData` deletes and reinserts every row of `Tbl_CreditPlan` (plus its subassembly breakdown) in one transaction — there is only ever one "current" plan, no history kept, no confirmation prompt (Browse + Upload is the whole flow, by product decision). Header matching in `ReadCreditPlanExcel` is by column **text**, not position (case/space-insensitive: "FG Item No" → `FGItemNo`, "UP" → `UnitPrice`, "Plan Revenue $" → `PlanRevenue`), so extra columns in the sheet (e.g. a stray "S.No"/"Duplicate") are ignored rather than shifting every field over. `btnDownloadTemplate` generates a blank template on the fly with the exact recognized headers — no embedded binary resource to keep in sync.

**Subassembly breakdown (`Tbl_CreditPlanSubassembly`):** for every FG uploaded, `SaveCreditPlanData` first fetches its subassembly rack breakdown via `GetSubassembliesForFgItems`, a BOM-explosion query (`cen_mis.dbo.FUNC_BOMITEMS` joined to `lnproddb.dbo.ttcibd001101`) run against **`LnDbcon` / server `CENDBS\LNDB`** — a different physical SQL Server than `SigmaEmsConn`/CTMDB, so it can never be one cross-server statement: the lookup runs first (read-only) and only on success does the `Tbl_CreditPlan`/`Tbl_CreditPlanSubassembly` transaction begin. An FG with no subassembly match still gets its own `Tbl_CreditPlan` row with zero child rows.

**Tables:** `Tbl_CreditPlan` (Project, FGItemNo, FGItemDescription, UnitPrice, PlanQty, PlanRevenue, UploadedBy, UploadedAt — no `Category` column, dropped as unused) and `Tbl_CreditPlanSubassembly` (CreditPlanID FK `ON DELETE CASCADE`, FGSubassemblyItemNo, FGandSubassItemDescription, ReqQty). DDL applied out-of-band, not checked into `sql/`.

**Reports page auto-discovery:** any stored procedure named `Report_*` is picked up automatically by the Reports page (`FrmReports.vb`, via `dbo.eSig_StoredProcedureListForReports`) — no manual registration. `Report_CreditPlanWithSubassemblies` (LEFT JOIN of the two tables) ships for this feature.

## SerialNumberShortClose.vb — Serial Number Short Close

Menu: Operation → Serial Number Short Close. Excel upload (`SerialNumber` column) → sets `WorkOrderSerialNos.WipStage`/`WipStageGroup = 'Short Closed'`, then mails the `Tbl_ProgramSpecifics` (`FrmStageOut`/`SerialNumberShortClose`) list.

- **`Sig_SLShortClose`** — unrestricted (`UpdateShortClosed`, any stage, no checks). Unchanged.
- **`Sig_PlanningShortClose`** (planning, used only when the user lacks `Sig_SLShortClose`) — only serials whose current `WipStage` **name** (op-seq prefix stripped, exact match, any op-seq) is `KITTING`, `KIT IDENTIFICATION`, `PCBA TRACKING LABEL PLACEMENT`, `PCBA LASER ETCHING` or `STAGE IN` (`PlanningShortCloseAllowedFilter`). `STAGE IN TOP`/`BOT`, `BACK END STAGE IN`, `BOX BUILD STAGE IN` and `(Scrap)`/`(Rework)`-marked stages don't qualify. `GetPlanningShortCloseBlockers` validates the whole file first; if **any** serial is past those stages/not found/already closed, nothing is closed and the blockers are listed in a popup. `ShortCloseUnstartedSerials` then closes all in one transaction, re-checking the same filter inside the `UPDATE` (rolls back everything if a serial was staged out meanwhile) and auditing each to `BlockedUnblockedSerialNumbers` (`Action = 'PLANNING SHORT CLOSE'`, `Remarks` = the stage it was closed from; `Action` is `varchar(20)`). Role script: `SigmaEms/sql/PlanningShortClose_Role.sql`.

## Buyoff gate — Buyoff Process portal ↔ Stage-Out

The **Buyoff Process portal** (`http://centumweb/apps/Buyoff`) lives in the **CentumEmsWebsite** repo (`Controllers/BuyoffController.vb`, `Views/Buyoff/Index.vbhtml`). Quality (EmpMasterList department "quality" or "IT") scans a serial, and the portal records a buyoff for that serial's product + current stage + shift in `CentumEMS.dbo.TblBuyoff`, after the stage's CTQs (`WorkOrderOperations.CTQs` of the serial's own WO) are confirmed. On the same page, Quality maintains **`CentumEMS.dbo.TblBuyoffRequirement (ProductCode, StageName)`**, the product/stage pairs that need a buyoff every shift. Products are picked from Sigma `WorkOrder` and stages from that product's `WorkOrderOperations.Stage`, so nothing is hand-typed. Adds and removes are logged in `TblBuyoffRequirementLog`. DDL: `CentumEmsWebsite/App_Data/Buyoff_ProductStageGate.sql` (run once).

- **Gate:** `FrmStageOut.IsBlockedByBuyoff` → `SigmaDataHandler.IsBuyoffPendingForStage(productCode, bookingStage)` blocks stage-out when the pair is listed and has no buyoff this shift. It runs in `txtSerialNb_KeyDown` (after the humidity check) and again in `markStageOut` (Save-button path), plus once per work order at the top of `btnWoStageOut_Click` (`IsBlockedByBuyoffForProduct`), so the WO loops don't pop one warning per serial. One query, two key seeks, three-part names into CentumEMS on the same server.
- **Stage name = `WorkOrderOperations.Stage`** = `bookingStage` = the name part of `WipStage`. **Not** `OperationName`, which differs for many stages (`PRI TOP` vs `POST REFLOW INSPECTION TOP`).
- **Shift:** computed from the **DB server clock** by both the portal and Sigma: 06–14 = 1, 14–22 = 2, 22–06 = 3; shift date = `CAST(DATEADD(HOUR, -6, GETDATE()) AS DATE)`, so 00:00–06:00 is the previous day's shift 3. Change it in both places or neither.
- **Fails open:** a DB error (e.g. the DDL not run yet) logs a status line and does not block.
- A serial in rework / debug / re-inspection or a retest loop (WipStage containing `(` or `[`) can't be the buyoff sample.
- Not gated: `FormStageOutBulk`, the AOI auto-stage-out forms, and other auto-stage-out paths.

## Stage resistance readings — ELECTRICAL TEST (R01H83931B)

A product/stage can require an **instrument asset number + a list of resistance readings** at manual stage-out, each reading **< limit (default 1 Ω) to Pass**; Fail is allowed with any reading. Config only — `Tbl_ProgramSpecifics` `FrmStageOut` / `StageOhmMeasurement`, `SpecificValue` = product code (exact), `SpecificConditions` = stage without op-seq (exact), `SpecificReturnValue` = `LIMIT=1;<point>;<point>…`. First row: R01H83931B / ELECTRICAL TEST, 8 points `P7V5_GYRO (P3-1 TO J1-1)` … `DGND (P3-8 TO J1-8)` (SpecificsID 3872, request Naresh 14-Nov-2026). `ParametersMaster` can't do this — it is keyed by stage name only, and ELECTRICAL TEST is shared with R01FTNM31000B / T09LDUK10110352-07.

- `SigmaDataHandler`: `GetStageOhmMeasurementConfig`, `StageOhmMeasurementConfig` (`ParameterNameFor(point)` = `"<point> (Ohm)"`, asset = `INSTRUMENT ASSET NUMBER`), `TryParseOhmReading` (plain number, optional `ohm`/`Ω`; rejects k/M/m prefixes, commas, negatives).
- `FrmStageOut`: `AddStageOhmMeasurementRows` adds the rows at stage selection (before the grid-visibility check); the generic "all parameters filled" check makes them mandatory; `CellEndEdit` rejects non-numeric readings and warns at/over the limit; `StageOhmReadingsOk` (in `markStageOut`, re-read for the serial's own product) blocks a Pass with any reading ≥ limit and blocks if the rows aren't on screen; `ClearStageOhmReadings` blanks the readings after each saved board (asset number kept); work-order stage-out is refused.
- **`BlockManualStageOut` is bypassed for a product/stage with this config** (`… And stageOhmConfig Is Nothing`) — R01H83931B/ELECTRICAL TEST was "Auto Sigma only" (AutoSigmaPlus books it from the Weetech PDF log). The block row (2938) is deliberately left in place so builds without this code stay blocked. **AutoSigmaPlus was not changed** (user decision): if it is still run on this stage it can book Pass from the tester log without readings.

## Humidity Chamber ↔ Stage-Out gate

`FrmHumidityChamberLog.vb` logs boards IN/OUT of the humidity chamber (`Tbl_HumidityChamberLog`: WorkOrderNumber, ProductCode, Project, SerialNumber, SlNo, WipStage, Remarks, INDateTime, INBy, OUTDateTime, OUTBy — an open/IN entry has `OUTDateTime IS NULL`). `FrmStageOut.txtSerialNb_KeyDown` blocks stage-out for **any** stage while a serial has an open entry (`SigmaDataHandler.IsSerialInHumidityChamber`), checked immediately after the "Scan Valid Serial Number" guard — applies regardless of product/stage, since a board only has one current stage at a time.

## FrmPpTraceabilityRelink.vb — Manual component-link correction

Standalone tool (Sig_Admin only, menu: Operation → PP Traceability Relink) for when a serial was linked to the wrong lot/date-code/receipt row of a component. **Code-only form** (`Inherits Form`, no `.Designer.vb`/`.resx` — all controls built in `InitUI()`), same pattern as `InitoTestLogCapture.vb`. Does not touch `FrmPpRunVal.vb`/`FrmPpRunSerialNbLinkNew.vb`.

Flow: enter Traceability Number + Component Part Number → Load Rows lists every `PP_RunItems` row for that pair (one per lot/reel generation) → pick the correct one as Target → paste serials or upload an Excel list (first column, header auto-skipped) → Check Links (Highlight) previews each serial's current state (green = already correct, yellow = linked to a different row of this component and will move, blue = not linked yet) → Link commits.

**The relink never requires identifying which row was "wrong"** — `SigmaDataHandler.RelinkPpTraceabilitySerials(traceabilityNumber, componentPartNumber, targetRunItemId, serials)` removes any existing `PP_TraceabilityLinkNew` row for that serial at a *different* `RunItemID` belonging to the same `(TraceabilityNumber, ComponentPartNumber)`, then links to the target (no-op if already there). `GetCurrentLinksForSerials` (the preview query) pre-filters `PP_TraceabilityLinkNew` to only candidate `RunItemID`s before joining on serial number — a bare join on `PcbaSerialNumber` alone pulls in every *other* component that serial is linked to as well (a board can have 100+ link rows, one per BOM component).

**Gotcha:** `WITH cte(col) AS (VALUES (...))` is **not valid T-SQL** on its own — a table value constructor needs `SELECT ... FROM (VALUES ...) AS alias(cols)`. Both `GetSubassembliesForFgItems` and `GetCurrentLinksForSerials` use the wrapped form; don't simplify it back.

**Bulk Relink (Multi-Traceability) Excel** — a separate, independent path for correcting many serials across **multiple** Traceability Numbers and components in one upload, instead of the one-Traceability-Number-at-a-time flow above. Each row in the file fully specifies itself: `TraceabilityNumber, SerialNumber, ComponentPartNumber, IgaReceiptNumber, LotNumber, ManufacturerDateCode` (header text matched case/space-insensitively, any column order; aliases like `PartNumber`/`ReceiptNumber`/`DateCode` also accepted). `SigmaDataHandler.BulkRelinkPpTraceabilityFromCombinations` looks up, per row, the `PP_RunItems` row under that Traceability Number whose Component Part Number + Receipt + Lot + Date Code **all** match exactly (`LTRIM(RTRIM(...))` on both sides) — if found, relinks the serial there (same delete-different-row-then-link logic as the single-pair flow); if not found, the row is left untouched and reported back as "Not Found," never linked speculatively. Results (one row per upload row, with a `Status` column) reuse the same `dgvSerialPreview` grid.

**Known gotcha (unresolved as of 2026-09-28):** if a required column's header isn't recognized (e.g. a real file used `"Board Sl.No"` for the serial column, which wasn't in the alias list), `ReadBulkRelinkExcel` silently leaves that field blank for every row rather than failing — and since the *other* columns can still resolve to a real `PP_RunItems` row, the tool reports "Linked" for every row while actually inserting `PP_TraceabilityLinkNew` rows with an **empty `PcbaSerialNumber`**, touching none of the real boards. This has already happened at least 7 times in production (`PP_TraceabilityLinkNew` rows with `PcbaSerialNumber = ''`, e.g. `RunItemID`s 2130344, 2164354, 2156655, 2164353, 2164355, 2164362, 2158854) before being traced to this cause. Fix identified but not yet applied: recognize `"Board Sl.No"` as a `SerialNumber` alias, and — more importantly — make `ReadBulkRelinkExcel` throw immediately if any of the six required fields has no matching header, instead of silently proceeding with blanks. Until that lands, treat any "N of N linked" result with suspicion if the uploaded file's headers weren't triple-checked against the expected list, and clean up any `PcbaSerialNumber = '' OR PcbaSerialNumber IS NULL` rows found in `PP_TraceabilityLinkNew`.

## FrmPpRunVal.vb — Sig_Admin manual component edit/add/delete

By default every `PP_RunItems` grid column is `ReadOnly` and the grid can't add/delete rows. For `Sig_Admin` only (checked in `FrmPpRun_Load`), all 20 previously-locked columns are unlocked in code — edits save through the form's existing `saveData()`/`PP_RunItemsTableAdapter.Update`, the same mechanism every other editable column already used, so no new save path was needed. `SelectForReelChange` is deliberately left alone — its editability is already managed dynamically elsewhere (a `CellEnter` handler toggles it per-row based on `ReelChanged`).

Two admin-only buttons, added **in code** (not the Designer — this file's `.Designer.vb` is 1300+ lines of hand-tuned coordinates, too risky to hand-edit for a rarely-used admin convenience):
- **Add CPN** (`btnAddComponent`) — prompts for Part Number / Description / Qty Per Board / Feeder Position, inserts via `SigmaDataHandler.AddPpRunItemManually` as a first-generation row (`SetNumber`/`ChangedSetNumber`/`ReelChanged`/`SelectForReelChange` = 0), matching how BOM-sourced rows are created.
- **Delete CPN** (`btnDeleteComponent`) — reads the selected row via `PP_RunItemsBindingSource.Current` (`RunItemID` isn't a displayed grid column, so it can't be read via `Cells("RunItemID")`). `SigmaDataHandler.DeletePpRunItemIfUnscanned` only deletes if `LotNumber` **and** `IgaReceiptNumber` are both blank — enforced in the `DELETE` statement itself, not just checked in the UI first. Does **not** check for existing `PP_TraceabilityLinkNew` rows — a component with no reel scanned yet can still have serials blanket-linked to it.

Both buttons are positioned relative to existing controls (`btnapprove.Right`, `LinkLabelKitIssueRpt.Bottom`) rather than hardcoded coordinates — this form's `AutoScaleMode = Font` auto-scales every Designer-placed control at runtime to the machine's display/font settings, but a control added programmatically in `Load` does **not** get that same scaling, so a hardcoded pixel position can land somewhere other than intended depending on the machine's DPI.

## Reel balance controls — linking / reel change / AOI (MOM 29-Sep-2026)

**Reel-change mechanics (DB-side, not in the repo):** manual *Change Reels* → `eSig_PpAppendReelChange` inserts a fresh row per ticked row and sets the old one `ReelChanged = 1`. *Advance Reel Change* → `eSig_PpAppendAdvanceReelChange` only **stages** ticked rows in `PP_RunItems_Advance`; trigger `trg_AfterUpdate_PP_RunItems` swaps them in by itself once `BalanceQty < QtyPerBoard` **and** the advance row is verified. Balance is decremented by `Trg_UpdateBalanceQuantity` on the `PP_TraceabilityLinkNewSerialNbs` header insert.

- **Manual reel change interlock (always on):** `FrmPpRunVal.btnChangeReels_Click` checks every ticked row via `SigmaDataHandler.GetSelectedReelsNotExhausted` (per feeder, `BalanceQty >= QtyPerBoard` = not exhausted — the advance trigger's rule). It replaced `eSig_AllowReelChangeOver`, which was per **part number**, looked only at `MAX(RunItemID)` of that part, and was called only for the last ticked row — so with one part on two feeders (A1/A2) a reel with balance could be changed. On block the cleared ticks are saved, else a stale `SelectForReelChange = 1` stays in the DB. `FrmPpRun.vb` (unused) still has the old check.
- **Linking block (`PpLinkBalanceGate`, plant-wide `'*'` row):** `FrmPpRunSerialNbLinkNew.linkBalanceBlockReason` refuses the board (stop-icon pop-up, before any link row is written; a panel scan stops at the first block) when a live reel can't supply it (`GetFeedersShortForNextBoard`), or when more than one legacy `'PCB'` row of the same part is live (`GetPcbPartsWithMultipleLiveRows` — a leftover from a manual correction; on `E26003850-01` it gave 45 boards four PCB date codes each).
- **The stop must apply verified Advance reels first.** The advance swap trigger only runs on an UPDATE of the old row — normally the link's balance decrement. An advance reel verified *after* the old reel ran out therefore never swapped in: the stop refused the next board, so no decrement, so no swap (26400009, 29-Sep-2026 — freed by hand-editing `LoadedQty`). `linkBalanceBlockReason` calls `SigmaDataHandler.ApplyVerifiedAdvanceReels` before the short-reel check: it sets `SelectForReelChange = 1` on short live rows that have a verified advance row, which fires the trigger (its swap step reads `inserted`, so the value must be set by that UPDATE). Manual stop-gap for older builds: root `sql/Unstick_AdvanceReel_ByTraceability.sql`.
- **One PCB date code on batch-linked runs:** `getRunitemsandlinkSerialNo(..., excludeLegacyPcbRow)` leaves the legacy `'PCB'` pseudo-row (`FeederPosition = 'PCB'`, `PcbBatchID IS NULL`) out of the fan-out when `IsPcbBatchLinkEnabledForRun` — a run created before the gate covered it otherwise linked each board to the pseudo-row **and** its batch row (`E26004262-01`).
- **AOI negative-balance block:** `eSig_CheckSerialTraceability` gained `@CheckNegativeBalance` / `@IgnoreLegacyPcbRow` / `@NegativeCheckFromDate` and returns `HasNegativeBalance` (board linked to a reel with `BalanceQty < 0`, reached via WO → `PP_Run` → `PP_RunItems` → `PP_TraceabilityLinkNew.IX_RunItemID`, not the 5.67M-row header table). The params are sent **only** for products with a `PpLinkBalanceGate` row, whose `SpecificReturnValue` is the effective WO date — older WOs went negative routinely (84 of 147 runs in a 14-day sample had a live reel already short) and must not be held. `AoiTraceabilityGate` also got a plant-wide `'*'` row (the "never linked" hold); the PCB-batch part of it still follows `PcbBatchLink` (R01 only). Both HasSmtLink's fallback and the negative check look up by serial on `PP_TraceabilityLinkNew` (`IX_PP_TraceabilityLinkNew_PcbaSerialNumber`, a seek) — **not** `PP_TraceabilityLinkNewSerialNbs`, whose serial index `IX_PP_TLNSN_PcbaSerialNumber` was never created. Re-run the proc script **before** inserting the gate rows. Config: `SigmaEms/sql/PpLinkBalanceGate_Config.sql`.
- **"Linked" at AOI = header row, per run of the board's own WO.** `HasSmtLink` needs the pool or a `PP_TraceabilityLinkNewSerialNbs` header on a run the board has link rows in, **and** every run of the board's **own** work order that it has link rows in must have its header. A link row alone proves nothing: the Relink tool's "will add" path writes link rows with no header (5 `ESC260207-01` boards linked on BOT, never on TOP), and a header save can fail after linking wrote all component rows (no header also means the reels were never charged — the balance trigger fires on the header). Runs of *other* WOs are ignored on purpose: corrections link a board to the reel it really used on another WO's run, with no header there (103 boards in a 14-day sample). Linking itself never writes a partial link set, so there is no per-component completeness check.
- **SMT only.** The AOI gate (both forms) acts only while the board's `WipStage` contains `AOI` and not `PTH` — stages in use are `AOI TOP`/`AOI BOTTOM` (SMT) and `AOI PTH-TOP`/`AOI PTH-BOTTOM` (PTH). A board skipped for that reason is **not** added to the passed cache, so it is still checked when it reaches SMT AOI.
- **Duplicate link headers (fixed 05-Nov-2026).** Two stations link the same boards: the conveyor auto-scanner, and a catch-up station before AOI that scans every board so the conveyor's misses get linked. `markTraceability`'s "already linked" check read only `pcbaSerialNumbersSet` (loaded when the traceability number is entered), so the catch-up PC linked every board again — 74,302 extra header rows on 1,132 traceability numbers since 2022, each one firing `Trg_UpdateBalanceQuantity` and charging the reels twice (false "CHANGE REEL NOW", false balance stops, AOI negative-balance holds), and letting the linked count pass the WO qty. Component link rows were never doubled (skip-if-exists).
  - **DB:** `trg_PP_TLNSN_SkipDuplicateLink` (INSTEAD OF INSERT) silently skips a header for a board already linked to that traceability number, so **old builds keep working** — the DataAdapter save still reports success (verified with the typed adapter's exact `INSERT; SELECT … SCOPE_IDENTITY()`). Side effect: the client no longer gets the new `TraceID` back; read it from the DB (`getTraceIDForSlnb`). `UX_PP_TLNSN_TraceNb_Serial` is the backstop for a same-instant insert. Deleted rows backed up in `PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105` (with `KeptTraceID`). Script + rollback: `sql/PP_TraceabilityLinkNewSerialNbs_NoDuplicateLinks.sql`.
  - **Reel refund:** `sql/PP_RunItems_RefundDuplicateLinkCharges.sql` credits reels on runs with duplicates since 2026-09-29, counting only duplicates inside each reel's certain live window (later of `ScanDateTime` / first linked board → next reel's scan on that feeder), capped at `LoadedQty` — under-credits, never over-credits. `@Apply = 0` reports; backup `PP_RunItems_BalanceBackup_20261105`. Recomputing balance from linked boards does **not** work: many balances were hand-edited.
  - **Form:** `markTraceability` asks the DB (`getTraceIDForSlnb(traceNb, serial)`, one seek) right after the in-memory check and **before** the balance stop, so the catch-up station is never stopped by an empty reel for a board the conveyor already linked. A 2627/2601 on the header save (same-instant race) does `RejectChanges()` — otherwise the pending row is retried and fails on every later save on that PC.
- **Reduce reel balance (droppings).** Button "Reduce Reel Balance (droppings)" next to the reel list (added in code in `addReduceBalanceButton`, positioned relative to `Lblexceedqty`). Lists every live reel of the run (`GetLiveReelsForRun`); operator picks one, enters quantity lost + reason. **Reduce only** — there is no shop-floor way to increase a balance, because that would let boards link to a physically empty reel. Rules live in `eSig_ReducePpRunItemBalance` (qty > 0, reason, live reel, never below 0 — atomic single `UPDATE … WHERE BalanceQty >= @qty`, `OUTPUT … INTO` because the table has triggers) and every change is journalled in `PP_RunItemBalanceReduction` in the same transaction. No role gate (it can only make the line stop sooner); the journal is the control. Going below `QtyPerBoard` fires `trg_AfterUpdate_PP_RunItems`, so a verified Advance reel swaps in as on a normal drain. DDL: `sql/eSig_ReducePpRunItemBalance.sql` — **run before releasing the build**, or the button reports the missing proc.
- **`'*'` wildcard in the PCB-style gates:** `TryGetPcbGate` treats `SpecificValue = '*'` as "every product" and always ranks it last, so any prefix/full-code row (e.g. `R01`'s own `AoiTraceabilityGate` date) still overrides it. This is the only way to express plant-wide — a blank `SpecificValue` is ignored.

## FrmSerialNbFailureAnalysis.vb — Serial Number Failure Analysis

Read-only, code-only form, opened from two places with no role check: the main tree under **Operation** (node `NodeSerialNbFailureAnalysis`, modal) and the Reports page → Failure Analysis → **Serial Number** (non-modal). One input: the **Serial Number** box (Enter / Show). The header shows the serial's product, WO, WO date, project and current stage; the page below has two sections, each with its counts above its grid. There is no export (removed on request).

- **Section 1 — the scanned serial's own failures** (not its whole WO), on whichever WO the serial was booked. The stages come from the users' stage lists (Oct-2026, 43 names, all covered; verified on LocalDB with the shipped predicate, which also leaves out AXIAL INSERTION, PRE INSPECTION, SELECTIVE SOLDERING, KITTING and similar). Exact names: `AOI TOP` / `AOI BOTTOM` / `AOI BOT`, `AOI PTH-TOP` / `AOI PTH-BOTTOM`, `PRI TOP` / `PRI BOT` / `PRI BOTTOM`, `HAND LOADING 1`, `FINAL VISUAL INSPECTION` (exact, so FVI 1/2/3 are **not** included). Patterns, because the plant has variants: AXI (word), any X-RAY ignoring spaces and hyphens (`X- RAY INSPECTION PTH`), `%SOLDER PASTE INSPECTION%` / SPI, `%WAVE%INSPECTION%`, `%WAVE SOLDERING%`, `%SELECTIVE%INSPECTION%`, `%POST LOAD INSPECTION%` / PLI, RE INSPECTION / REINSPECTION (words), `%DOCK AUDIT%`, FPT / `%FLYING PROBE%`, ICT, `%FUNCTIONAL TEST%` / FCT, `%HIPOT%` / HI-POT / HI POT, `%ONLINE PROGRAM%` (covers both spellings), `%COLD TEST%`. Short codes and RE INSPECTION are whole-word matches via `StageHasWord`, so `SUPPLIER`, `STRICT`, `AXIAL` or `PRE INSPECTION` can't hit. The list is `FailureSection1Stages` (a `Shared ReadOnly`, built with `String.Join`). The form's tooltip text `SerialSectionStages` repeats it, so keep the two in step. Columns: Stage, Defect Code, Location, Fail Date, Debug Action, Debug Description, Repair Action, Rework Done By, Rework Done Date, Recorded In. **Two failure sources are read.** The first is normal stage-outs (`WorkOrderOpSerialNbs` + `WorkOrderOpSerialNbRejections`). The second is the **rejection flow** (`TblRejectionFlow` + `TblRejectionFlowRejections`), the re-inspection / debug / rework / retest steps a failed board goes through. A failure *during* the rejection flow is written only there, by `DoFailStageOutForRejectionFlow`, and never reaches `WorkOrderOpSerialNbRejections`. Before Oct-2026 the form missed it and showed zero failures for boards that only failed on retest. `TblRejectionFlow.Stage` carries the op-seq prefix (`300-ICT`, from `GetStageForRejectionFlow`). `RejectionFlowStageColumns` strips an all-digit prefix before the stage list is applied, so `AOI PTH-TOP` keeps its hyphen. `Recorded In` (the `Source` column) shows `Stage-out` or `Rejection flow`. Component part number, defect details and inspected-by were removed on request and are no longer queried. The query is a direct `WorkOrderOpSerialNbs.SerialNumber = @SerialNumber` seek. The counts line shows stage-outs at these stages and failures per stage. Verified (Oct-2026) by running the shipped predicate on LocalDB against the user's stage list, and the full method against a mock schema. No `SELECTIVE … INSPECTION` stage literal exists in code; it came from the user's list.
- **Section 2 — the product's 3 most recent *other* WOs** (by `WorkOrderDate`, current WO excluded), failures from FQA and Dock Audit. It shows **one row per defect code**, with no serial numbers. Columns: Locations (every location for that defect code, split if one cell holds several, de-duplicated, sorted `C2, C10, C18`), Work Orders (which of the 3 WOs the defect turned up in, newest first), Occurrences, Boards Affected, Found At (FQA / Dock Audit). The counts line names the 3 WOs with totals across them; per-WO counts are in its tooltip. The grouping is done in the form (`BuildDefectCodeSummary`); the query still returns detail rows. Each source records failures in **two independent places**, and both are read:
  - FQA stage-outs at `FINAL VISUAL INSPECTION*` (same definition as `FQAStagesForAProduct` in DataSetQa), plus FQA lots: `LotInspection` → `LotInspectionSerialNos` → `LotInspectionSerialNbDefects` (DefectCode, LocationReference; inspector/date only at lot level).
  - `DOCK AUDIT` stage-outs, plus Dock Audit lots: `DockAuditLot` → `DockAuditLotSerialNos` → `DockAuditLotSerialNosDefects` (DefectCode from the separate `DockAuditDefectsMaster`, DefectCategory; no location).
  - The lot tables have **no work-order column**. They are reached through each WO's serials (`WorkOrderSerialNos`). `FormFQACheckList` only ever books a Pass, so it has no failures to read.
- **`FrmFailureAnalysisBySerialNb.vb` — "Failure Analysis Based on Serial Number"** (Operation tree node `NodeFailureAnalysisBySerialNb`) is this form with **Section 1 only**. It *inherits* `FrmSerialNbFailureAnalysis` and only overrides `ShowPreviousWorkOrders` (False) and `Caption`. Layout and query are shared, so change them in the base form. Both overrides are read from the base constructor, so they must return constants. With Section 2 off, the data method gets `includePreviousWorkOrders = False`; `@PrevWos` stays empty and the lot tables are never queried.
  - **Validate button** (this form only, `ShowValidate` override), below the serial section. It saves the on-screen serial (as stored in `WorkOrderSerialNos`, not the raw text box), `currentUserName` as `EmployeeID`, and the server date to **`FailureAnalysisApproval`**. The INSERT writes `ValidatedDate = GETDATE()` itself rather than relying on the column default, because a table that already existed when the script ran has no default and the date stayed NULL. Each serial can be validated **once**: a second attempt shows "This serial number is already validated." with who and when, and saves nothing. The `UQ_FailureAnalysisApproval_SerialNumber` constraint is the real check (2627/2601 is caught), so two simultaneous clicks can't both save. The status is shown as soon as a serial is looked up, and the button is disabled once validated. There is no role check. DDL: `SigmaEms/sql/FailureAnalysisApproval.sql`, which must be run once on CTMDB before the button works. Until then the status line shows the SQL error and clicking reports it.
- **Stage-out gate (Lam Research, FINAL VISUAL INSPECTION).** `FrmStageOut.IsBlockedByFailureAnalysisValidation` runs when `bookingStage` contains `FINAL VISUAL INSPECTION` and the serial's project (`SNbdata(5)`) contains `LAM`. On every scan (`txtSerialNb_KeyDown`, `showAlways = True`) it opens the failure analysis window, even for a serial that is already validated. Stage-out continues only if a `FailureAnalysisApproval` row exists when the window closes. `markStageOut` re-checks with `showAlways = False`, so the Save-button and panel/box-ID paths open the window only for an unvalidated serial, and a normal scan doesn't open it twice. If the check throws (e.g. the DDL hasn't been run), it **blocks**. The window is `FrmStageOut.FailureAnalysisGateWindow`, a nested class that **inherits** `FrmFailureAnalysisBySerialNb` (Section 1 + Validate) **without changing it** or its base. On `Shown` it finds the form's private serial box and `Show`/`Validate` buttons by type and text. It loads and locks the serial and closes itself once the serial is validated. Renaming those button captions in the base form breaks only the preload/auto-close, not the gate. Not gated: `FormStageOutBulk` (Excel bulk stage-out) and `FormFQACheckList`.- **What counts as a failure.** A re-test after rework flips the **same** booking back to `'P'`, so a failure is `RejectCount > 0`, `PassFail = 'F'`, or a rejection row. A failed booking with no defect logged shows as `(not recorded)`. Unlinked `(ULK)` bookings are excluded.
- **Data:** `SigmaDataHandler.GetWoFailureAnalysisForSerial`, one round trip returning four result sets (Context / PreviousWorkOrders / Inspected / Failures). The stage lists are the constants `FailureSection1Stages` / `FailureSection2Stages` beside it, so a renamed stage is a one-line change. `WorkOrderOpSerialNbs` is indexed only by `SerialNumber`, so the query goes WO → its serials (a `VARCHAR` table variable, to keep the seek) → bookings. It never goes from `WorkOrderOperationID` to bookings, which would scan the 80M-row table.

## Key Conventions

- **String concatenation:** Use `&` operator, not `$""` interpolation.
- **`WithEvents`:** Any control referenced in a `Handles` clause must be declared `Private WithEvents`.
- **Avoid** `Imports DocumentFormat.OpenXml.Presentation` — it shadows `System.Drawing.Font` and causes cascading build errors across all forms in the file.
- **Never call `Val(x)` inside `FrmStageOut`.** The form declares its own `Protected Function Val()`
  (`FrmStageOut.vb:3019`) — parameterless, no return type, and per its standing `BC42105` warning it
  returns `Nothing` on some paths. It **shadows** `Microsoft.VisualBasic.Conversion.Val`, so
  `Val(dm(6))` does not convert anything: it calls the form's `Val()`, then late-index-gets the
  `Nothing` it returned → `NullReferenceException` at runtime, with **no compile error** under
  `Option Strict Off`. Parse explicitly (`Double.TryParse` with `InvariantCulture` — which is right
  anyway, since `Val` mis-reads decimals under a comma-decimal locale).
- **Namespace collision:** any file with `Imports System.Windows.Controls` (WPF) makes `Button`
  ambiguous with `System.Windows.Forms.Button` — declare `As New System.Windows.Forms.Button`
  explicitly rather than a bare `As New Button` (seen in `FrmPpRunVal.vb`).
- **Global state:** `currentUserName`, `currentUserDbRoles` are module-level globals used for role checks throughout.
- **Roles:** Role-based access is checked against the `Login` / `AccessibleRoles` tables. Inito-specific roles: `Sig_BlockSns`, `Sig_ReworkQualityApprover`, `Sig_Admin`. SMT-specific roles: `Sig_StencilEngineer` (manual stencil/squeegee entry + save/update stencil master), `Sig_DeleteStencil` (delete from stencil master), `Sig_TraceabilityMover`, `Sig_ApproveTraceability`. Despatch roles: `Sig_Despatch_Reviewer`, `Sig_Despatch_Approver`, `Sig_Despatch_Edit` (allows editing PO/Qty/Invoice fields). Credit Plan role: `Sig_CreditPlanUpload`. **Any new role must also get a row in `LoginRolesMasterList` (RoleName, RoleDescription, RoleRemarks)** — that table is what populates the checklist grid in `FrmUserPermissions`; a role that only exists in code has no way to be granted through that admin UI.
- **`OptionStrict`** is Off — implicit type conversions are allowed but should be avoided in new code.

## Key NuGet Packages

EPPlus 4.1.0, ClosedXML 0.92.1, ExcelDataReader 3.6.0 (Excel); iTextSharp 5.5.13 / PdfiumViewer 2.13.0.0 (PDF); QRCoder 1.6.0 (QR); LiveCharts 0.9.7 (charts); Microsoft.ReportViewer v10 & v15 (SSRS reports); DG.AdvancedDataGridView 1.2; FastMember.Signed 1.3.0.
