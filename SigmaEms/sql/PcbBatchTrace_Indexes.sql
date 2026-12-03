/*
    Every index for the PCB batch traceability work, collected here so the DBA runs them at a
    time of their choosing. NOTHING ELSE in this feature creates an index.

    Ordered by urgency.

    ---------------------------------------------------------------------------------------
    1. IX_PP_TLNSN_PcbaSerialNumber   -- REQUIRED before the AOI gate is switched on
    ---------------------------------------------------------------------------------------
    dbo.PP_TraceabilityLinkNewSerialNbs is ~5.67M rows and its only non-clustered index,
    PcbaSerialNumber_With_IncludedColumns, is - despite the name - keyed
    (TraceabilityNumber, LinkedDate, PcbaSerialNumber). PcbaSerialNumber is the THIRD key
    column, so it is not seekable alone and eSig_CheckSerialTraceability's HasSmtLink lookup
    SCANS the whole table.

    This is the one index the feature genuinely depends on. Create it BEFORE inserting any
    'AoiTraceabilityGate' rows. The table is effectively insert-only and the key is narrow,
    so the write cost is small.

    Creating it takes a schema lock on a 5.67M-row table - run it in a quiet window, or
    uncomment the ONLINE option if the edition supports it.
*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.PP_TraceabilityLinkNewSerialNbs')
                 AND name = 'IX_PP_TLNSN_PcbaSerialNumber')
BEGIN
    CREATE NONCLUSTERED INDEX IX_PP_TLNSN_PcbaSerialNumber
        ON dbo.PP_TraceabilityLinkNewSerialNbs (PcbaSerialNumber)
        INCLUDE (TraceabilityNumber);
        -- WITH (ONLINE = ON);
END
GO

/*
    ---------------------------------------------------------------------------------------
    2. IX_PP_RunItems_PcbBatch   -- supports the get-or-create at PP linking
    ---------------------------------------------------------------------------------------
    eSig_GetOrCreatePcbRunItemForBatch probes PP_RunItems by (RunID, PcbBatchID) under
    UPDLOCK/HOLDLOCK once per new batch per run. Low frequency, and any existing index
    leading on RunID will already narrow it, so this is a nicety rather than a necessity -
    but it also keeps that lock as short as possible, which matters because it is held while
    the line is scanning.
*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.PP_RunItems') AND name = 'IX_PP_RunItems_PcbBatch')
BEGIN
    CREATE NONCLUSTERED INDEX IX_PP_RunItems_PcbBatch
        ON dbo.PP_RunItems (RunID, PcbBatchID);
END
GO

/*
    ---------------------------------------------------------------------------------------
    3. Tbl_PcbBakingSerial / Tbl_PcbBakingBatch   -- new tables, low volume
    ---------------------------------------------------------------------------------------
    IX_Tbl_PcbBakingSerial_Batch backs the quantity control's COUNT(*) per batch, and
    IX_Tbl_PcbBakingBatch_Wo backs "the open batch for this work order" at each scan.

    Both tables are small (one row per board, one per batch) so these matter far less than
    index 1 - a scan of a few hundred thousand rows is not the same problem as a scan of
    5.67M on every AOI tick. Create them at leisure.
*/
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.Tbl_PcbBakingSerial') AND name = 'IX_Tbl_PcbBakingSerial_Batch')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tbl_PcbBakingSerial_Batch
        ON dbo.Tbl_PcbBakingSerial (BatchID);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.Tbl_PcbBakingBatch') AND name = 'IX_Tbl_PcbBakingBatch_Wo')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Tbl_PcbBakingBatch_Wo
        ON dbo.Tbl_PcbBakingBatch (WorkOrderNumber, ClosedAt);
END
GO
