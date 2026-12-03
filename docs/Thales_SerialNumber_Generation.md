# Thales Serial Number Generation — Technical Documentation

**System:** SigmaEms v7.2.0.x  
**Last updated:** 2026-06-10  
**Module:** `FormThalesSerialNumbers.vb`  
**Database:** `SigmaEms` (CTMDB)

---

## 1. Overview

Thales serial numbers are generated **before manufacturing begins** — they are not produced on the shopfloor scanner. A work order queue entry is created first, then an authorised label-print operator generates a batch of formatted serial numbers that are later printed as barcode labels and physically attached to boards.

The system has generated **18,877 serial numbers** across **1,024 work orders** since inception (as of 2026-06-10).

---

## 2. Roles and Access

| Role | Permission |
|---|---|
| `Sig_WorkOrder` | Add a work order entry to the generation queue |
| `Sig_LabelPrint` | Trigger serial number generation for a queued entry |
| Users E11995, E8438, E11996 | Access the **Serial Number Master** admin tab (via `Tbl_ProgramSpecifics`) |

---

## 3. Database Tables

### 3.1 `ThalesSerialNumberMaster` — Product Configuration

Defines the serial number format and range for each Thales part number.

| Column | Type | Purpose |
|---|---|---|
| `ID` | INT (PK) | Auto-identity |
| `PartNumber` | NVARCHAR | Thales part number (e.g. `T06E30770DA01`) |
| `Description` | NVARCHAR | Human-readable board name |
| `FG` | NVARCHAR | Finished-goods variant (NULL for most parts; used as a secondary key when multiple FG variants share the same part number) |
| `SlNbPattern` | NVARCHAR | Format template — see §5 |
| `LastUsedSlNb` | INT | Last raw numeric value issued |
| `LastFormattedSlNb` | NVARCHAR | Last complete formatted serial (with delimiters) |
| `Category` | VARCHAR | `Internal` = auto-increment; `External` = fixed customer-assigned range |
| `Range` | NVARCHAR | For External products: `"start-end"` numeric range |

**Live totals (2026-06-10):** 123 configured products — 62 External, 60 Internal, 1 NULL.

### 3.2 `ThalesSerialNumbersMain` — Work Order Queue

Each row is a generation request tied to a work order.

| Column | Type | Purpose |
|---|---|---|
| `TOrderID` | INT (PK, Identity) | Queue entry ID |
| `WorkOrderNumber` | NVARCHAR | LN work order (must not contain "-") |
| `ProductCode` | NVARCHAR | Matches `PartNumber` in master |
| `Quantity` | INT | Number of serials to generate |
| `OrderBy` | NVARCHAR | `"<LoginName>(<timestamp>)"` — who queued it |
| `ParentWorkOrderNumber` | NVARCHAR | Parent WO for sub-assemblies (optional) |
| `IsGenerated` | BIT | `0` = pending, `1` = generated |

**Live totals (2026-06-10):** 1,024 orders total — 1,023 generated, 1 pending.

### 3.3 `ThalesSerialNumbers` — Generated Serial Numbers

| Column | Type | Purpose |
|---|---|---|
| `TslnbID` | INT (PK, Identity) | Unique serial ID |
| `TOrderID` | INT (FK) | Links to `ThalesSerialNumbersMain` |
| `SerialNumber` | NVARCHAR | **Printable serial** — raw value stripped of all delimiters (e.g. `E30770010935`) |
| `FormatedSerialNumber` | NVARCHAR | Internal pattern string with delimiters intact (e.g. `%E307700%!10935!`) |
| `GeneratedBy` | NVARCHAR | `"<LoginName>(<timestamp>)"` |

> The `SerialNumber` column (stripped form) is what gets printed on labels and scanned on the shopfloor. The `FormatedSerialNumber` is the internal representation used to reconstruct the last-used counter.

---

## 4. User Workflow

```
1. Operator enters Work Order Number → press Enter
         ↓ (fetches ProductCode + Qty from LN ERP via baanLiveDbHandler)
2. Operator verifies ProductCode and adjusts Quantity if split across batches
3. Operator clicks "Add to Queue"  (requires Sig_WorkOrder role)
         ↓ Validates: qty must not exceed WO remainder; no existing pending entry for same WO
         ↓ Inserts into ThalesSerialNumbersMain (IsGenerated = 0)
4. Label-print operator selects the queue row
5. Operator clicks "Generate Serial Numbers for <WO>"  (requires Sig_LabelPrint role)
         ↓ AppendSerialNumbers() runs (§6)
         ↓ Inserts rows into ThalesSerialNumbers
         ↓ Sets IsGenerated = 1 on the queue entry
         ↓ Row turns green in the grid
```

