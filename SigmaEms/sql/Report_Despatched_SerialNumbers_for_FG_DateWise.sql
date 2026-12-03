/*
  Despatched FG serial numbers (with married sub-assemblies) for a ShipmentDate range - every product.
  Date-range twin of Report_Despatched_SerialNumbers_for_FG, which filters by @Product_Code instead.
  Same columns and joins. Parameters are named @FromDate / @ToDate so the Reports page (FrmReports)
  shows its date pickers. Both dates are inclusive: ShipmentDate is a datetime, so the upper bound is
  "before the day after @ToDate".
  Like the original, only serials that have a sub-assembly marriage appear (inner join).
  Run once on CTMDB (SigmaEms); the Reports page picks up any Report_* procedure by itself.
*/
USE [SigmaEms]
GO
CREATE OR ALTER PROCEDURE [dbo].[Report_Despatched_SerialNumbers_for_FG_DateWise]
    @FromDate DATETIME,
    @ToDate   DATETIME
AS
SET NOCOUNT ON

SELECT [DespatchNumber]
      ,[ShipmentDate]
      ,[CustomerName]
      ,[CustomerAddress]
      ,[ProductCode]
      ,[ProductDescription]
      ,[PurchaseOrderNumber]
      ,[InvoiceNumber]
      ,[DespatchQty]
      ,[CustomerBomRev]
      ,[CustomerBomAmendment]
      ,[DataPackRev]
      ,[AssemblyDrawingRevNo]
      ,[AssemblyDrawingNo]
      ,[SubmittedBy]
      ,[SubmittedDate]
      ,[Despatch].[Remarks]
      ,[ReviewedOrCertifiedBy]
      ,[ReviewedOrCertifiedDate]
      ,[CocFormatNumber]
      ,[ApprovedBy]
      ,[ApprovedDate]
      ,[IsCustomerPOVerified]
      ,DespatchSerialNumbers.[SerialNumber]
      ,[CustomerSerialNumber]
      ,[ConcessionNumber]
      ,SubAssemblyProductCode
      ,SubAssemblySerialNb
  FROM [dbo].[Despatch]
  INNER JOIN DespatchSerialNumbers ON Despatch.DespatchID = DespatchSerialNumbers.DespatchID
  INNER JOIN WorkOrderOpSerialNbs ON WorkOrderOpSerialNbs.SerialNumber = DespatchSerialNumbers.[SerialNumber]
  INNER JOIN WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
 WHERE [Despatch].ShipmentDate >= CAST(@FromDate AS DATE)
   AND [Despatch].ShipmentDate <  DATEADD(DAY, 1, CAST(@ToDate AS DATE))
 ORDER BY [Despatch].ShipmentDate, [DespatchNumber], DespatchSerialNumbers.[SerialNumber]
GO
