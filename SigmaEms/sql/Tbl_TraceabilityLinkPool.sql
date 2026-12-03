/*
    Recent-link pool - a small, self-clearing table that answers "was this board linked?" for
    the AOI traceability gate without touching the ~5.67M-row PP_TraceabilityLinkNewSerialNbs.

    WHY
    ---
    PP linking happens minutes-to-hours before AOI, so in normal flow the answer is always
    about a very recent board. Writing those serials into a table that holds only the last
    N days keeps the gate's lookup on a few thousand rows instead of millions.

    WHAT THIS IS NOT
    ----------------
    It is NOT a second source of truth. PP_TraceabilityLinkNew remains authoritative. The pool
    is a cache: a HIT is a definite yes, a MISS means "ask the real table" - never "not linked".
    That fallback is what stops a reworked board, returning to AOI after the pool has purged
    its row, from being falsely blocked.

    The row is written in the SAME transaction as the link itself (see
    SigmaDataHandler.getRunitemsandlinkSerialNo), so the pool can never claim a board is
    linked when the link failed.

    No indexes here beyond the primary key - see PcbBatchTrace_Indexes.sql.
    PK on SerialNumber is what the gate seeks on, and it also makes the insert idempotent.

    Run ONCE against the target SQL Server.
*/

IF OBJECT_ID('dbo.Tbl_TraceabilityLinkPool', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_TraceabilityLinkPool
    (
        SerialNumber VARCHAR(100) NOT NULL,
        LinkedAt     DATETIME     NOT NULL CONSTRAINT DF_TraceabilityLinkPool_LinkedAt DEFAULT (GETDATE()),
        CONSTRAINT PK_Tbl_TraceabilityLinkPool PRIMARY KEY CLUSTERED (SerialNumber)
    );
END
GO

/*
    Bounded purge. Called opportunistically once per session when the PP linking form opens
    (SigmaDataHandler.PurgeTraceabilityLinkPool), so the pool maintains itself with no SQL
    Agent job.

    DELETE TOP (n) is deliberate: it can never turn into a long-running lock on a table the
    line is writing to. If a backlog ever builds, successive sessions whittle it down.

    Retention is passed by the caller (default 14 days) - long enough to cover any normal
    link-to-AOI gap several times over, short enough to keep the table tiny.
*/
IF OBJECT_ID('dbo.eSig_PurgeTraceabilityLinkPool', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_PurgeTraceabilityLinkPool;
GO

CREATE PROCEDURE dbo.eSig_PurgeTraceabilityLinkPool
    @RetentionDays INT = 14,
    @MaxRows       INT = 20000
AS
BEGIN
    SET NOCOUNT ON;

    DELETE TOP (@MaxRows) FROM dbo.Tbl_TraceabilityLinkPool
    WHERE LinkedAt < DATEADD(DAY, -@RetentionDays, GETDATE());
END
GO
