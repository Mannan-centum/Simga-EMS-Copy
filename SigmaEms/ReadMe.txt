Prerequisites
-------------
.NET Framework 4.0


Version History
---------------

7.0.0.241 - 02/07/2024
SigmaEms database moved to CTMDB server (Sujith S Khapare)

7.0.0.162 - 25/12/2024 - Ragini 
Removed Stage In process.


7.0.0.161- 22/12/2023 -Ragini
added control for SNCF to match same Bin codes for each WO in Rework, SMT Traceability, View unit Location.


7.0.0.160- 20/12/2023 -Ragini 
Added two Textboxes to maintain Subparts in Despatch Form.

7.0.0.159 - 14/12/2023 -Ragini
Deployed a control for Hitachi for Marrying Accessories Packing in PACK Stage

3.0.1.22 - 05/01/2018 - Sathish
CTB Consolidated reports provided in 'Material Planning' form

3.0.1.2 - 13/11/2017
Neuron ID Duplication Control

3.0.1.0 - 10/11/2017
SigmaEms database moved to CENTUMTS2012 server (Yogesh)

2.0.5.0 - 17/09/2017
SigmaEms database moved to CENTUMTS2012 server

2.0.4.0 - 23/08/2017
Forecast analysis functionality implemented. Microsoft Excel 15.0 object library reference added to implement 
importing of forecast data from excel files.

2.0.3.25 - 22/08/2017
Debug acceptance functionality implemented to have accountability for debug WIP.

2.0.3.22 - 11/08/2017
Material planning BOM extract modification.
Some manufactured items are converted as purchased item in BOM if it is sub-sontracted. But the sub level components
are not removed from BOM in Baan. If a main item has sub items in BOM and if that main item is declared as 
purchased item, then those sub items should be removed from multi level BOM.
Also condition added to exclude parts which will be effective in a future date (t_indt < CURRENT_TIMESTAMP)

2.0.3.17 - 28/07/2017
Validation implemented to check if same serial number is scanned for ESD cover and packing box while marrying
ESD cover and packing box label serial number to product serial number.

2.0.3.5 - 04/07/2017
Next customer serial number will be looked up automatically for Thales products based on the serial numbers updated
in purchase order screen.

2.0.3.2 - 04/07/2017
Scanning blocked if stage booking is done in less than the minimum operation timing specified in the operation activity
table. This is implemented to block clearing all the operation together at the same time.

2.0.3.0 - 27/06/2017
Option provided to link SIC files to an operation in product master. List of SIC files for the selected product
and selected operation will be displayed in stage booking screen for users to click and open the SIC file.

2.0.2.0 - 27/06/2017
Control implemented to block traceability serial number linking if loading verification is not completed for all the
components in that traceability number (including change over reels)

2.0.1.12 - 24/06/2017
Top 10 Priority work orders which has WIP qty > 0 are displayed in stage out screen to speed up top priority work orders.

2.0.1.9 - 20/06/2017
Inspection after rework implemented for testing failures. Rework done date will be updated only after completion
of inspection after rework. This is implemented to avoid moving boards back to testing stage after rework without doing
inspection. Users who are part of 'Sig_InspectionAfterRework' db role will be able to update inspection details in rework screen.

2.0.1.8 - 14/06/2017
Option provided to select process parameter from drop down instead of entering values. Options should be defined
in ParametersMaster table as semi colon seperated values. If options are defined then manual entry of process parameter 
is blocked in stage out screen. Started with chemical cleaning stages

2.0.1.4 - 14/06/2017
Option provided to update work order priority while creating work order. Report will be provided to display 
top prioprity work orders pending at SMT (Thales audit NC closure)

2.0.1.3 - 14/06/2017
Special process instructions provided for specific stages (Thales audit NC closure)

2.0.1.2 - 13/06/2017
Only approved SMT BOM will appear in 'Select Product' drop down in FrmPpRun form.

2.0.0.95 - 09/06/2017
Purchase KPI form provided to update daily purchase KPI metrics by each buyer. This data will be provided in a purchase
dashboard report with automated daily mail alerts for daily reviews.

2.0.0.90 - 07/06/2017
Fixed content validation implemented for sub-assembly marrying. Some products will have accessories which need to be linked
to main assembly. The part number of accessory to be used will be a fixed at the time of defining marrying option in product master.
This fixed part number only should be entered at the time of doing stage booking. For this validation to work, fixed content 
should be enclosed within square brackets in product master