**Work order number constraint:** The WO number must never contain a hyphen (`-`). LN WO numbers for Thales follow formats like `E26001696` or `ENB260098`.

---

## 5. Serial Number Pattern Format

Patterns are stored in `ThalesSerialNumberMaster.SlNbPattern`. Three delimiter types mark sections:

| Delimiter pair | Meaning | Example |
|---|---|---|
| `%...%` | Fixed text prefix/suffix | `%E307700%` → rendered as `E307700` |
| `$...$` | Date code — replaced at generation time | `$YYWW$` → `2630` (year 26, week 30) |
| `!...!` | Sequential counter — `N` chars each is a zero-padded digit | `!NNNN!` → `0042` |

### Date code tokens (inside `$...$`)

| Token | Output | Example (2026-W23) |
|---|---|---|
| `YYYY` | 4-digit year | `2026` |
| `YY` | 2-digit year | `26` |
| `Y` | 1-digit year (last digit) | `6` |
| `MM` | 2-digit month (zero-padded) | `06` |
| `DD` | 2-digit day (zero-padded) | `10` |
| `WW` | 2-digit ISO week number (zero-padded, Monday start) | `23` |
| `JD` | 3-digit Julian date / day-of-year (zero-padded) | `161` |

### Pattern examples from live data

| Part Number | Description | Pattern | Example Output |
|---|---|---|---|
| `T06E30770DA01` | PCB.VGM | `%E307700%!NNNNN!` | `E3077001093​5` |
| `T06E16921AA` | PCB.DBC-L | `%E169210%!NNNNN!` | `E16921030461` |
| `T0563450604BE` | ZOOM Equipped Board | `!NNNNNN!` | `000055` |
| `T1963763920` | EMA - Extender for CSB | `%H%$YYWW$!NNNN!` | `H2623​0001` |
| `T09LDUK10087515_03` | Power Conditioning Mech. | `$YY$%0312Y%!NNNNN!` | `250312Y01110` |
| `T0556939061AC` | Carte CBC Bi-Boitier | `%MFR F6170/SER 56939061-%!NNNNN!` | `MFR F6170/SER 56939061-01001` |
| `T0263657378AB` | Converter 5G | `%ABEC109309000;B03;%$YYWW$%;%!NNNNNN!%;IN%` | `ABEC109309000;B03;2623;000570;IN` |

---

## 6. Generation Algorithm (`AppendSerialNumbers`)

**Source:** `FormThalesSerialNumbers.vb:79–292`

```
1. Determine pattern source
   ├── Product starts with "T19" or "T11" → hardcoded pattern "%H%$YYWW$!NNNN!", limit = 125
   └── All other Thales → query ThalesSerialNumberMaster by (PartNumber, FG)

2. Parse pattern into a list of segments via getStrGroups()
   Example: "%E307700%!NNNNN!" → ["%E307700%", "!NNNNN!"]

3. Resolve date codes
   Replace all $ tokens with actual date values from Now()

4. Determine slNbStrLength
   Count 'N' chars inside !...! to know zero-padding width

5. Find last used serial number (lastSlNb)
   Priority order:
   a. If T19/T11: query ThalesSerialNumbers for max TslnbID matching ProductCode
   b. If "Common Format" product (Tbl_ProgramSpecifics flag):
      query max TslnbID across ALL products sharing the same SlNbPattern
   c. Else: query ThalesSerialNumbers for max TslnbID matching this ProductCode
   d. If still empty: use LastFormattedSlNb from master table
   e. If External category AND (no prior serials OR "Force Range" checkbox checked):
      start = Range_start − 1
   f. If Internal category AND no prior serials: start = 0

6. Date-code reset check
   If lastFormattedSlNb date-code segment ≠ current date-code:
   → reset lastSlNb = 0  (new date period, restart counter)
   If identical: continue from last used

7. Enforce range limit (slnblimit)
   ├── External: slnblimit = Range_end
   ├── Internal: slnblimit = lastSlNb + woQty  (no hard ceiling)
   └── T19/T11: slnblimit = 125

8. Validate: lastSlNb + woQty must not exceed slnblimit

9. Generate loop (currentSerialNb = lastSlNb + 1)
   While generatedCount < woQty:
     a. Check skip list: getProgramSpecificsExactValue(
            "FormThalesSerialNumbers", "AppendSerialNumbersSkipSlNb",
            currentSerialNb, product-prefix-3-chars)
        → if True, skip this number (increment currentSerialNb, do not count)
     b. Format: for each segment —
          !...! → zero-pad currentSerialNb to N digits, wrap with "!"
          others → append as-is
     c. Strip all "%", "$", "!" to produce the printable SerialNumber
     d. Store both raw and formatted in slNbsDic

10. Bulk-insert into ThalesSerialNumbers; mark IsGenerated = 1
```

