/*
    Adds the supplier NAME to the PCB batch record.

    The real Centum PCB label is the ELEVEN-field variant of the data matrix, not the seven-field
    one:

        0  PartNumber            R01FTNM30221B_B
        1  SupplierLotNumber     (often empty on PCB labels)
        2  BaanLotNumber         R2500685400000204793
        3  GrnNumber             R25006854
        4  ManufacturerDateCode  142025
        5  ManufacturerPartNb    FTNM30221B_B
        6  Qty                   6.00000000
        7  SupplierName          Hi-Q Electronics Private Limited   <-- this column
        8  Description           ETH SWITCH MODULE PCB
        9  Location              UNKNOWN
        10 ExpiryDate            29\03\2026

    Fields 0-6 are identical to the seven-field form, so both parse with the same code - the
    existing consumable scan path already recognises both (FrmStageOut.vb, UBound = 6 Or 10).

    'PCB Supplier' was the last field at PCB BAKING IN still being typed by hand, and it is the
    worst one to type - a full company name, on every batch. It is in the scan, so it is now
    filled from it and the cell is locked like the others.

    Run ONCE. Safe to run after Tbl_PcbBakingBatch.sql has already been applied.
*/

IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.Tbl_PcbBakingBatch') AND name = 'SupplierName')
BEGIN
    ALTER TABLE dbo.Tbl_PcbBakingBatch ADD SupplierName VARCHAR(200) NULL;
END
GO