2.0.0.89 - 06/06/2017
Dock audit functionality implemented.

2.0.0.86 - 06/06/2017
Thales JTAG test auto stage out implemented.

2.0.0.78 - 30/05/2017
Shelf life control disabled for customer approved components (CAPD). This works only if the manufacturer date code is 
updated as 'CAPD' in Baan GRN label datamatrix.

2.0.0.71 - 27/05/2017
SMT line number process parameter added for PRI TOP and PRI BOT stages. Validation implemented to check if the line
number entered is a numeric value between 1 to 5. SMT line number information will be used for analysing rejections
and SMT output qty by line number.

2.0.0.67 - 26/05/2017
Trixell MIMO functional test auto stage out implemented.

2.0.0.64 - 17/05/2017
Option provided to exclude or not to exclude EWP allocated stock in material planning.

2.0.0.63 - 16/05/2017
Item description and item type fields provided in material planning shortage calculation grid view.

2.0.0.59 - 12/05/2017
Control implemented to block serial number linking if traceability is not completed

2.0.0.56 - 09/05/2017
Operation parameters selection during stage-out changed from product master to parameters master table.
This is done to ensure that process parameters are prompted while stage booking even if it is not 
configured in product master. Auto append of process parameter configuration in product master removed.

2.0.0.55 - 09/05/2017
Changes done to extract serial number by stripping additional details in bar code in despatch form 

2.0.0.48 - 02/05/2017
Pass/fail selection for 'FINAL VISUAL INSPECTION' stage is cleared after each scan to force pass/fail selection.
This control is to avoid declaring fail boards as pass by mistake. Request raised by Bhaskar

2.0.0.47 - 02/05/2017
EWP allocated stock removed from total stock for calculating shortages in material planning module.

2.0.0.46 - 02/05/2017
Database roles created for auto stage out for TRI AOI and ABB 800 X. Auto stage out screen will open only for
users who are added to these roles. Stage authorisation provided to the users for manual stage booking should be removed so that
stage booking for these stages will happen only through auto stage out.

2.0.0.40 - 28/04/2017
Feeder type column provided in PCBA BOM. Feeder type will be printed in loading list

2.0.0.27 - 19/04/2017
Shortage calculation functionality implemented for material planners to analyse the shortages for several demand 
scenarios.

2.0.0.19 - 07/04/2017
Auto stage out implemented for TRI AOI machine

2.0.0.17 - 05/04/2017
Nice label bmp file storage location changed to MyDocuments folder to avoid giving write permission to 
network folder.

2.0.0.16 - 05/04/2017
Work order stage out enabled temporarily for PACK stage to clear old PACK stage pending WIP

2.0.0.15 - 04/04/2017
Auto stage out trial-1 for TRI AOI machine

2.0.0.13 - 28/03/2017
Shelf life control modified to check extended shelf life expiry date from component master.

2.0.0.12 - 28/03/2017
Option provided to update shelf life concession expiry date in component master. Extended shelf life date
will be looked up from component master for shelf life expired parts as per BAAN.

2.0.0.10 - 25/03/2017
'OriginalOutDateTime' field added in 'WorkOrderOpSerialNbs' table which will be used for yield calculation.
Yield reports for a given date range keeps changing because 'OutDateTime' field gets updated after a serial number
is passed after rework. To avoid this problem, yield reports should always be queried based on 'OriginalOutDateTime'.
'eSig_AppendWorkOrderOpSerialNb' stored procedure changed to update 'OriginalOutDateTime'

2.0.0.5 - 21/03/2017
Option provided to automatically create work orders in Sigma by extracting BAAN work orders.

2.0.0.2 - 21/03/2017
IGI inspection parameter master form provided to create master list of inspection parameters and projects applicable
for each parameter

2.0.0.0 - 20/03/2017
Upgraded to VS2015. 
.NET Framework remains 4.0 (Framework will be upgraded after migrating all XP machines Winodws7 and above)

1.0.5.17 - 15/03/2017
Drop down provided for debug action in debug screen to avoid entering random text and control implemented to check if
component location is updated for non NDF debug action

1.0.5.14 - 14/03/2017
Auto stage out implemented for ABB PACT 800 X functional tester

