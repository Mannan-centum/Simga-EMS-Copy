/* ---------------------------------------------------------------------------------------------
   Serial number suffix by MPN - config rows (run once on CTMDB / SigmaEms).

   For a listed product, the serial numbers of a work order get a letter that says which
   manufacturer's part was fitted. Backend Traceability puts it into
   WorkOrderSerialNos.SerialNumber once every reel row of the listed CPN on that work order has
   Receipt, Lot, MPN, Date Code and Loaded Qty. Stage Out refuses a serial without the letter at
   the first routing stage. FormattedSerialNumber is never changed, so the running number of the
   next release is not affected.

   Row layout (Tbl_ProgramSpecifics):
     ProgramName         'FrmBackEndTrace'
     MethodName          'SerialSuffixByMpn'
     SpecificValue       product code, exact match ("_RW" / " Validation" variants are not caught)
     SpecificConditions  'CPN|MPN'                   CPN as stored in ProductBom (no project prefix)
     SpecificReturnValue 'Letter|yyyy-MM-dd|After'   work orders dated before the date are left alone.
                                                     After = text the letter goes behind:
                                                     '4089-' turns ...4089-2644-01618 into ...4089-Y-2644-01618.
                                                     Left out ('Y|2026-11-10') the letter goes at the end: ...-01618-Y.

   One CPN per product. Only the listed MPNs can be scanned for that CPN, and one work order can
   hold only one of them. Use the same After text on every row of a product.

   DN11202-036: sensor 516-027 - YAGEO 32208499_VAL -> 1202-036 REVH 4089-Y-2644-01618,
                                 TE NB-PTCO-101     -> 1202-036 REVH 4089-T-2644-01618.
   Effective 2026-11-10: E26007366-01 (27-Oct-2026) and older work orders are not touched.

   Safe to re-run: inserts a missing row, and sets SpecificReturnValue on an existing one.
   Rollback: delete the rows. Serials already changed stay as they are.
   --------------------------------------------------------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM Tbl_ProgramSpecifics
               WHERE ProgramName = 'FrmBackEndTrace' AND MethodName = 'SerialSuffixByMpn'
                 AND SpecificValue = 'DN11202-036' AND SpecificConditions = '516-027|32208499_VAL')
    INSERT INTO Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificConditions, SpecificValue, SpecificReturnValue, Description)
    VALUES ('FrmBackEndTrace', 'SerialSuffixByMpn', '516-027|32208499_VAL', 'DN11202-036', 'Y|2026-11-10|4089-',
            'Serial letter Y after 4089- when sensor 516-027 is YAGEO');

IF NOT EXISTS (SELECT 1 FROM Tbl_ProgramSpecifics
               WHERE ProgramName = 'FrmBackEndTrace' AND MethodName = 'SerialSuffixByMpn'
                 AND SpecificValue = 'DN11202-036' AND SpecificConditions = '516-027|NB-PTCO-101')
    INSERT INTO Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificConditions, SpecificValue, SpecificReturnValue, Description)
    VALUES ('FrmBackEndTrace', 'SerialSuffixByMpn', '516-027|NB-PTCO-101', 'DN11202-036', 'T|2026-11-10|4089-',
            'Serial letter T after 4089- when sensor 516-027 is TE Connectivity');

-- Rows inserted by the first version of this script carried no After text (letter at the end).
UPDATE Tbl_ProgramSpecifics SET SpecificReturnValue = 'Y|2026-11-10|4089-'
WHERE ProgramName = 'FrmBackEndTrace' AND MethodName = 'SerialSuffixByMpn'
  AND SpecificValue = 'DN11202-036' AND SpecificConditions = '516-027|32208499_VAL' AND SpecificReturnValue = 'Y|2026-11-10';

UPDATE Tbl_ProgramSpecifics SET SpecificReturnValue = 'T|2026-11-10|4089-'
WHERE ProgramName = 'FrmBackEndTrace' AND MethodName = 'SerialSuffixByMpn'
  AND SpecificValue = 'DN11202-036' AND SpecificConditions = '516-027|NB-PTCO-101' AND SpecificReturnValue = 'T|2026-11-10';

SELECT ProgramName, MethodName, SpecificValue, SpecificConditions, SpecificReturnValue
FROM Tbl_ProgramSpecifics
WHERE ProgramName = 'FrmBackEndTrace' AND MethodName = 'SerialSuffixByMpn';