### `getStrGroups()` — Pattern Parser

**Source:** `FrmWorkOrder.vb:800–821`

Walks the pattern character-by-character. Whenever it sees `%`, `$`, or `!`:
- First occurrence → opens a new group (tagged with that delimiter)
- Matching second occurrence → closes and appends the group

Any characters between two different delimiters are also captured as standalone groups (fixed text not wrapped in delimiters).

---

## 7. Category Behaviour — Internal vs. External

### Internal (auto-increment)

The counter keeps growing each batch. No fixed end boundary per se — the limit for a given generation run is `lastSlNb + woQty`.

**Example — `T06E30770DA01` (PCB.VGM):**
- Pattern: `%E307700%!NNNNN!`
- `LastUsedSlNb`: 10935 (live)
- Next batch of 5 → serials 10936–10940 → printed as `E30770010936` … `E30770010940`

### External (customer-assigned range)

The range is pre-agreed with Thales. The system enforces that generated serials do not exceed `Range_end`. The operator can use the **"Force Range"** checkbox on the form to restart from `Range_start` regardless of prior generation history.

**Example — `T1461034803AC00_W4` (Carte Coupleur NG):**
- Pattern: `!NNNNN!`
- Range: `20230-20284`
- Generation always stays within 20230–20284

**Complex range example — `T0566066154AC`:**
- Range: `MFR F6170/SER 0026-003891-MFR F6170/SER 0026-004426`
- Multi-hyphen range: when the `Range` field has more than one `-`, the system takes `Split("-")(1)` as the start and `splits.Last` as the end

---

## 8. Common-Format Products

Six products share the **same serial counter** because they are board variants with an identical numbering scheme. Configured in `Tbl_ProgramSpecifics` (`MethodName = "AppendSerialNumbers"`, `SpecificConditions = "Common Format"`):

| PartNumber | Description |
|---|---|
| `T06E16935AA` | Carte MBC-L |
| `T06E16935BA` | Carte-MBC-R |
| `T06E16935CA` | Carte CBC-L |
| `T06E16935DA` | Carte-CBC-R |
| `T06E30770CB03` | PCBA.VGM2 |
| `T06E30770DA01` | PCB.VGM |

For these, the "last used" serial is determined by scanning the maximum `TslnbID` across **all** queue entries for any product sharing the same `SlNbPattern`, ensuring global uniqueness within the family.

---

## 9. Special Cases

### T19 / T11 Products

- Pattern is hardcoded: `%H%$YYWW$!NNNN!`
- Maximum 125 serials per batch
- Date code `YYWW` resets the counter when week changes
- Example output: `H2623​0001` (year 26, week 23, serial 0001)
- Products in master using this pattern: `T1963763920` (EMA - Extender for CSB), `T1963763919` (PBA - Extender for CSB)

### T09 Products (Mechanical Assemblies)

- Pattern: `$YY$%0312Y%!NNNNN!` — the date code appears at the **start**, followed by a fixed suffix including a year digit
- Example: `T09LDUK10087515_03` — live last value `250312Y01109` → next `250312Y01110`

### T06 Products with Fixed Prefix (HUDC series)

- Pattern: `%E292500%!NNNNN!` (and similar for each board)
- The 7-char prefix encodes the Thales drawing number directly
- Example: `T06E29250BA` (Rear Module HUDC) → prefix `E292500`, counter 5 digits

---

## 10. Skip List

The function `getProgramSpecificsExactValue("FormThalesSerialNumbers", "AppendSerialNumbersSkipSlNb", <number>, <3-char-prefix>)` checks whether a specific serial number value should be skipped during generation (e.g. customer blacklisted numbers, reserved ranges).

As of 2026-06-10, **no skip entries** are currently active in `Tbl_ProgramSpecifics` for this method name.

---

## 11. JTAG Auto Stage-Out (`FrmAutoStageOutThalesJTAG.vb`)

A companion form that automatically advances Thales boards through the **JTAG** production stage based on `.pvt` test result files.

**How it works:**
1. A `Timer1` fires every **10 seconds**, scanning a configurable folder for `*.pvt` files
2. Only files modified **within the last 24 hours** are processed
3. Serial number extracted from filename: `split("_")(3)` — i.e. position 4 in the underscore-delimited filename
4. WIP stage is checked: only processes boards currently in `"JTAG"` stage
5. File content is read line-by-line:
   - Line containing `"Test result"` + `"PASS"` → result = PASSED
   - Line containing `"Test result"` + `"*****FAIL*****"` → result = FAILED
   - Lines containing `"[ *****FAIL***** ]"` → individual failed test names appended to failure text