1.0.5.10 - 08/03/2017
Storage location from BAAN updated into PP_RunItems table to print storage location in kit issue report. Items picking
in stores can be done seperately for top and bottom kits using Sigma kit issue report instead of picking all items
for a work order and segregating into top and bottom kit.

1.0.5.9 - 07/03/2017
Shelf life control implemented in SMT traceability for T and R series projects (Thales, Trixel, Rafael). Scanning blocked in
SMT traceability for shelf life expired parts and parts for which shelf life is not defined in BAAN.

1.0.5.7 - 03/03/2017
Trial shelf life control sub-routine implemented in FrmPpRun form to try BAAN access from Sigma.

1.0.5.5 - 03/03/2017
Applicable only for 'T' and 'R' series products
- Control implemented to block printing loading list if manufacturer date code is not updated for all part numbers.
This control is to ensure that shelf life validation is done for all part numbers.
- Single bar code scanning for manufacturer date code blocked

1.0.5.0 - 28/02/2017
Kit preparation form provided to update kit readiness details for each SMT line and shift. SSRS report will be provided
to alert production team about kit availability thorugh a big monitor in shop floor

1.0.4.88 - 21/02/2017
Despatch note second approval option provided.

1.0.4.84 - 17/02/2017
Manual updation blocked for following fields in SMT traceability to avoid wrong entry of data.
GRN Number, BAAN LotNumber, SupplierLotNumber, ManfacturerPartNumber, ManufacturerDateCode

1.0.4.78 - 16/02/2017
Pack plan automation for WIP quantity implemented. For products which has sub-assemblies, the minimum WIP qty of 
sub-assemblies will be considered as WIP qty for main assembly. Pack plan for CTB quantity will be implemented after
validating CTB calculations in TPP software.

1.0.4.73 - 08/02/2017
Below changes implemented in depatch form
- Invoice Qty field added & compared with scanned serail numbers Qty
- Scanning should be allowed only if the serial number is closed in WIP
- CoC reviewer and approver group created and access control implemented

1.0.4.72 - 01/02/2017
Control implemented to block changing loaded qty after completion of loading verification or reel change

1.0.4.60 - 11/01/2017
Despatch form provided for creating CoC

1.0.4.54 - 03/01/2017
Pack plan form provided to create 13 week pack plan. First week out of 13 week pack plan will be taken as current 
week production plan.

1.0.4.48 - 28/12/2016
Auto stage out implemented for stage 'COMPONENT ASSEMBLY AND SOLDERING' while scanning serial number for linking
to traceability number. This is done to avoid manual stage booking of this stage for some Rafael products.

1.0.4.46 - 27/12/2016
Control implemented to block linking same customer serial number to same product code twice. One customer serial number can
be linked different product codes.

1.0.4.37 - 23/12/2016
Option provided to enter customer purchase order number for Rafael products while creating work order. This purchase order
number will be printed in Rafael travellers.

1.0.4.33 - 21/12/2106
Option provided to update traveller description in product master to print operation description in traveller as required by
customer (implemented only for Rafael traveller)

1.0.4.31 - 16/12/2016
Traceability serial number linked date included in serial number linking form.

1.0.4.24 - 14/12/2016
Control implemented to block creating multiple traceability record for a same work order number.

1.0.4.23 - 13/12/2016
Option provided to stage out all serial numbers in a work order for PCB BAKING and IONIC CONTAMINATION TEST stage.

1.0.4.14 - 02/12/2016
Field provided in operation master list to define operations which does not require stage booking in product master. Users can select
all operations in product master for stage booking but the stage will not be created for operations which are configured as 
not to have stage in operation master list.

1.0.4.4 - 25/11/2016
WIP stage will be marked as 'Scrap' for serial numbers declared as scrap in rework screen. Confirmation will be  prompted for
scrap declaration to avoid clicking scrap declaration check box by mistake.

1.0.4.1 - 24/11/2016
Process parameter entry implemented in Stage Out screen. These process parameters will be printed in batch traveller.

1.0.3.102 - 23/11/2016
Process parameters will be automatically updated while creating stage in product master.

1.0.3.97 - 16/11/2016
Option provided to create stage booking for an operation in product master

1.0.3.94 - 15/11/2016
Option provided to update process parameters in product master. Process parameters will be prompted for a stage booking session
instead of every board serial number. Process parameter will be printed in batch traveller for Thales.

