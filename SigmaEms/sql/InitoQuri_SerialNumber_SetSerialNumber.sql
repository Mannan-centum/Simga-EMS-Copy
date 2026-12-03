/*
    InitoQuri_SerialNumber.SetSerialNumber
    --------------------------------------
    Run ONCE, out of band, against CTMDB / SigmaEms. Nothing in SigmaEms applies this from code.

    MUST BE RUN BEFORE the build that contains the assembly serial-set feature is deployed.
    InitoTestLogCapture writes this column on every save, so without it the Save button fails with
    "Invalid column name 'SetSerialNumber'" at every station - not just at assembly.

    Why the column exists
    ---------------------
    At the assembly station one unit is five serials: the MB (main board) plus its four married
    sub-assemblies (power board, strip illumination board, strip side board, QC camera). They are
    saved as five rows sharing one set number, and the set number IS the MB serial - so the whole
    unit can be recovered from the board that identifies it, and re-scanning that MB lists the set.

    Rows written from the other stations (preeol / eol / packaging) are lone serials with no set, so
    they keep SetSerialNumber NULL. The two preeol rows already in the table stay NULL, which is
    correct - they were never part of a set.
*/

IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.InitoQuri_SerialNumber')
                 AND name = 'SetSerialNumber')
BEGIN
    ALTER TABLE dbo.InitoQuri_SerialNumber
        ADD SetSerialNumber NVARCHAR(200) NULL;

    PRINT 'Added InitoQuri_SerialNumber.SetSerialNumber';
END
ELSE
BEGIN
    PRINT 'InitoQuri_SerialNumber.SetSerialNumber already exists - nothing to do';
END
GO

/*
    UpdatedDate - when Save was clicked.

    NULLable, and deliberately NOT backfilled. The rows already in the table were saved before this
    column existed; stamping them with the time the ALTER ran would record a time they were provably
    not saved at, which is worse than an honest NULL.

    The DEFAULT is a safety net only - InitoTestLogCapture always passes the value explicitly, read
    from the SERVER inside the save transaction. Server time is the point: shop-floor PC clocks
    drift, and a station whose clock is a day out would otherwise file rows under the wrong date
    with nothing to reveal it.
*/
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.InitoQuri_SerialNumber')
                 AND name = 'UpdatedDate')
BEGIN
    ALTER TABLE dbo.InitoQuri_SerialNumber ADD UpdatedDate DATETIME NULL;
    PRINT 'Added InitoQuri_SerialNumber.UpdatedDate';
END
ELSE
BEGIN
    PRINT 'InitoQuri_SerialNumber.UpdatedDate already exists - nothing to do';
END
GO

-- Keyed on the CONSTRAINT, not the column, so the default is still created when the column was
-- added by hand beforehand (which is how it got there on CTMDB).
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints
               WHERE parent_object_id = OBJECT_ID('dbo.InitoQuri_SerialNumber')
                 AND name = 'DF_InitoQuri_SerialNumber_UpdatedDate')
BEGIN
    ALTER TABLE dbo.InitoQuri_SerialNumber
        ADD CONSTRAINT DF_InitoQuri_SerialNumber_UpdatedDate
            DEFAULT (GETDATE()) FOR UpdatedDate;

    PRINT 'Added DF_InitoQuri_SerialNumber_UpdatedDate';
END
ELSE
BEGIN
    PRINT 'DF_InitoQuri_SerialNumber_UpdatedDate already exists - nothing to do';
END
GO

/*
    The set lookup (GetInitoQuriSetSerials) and the set-wide result UPDATE both filter on
    SetSerialNumber alone, and both run interactively while an operator waits at the scanner.
    The table's only index is the clustered PK on ID, so without this they scan.
*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.InitoQuri_SerialNumber')
                 AND name = 'IX_InitoQuri_SerialNumber_SetSerialNumber')
BEGIN
    CREATE NONCLUSTERED INDEX IX_InitoQuri_SerialNumber_SetSerialNumber
        ON dbo.InitoQuri_SerialNumber (SetSerialNumber)
        INCLUDE (SerialNumber, Results);

    PRINT 'Created IX_InitoQuri_SerialNumber_SetSerialNumber';
END
ELSE
BEGIN
    PRINT 'IX_InitoQuri_SerialNumber_SetSerialNumber already exists - nothing to do';
END
GO

/*
    Duplicate-scan check. InitoQuriSerialExists() does an EXISTS on SerialNumber for every scan, so
    it needs its own index - SetSerialNumber above does not help it, and the clustered PK on ID
    means it would otherwise scan the whole table on each scan while the operator waits.
*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.InitoQuri_SerialNumber')
                 AND name = 'IX_InitoQuri_SerialNumber_SerialNumber')
BEGIN
    CREATE NONCLUSTERED INDEX IX_InitoQuri_SerialNumber_SerialNumber
        ON dbo.InitoQuri_SerialNumber (SerialNumber)
        INCLUDE (SetSerialNumber, Stages);

    PRINT 'Created IX_InitoQuri_SerialNumber_SerialNumber';
END
ELSE
BEGIN
    PRINT 'IX_InitoQuri_SerialNumber_SerialNumber already exists - nothing to do';
END
GO

/*
    DO NOT RESEED THE IDENTITY ON THIS TABLE.

    The ID column jumps in steps of ~1000 (e.g. 3 -> 1004). That is normal: SQL Server 2012+
    pre-allocates identity values for an INT in blocks of 1000, and a service restart discards the
    unused remainder of the current block, so numbering resumes at the next boundary. Rolled-back
    transactions consume values too - identity is deliberately not transactional. IDENTITY promises
    uniqueness, never contiguity, and this instance has IDENTITY_CACHE = ON (the default).

    It is tempting to tidy the gaps with DBCC CHECKIDENT (..., RESEED, n). Don't:
      * GetInitoQuriSetSerials orders a set's members with ORDER BY ID to list them in scan order.
        That is only correct because identity moves forward. Reseeding DOWNWARD makes a later row
        take a lower ID than an earlier one, so a resumed set lists its serials out of order.
      * Reseeding below the current maximum eventually re-issues an existing value and the insert
        fails on the primary key.
    Turning IDENTITY_CACHE OFF would stop the jumps, but the setting is DATABASE-scoped: it would
    apply to all of SigmaEms - including WorkOrderOpSerialNbs (80M+ rows) and WorkOrderSerialNos -
    and costs a log write per identity allocation. Not a trade worth making for cosmetics on this
    table. Leave the gaps alone; nothing reads ID as a quantity.
*/

/*
    NOTE - deliberately an index, NOT a unique constraint.
    A UNIQUE index would enforce no-duplicates at the database, which sounds stronger, but it would
    make the insert throw instead of the scan being refused: the operator would get a raw SQL error
    at Save time with four other serials already typed in, and any legitimate future need to record
    a serial twice (a second visit with a different result, say) would require a schema change.
    The check lives in the form, where it can name the serial and refuse the scan on the spot.

    Verify:

        SELECT ID, SerialNumber, Stages, Results, SetSerialNumber
        FROM dbo.InitoQuri_SerialNumber
        ORDER BY SetSerialNumber, ID;

    One assembly unit should read as five rows with the same SetSerialNumber and the same Results,
    one of which has SerialNumber = SetSerialNumber (the MB).
*/