6. Stage-out action:
   - PASSED → `updatePassFail(serialNb, "P")`
   - FAILED → `updatePassFail(serialNb, "F", "THALES JTAG TEST FAILURE", "", <failed-test-names>)`
   - ABORTED → logged only, no stage-out
7. Each filename is tracked in `processedFilesDic` to prevent double-processing within a session

---

## 12. Key Data Handler Methods

**Source:** `SigmaDataHandler.vb`

| Method | SQL Operation | Purpose |
|---|---|---|
| `AppendThalesSerialNumberMain(wo, product, qty, orderBy, parentWo)` | INSERT → `ThalesSerialNumbersMain` | Add entry to generation queue |
| `MarkThalesSerialNumberGeneration(tOrderID)` | UPDATE `IsGenerated = 1` | Mark batch as generated |
| `InsertThalesSerialNumber(tOrderID, serialNb, formattedSlNb)` | INSERT → `ThalesSerialNumbers` | Persist one generated serial |
| `getLastFormattedSerialNbForThalesProducts(productCode)` | SELECT max `TslnbID` by product | Continuity lookup for Internal products |
| `getLastFormattedSerialNbForThalesProductsWithCommonFormat(pattern)` | SELECT max `TslnbID` by pattern | Continuity for Common-Format families |
| `IsThalesSerialNumberPendingforGeneration(wo)` | COUNT where `IsGenerated=0` | Prevents duplicate queue entries per WO |
| `ThalesWorkOrderPartsSum(wo)` | SUM `Quantity` for a WO | Guards against over-allocation |
| `GetThalesSerialNumberData(partNumber, fg)` | SELECT * from master | Loads pattern + category + range |
| `updateLastGeneratedSlNbInThalesMaster(partNumber, fg, lastUsed, lastFormatted)` | UPDATE master | Refreshes high-water mark (note: called in `FrmWorkOrder` WO serial generation, **not** called in `FormThalesSerialNumbers` — the master is read-only during Thales SN generation; continuity is derived from `ThalesSerialNumbers` table directly) |

---

## 13. Known Quirks and Constraints

1. **`updateLastGeneratedSlNbInThalesMaster` is not called** during Thales serial number generation from `FormThalesSerialNumbers`. The `LastUsedSlNb` / `LastFormattedSlNb` master columns may appear stale — the true last-used value is always derived from the `ThalesSerialNumbers` table (max `TslnbID`). The master columns serve as a fallback when no records exist yet in `ThalesSerialNumbers`.

2. **Null rows in master:** `ThalesSerialNumberMaster` contains 22 rows where `PartNumber IS NULL` (IDs 9, 10, 35, 85, 91–102, etc.). These appear to be deleted/abandoned configurations and should be ignored.

3. **Range field for complex products:** Rows like `T0566066154AC` embed the full Thales MFR string inside the Range field. The split logic counts hyphens to determine start/end indices — any change to the MFR string format would break this parsing.

4. **"Force Range" checkbox:** Allows operators to restart generation from `Range_start` even if prior serials exist. This is intentional for re-work batches where the original range is being re-issued, but it can produce **duplicate serial numbers** if the original batch was not fully scrapped.

5. **FG (Finished Goods) parameter:** `GetThalesSerialNumberData` queries `WHERE PartNumber = @partNumber AND FG = @fg` only when `cmbFG.Text` is non-empty. If the combo box is blank, the FG filter is omitted, which may return multiple rows for parts with multiple FG variants.

6. **No undo / rollback:** Once serials are generated and `IsGenerated = 1` is set, there is no built-in mechanism to delete or regenerate. Corrections require direct DB intervention.

---

## 14. File Reference

| File | Purpose |
|---|---|
| `SigmaEms/FormThalesSerialNumbers.vb` | Main form — queue management and generation logic |
| `SigmaEms/FormThalesSerialNumbers.designer.vb` | Auto-generated UI layout |
| `SigmaEms/SigmaDataHandler.vb` (lines 6907–6986, 7265–7297) | All DB methods for Thales serial numbers |
| `SigmaEms/FrmWorkOrder.vb` (lines 800–821) | `getStrGroups()` — pattern parser shared with WO serial generation |
| `SigmaEms/FrmAutoStageOutThalesJTAG.vb` | JTAG test result auto stage-out |
| `SigmaEms/DataSetPlanning.xsd` | Typed dataset schema for all three Thales tables |