1.0.3.85 - 02/11/2016
Purchase order form provided to create customer purchase order details along with customer serial numbers. Customer serial
number will be validated based on this data while marrying internal serial number to customer serial number. This linked customer 
serial number will be used to create CoC (Certificate of Conformance)

1.0.3.82 - 20/10/2016
Option provided to filter defect list in stage out screen to make it easier find the defect codes.

1.0.3.80 - 19/10/2016
Option provided to  change sub-assembly serial numbers married to parent serial number in case of failure of sub-assemblies.
Only authorised users can access this screen. Sub-assembly serial number can't be changed if parent serial number is cleared 
at PACK stage.

1.0.3.69 - 12/10/2016
4 fields provided in products master (CustomerBomRev, CustomerBomAmendment, DataPackRev, AssemblyDrawingNo) to create 
COC (Certificate Of Confromance). 'eSig_CreateWorkOrder' stored procedure modificed to update these new fields from product
master to work order.

1.0.3.67 - 08/10/2016
Option provided to enter shift number in production plan. Shift number will be suffixed to plan date in squre bracket eg.[1]
Option provided to create plan dates from start date as chosen by the user. Plan date and shift number will be split into 2 fields
while updating PlanMaster table.

1.0.3.62 - 07/10/2016
Backend traceability components will be updated at the time of creating work order instead of updating at the time of
creating backend traceability. Control will be implemented at final inspection stage to check if traceability details
are updated for backend components.

1.0.3.61 - 06/10/2016
Some products require continuous serial numbers across models. Option provided to enter the starting serial number by ticking a
check box while creating work order.

1.0.3.59 - 05/10/2016
Option provided to update daily shift wise production plan

1.0.3.55 - 30/09/2016
Lot inspection form implemented. Option povided to locate the serial number by scanning. Option provided to update defect for
individual serial number and lot inspection result.

1.0.3.50 - 28/09/2016
Lot inspection functionality implemented. Lot creation form provided. Lot inspection form will be provided in next version.

1.0.3.41 - 23/09/2016
Stage selection moved to login form and stage out screen will be opened directly from login form. Only the stage selected in login form
will be available for selection in stage out form. Stage will be automatically selected in stage out screen instead of manual selection.

1.0.3.39 - 21/09/2016
Automatic selection of work order implemented during stage out if the scanned serial number does not belong to selected work order.
In the old method, user is alerted that the serial number does not belong to selected work order. Users will select work order 
and stage manually.

1.0.3.38 - 20/09/2016
Form provided to upload BAAN work orders to Sigma. This master list of BAAN work orders will be used validate correct work order number 
entry while creating Sigma work orders.

1.0.3.37 - 16/09/2016
Feeders maintenance tracker implemented.

1.0.3.33 - 13/09/2016
Option provided in production plan to enter unit price to calculate plan vs actual in terms of value as well as qty

1.0.3.32 - 11/09/2016
Rejection from TEST stages will move to 'Debug' instead of 'Rework'. Boards which are rejected from the stages where 
stage group is defined as 'TEST' in operation master list, will be marked with WIP stage as 'Debug'. Control implemented at rework stage
to block the serial number if the board is pending for debug.

1.0.3.31 - 10/09/2016
Repair action panel will be hidden in stage out screen if the selected operation belongs to TEST stage group.
Repair action will be filled at debug stage.

1.0.3.30 - 10/09/2016
ABB Vadodra customer serial number validation implemented. Serial number and part number in customer serial number should match with
scanned serial number and selected product code.

1.0.3.29 - 08/09/2016
Control implemented to check linking of SMT traceability number for a PCBA serial number. Stage out for 'PRI TOP' and 'PRI BOT'
will be blocked if traceability number linking is not done.

1.0.3.24 - 07/09/2016
Option provided to extract nominal values in component master. Extracted values to be verified and missing values to be updated
by component engineer.

1.0.3.23 - 06/09/2016
Option provided to update traveller related fields in product master (for Rafael traveller). These fields will be printed in traveller.

1.0.3.22 - 06/09/2016
Manual placement components and PCB will be appended to SMT traceability record at the time of creating traceability sheet. 
Components will be appended based on manual placement and PCB flags defined in product BOM (MT, MB, PCB).

1.0.3.17 - 29/08/2016
Option provided to block serial number reset in product master. Serial numbers should not be reset for some products even if
there is a change in date code.
  
1.0.3.14 - 28/08/2016
Validation implemented to check that defect code is updated only after clicking new record button in stage out failure entry.

1.0.3.11 - 25/08/2016
Component master form provided to have master list of all the components used in all projects with nominal values
and percentage tolerance details. This data will be used to fetch nominal value and tolerance at the time of creating
SMT BOM. This implementation is to avoid wrong updation of values and tolerance during automated extract or or manual
update while creating SMT BOM.

1.0.3.7 - 23/08/2016
Approval control implemented for PCBA BOM. Approved PCBA BOM only will be shown in drop down in SMT traceability screen.
Restriction in SMT traceability will be implemented after approval of all PCBA BOMs

1.0.3.6 - 22/08/2016
Validation implemented to block scanning different panel number for a work order other than what is assigned at the time
of serial number creation.

1.0.3.0 - 19/08/2016
Option provided to flag manual placement components and PCB in product BOM. Manual placement components will be updated 
along with machine placement components while creating traceability sheet

1.0.2.98 - 17/08/2016
Option provided to view details of project, product, work order and stage in failure analysis form.

1.0.2.93 - 12/08/2016
Validation implemented to block linking one sub assembly serial number for multiple box build assemblies.

1.0.2.91 - 12/08/2016
SMT traceability product list will be populated as per work order number instead of showing all products. This control is 
implemeted to avoid having different product code for work order and SMT traceability.

1.0.2.90 - 12/08/2016
Loading verification green back color will be refreshed after clicking 'Loading Verification' button.

1.0.2.89 - 12/08/2016
Option provided to scan reel datamatrix in rework screen to capture GRN number, supplier lot number, MPN and manufacturer date code.
Control implemented to check that traceability details are updated for repair action marked as 'Replace'

1.0.2.12 - 29/06/2016
Skill level entry form provided to enter skill levels of operators for each operation. This data will be used to
generate skill matrix report

1.0.2.8 - 28/06/2016
Panel number linking implemented as part of 'STAGE IN' operation. Automatic linking of panel number to serial number
at the time of work order creation does not work because, some serial numbers will not be used due illegible printing.

1.0.2.0 - 24/06/2016
Nice label printing reference added and label printing form provided. Label printing form will open only if NiceLabelPro version 6
is installed in the PC.

1.0.1.0 - 26/04/2016
First deployment version with all the functinoalities of STARS and additional functionalities like SMT traceability,
WIP and yeild reports, defects pareto chart, forward and backward traceability reports, work order creation with automated
serial number generation, product master BOM entry, stage booking with option to update rejection details, 
picking component details based on entered location number, debug entry, rework entry, operation timings entry,
weekly production plan entry, option to define sub-assemblies in product master, marrying sub assemblies during stage booking

1.0.0.14 - 17/03/2016
Option provided create stages master list which will be available for selection in product master.
New DB role will be created with the stage name. New users can be associated to different stage DB roles. Users who do not
belong to a stage DB role will not be able to clear that stage. 

1.0.0.9 - 15/03/2016
- Machines and production cells master list form provided
- Product master form implemented with option to capture operation timings

1.0.0.5 - 01/03/2016
- Pick and place traceability concept modified to capture reel changes within the same traceability number instead
of creating new traceability number by copying all the component details of selected traceability number. This implementation
will reduce the database size by capturing only the reel changes in the existing traceability number itself.

- PCBA serial number linking with traceability number and set number implemented.

Logic for backward traceability:
Fetch the traceability number and set number associated with the PCBA serial number from PP_TraceabilityLink table
Fetch the records from PP_RunItems table for the given set number using the following condition

SELECT  ComponentPartNumber, IgaReceiptNumber, LotNumber, SupplierLotNumber
FROM    PP_RunItems
WHERE   (SetNumber = @SetNumber) OR
        (SetNumber < @SetNumber) AND (ChangedSetNumber < @SetNumber) AND (ReelChanged = 0) OR
        (SetNumber < @SetNumber) AND (ChangedSetNumber > @SetNumber) AND (ReelChanged = 1)


1.0.0.3 - 15/02/2016
Pick and place traceability form implemented.

1.0.0.0 - 29/12/2015
First version with pick and place BOM