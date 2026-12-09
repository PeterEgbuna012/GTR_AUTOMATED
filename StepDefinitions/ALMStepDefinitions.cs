using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2010.Excel;
using GTR_AUTOMATED.Pages;
using GTR_AUTOMATED.Utilities;
using GTR_Automated_Tests.Pages;
using OpenQA.Selenium;
using Reqnroll;
using System.Diagnostics.Metrics;
using System.Numerics;
using GivenAttribute = Reqnroll.GivenAttribute;
using Table = Reqnroll.Table;

namespace GTR_AUTOMATED.StepDefinitions
{
    [Binding]
    public sealed class ALMStepDefinitions
    {

        private readonly IWebDriver driver;
        private readonly ALMPOM pom;

        public ALMStepDefinitions(IWebDriver drv)
        {
            driver = drv;
            pom = new ALMPOM(driver);

        }


        // Create Asset from Asset Template Step Definitions




        [Given("I open application Assets Template")]
        public void GivenIOpenApplicationAssetsTemplate()
        {
            AllureLogger.LogStep("Open [Go To] menu",
                pom.OpenGoToMenu);
            AllureLogger.LogStep("Open Assets Menu",
                pom.AssetMenuButton);
            AllureLogger.LogStep("Launch Assets Application",
                pom.AssetApplication);
        }


        [Given("I enter following Asset data:")]
        public void GivenIEnterFollowingAssetData(Table table)
        {
            string AssetTemplate = table.Rows[0]["Asset Template"];
            string Description = table.Rows[0]["Description"];
            string AssetDescription = table.Rows[0]["Asset Description"];
            pom.EnterFollowingAssetData(AssetTemplate, Description, AssetDescription);
        }

        [Given("I open Select Value lookup of Asset Type field")]
        public void GivenIOpenSelectValueLookupOfAssetTypeField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Asset Type field",
              pom.OpenSelectValueLookupOfAssetTypeField);
        }

        [Given("I filter table Asset Type:")]
        public void GivenIFilterTableAssetType(Table table)
        {
            string AssetType = table.Rows[0]["Asset Type"];
            pom.FilterTableAssetType(AssetType);
        }

        [Given("I select no. {int} record from Asset Type table records")]
        public void GivenISelectNo_RecordFromAssetTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Asset Type table records",
             () => pom.SelectNoRecordFromAssetTypeTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Manufacturer field")]
        public void GivenIChooseSelectValueFromDetailMenuOfManufacturerField()
        {
            AllureLogger.LogStep("Detail Menu Of Manufacturer Field",
                pom.DetailMenuOfManufacturerField);
            AllureLogger.LogStep("Select Value Option",
                pom.SelectValueOption);
        }

        [Given("I filter table Manufacturer:")]
        public void GivenIFilterTableManufacturer(Table table)
        {
            string Company = table.Rows[0]["Company"];
            pom.FilterTableManufacturer(Company);
        }

        [Given("I select no. {int} from Manufacturer table records")]
        public void GivenISelectNo_FromManufacturerTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Manufacturer table records",
             () => pom.SelectNoFromManufacturerTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Vendor field")]
        public void GivenIChooseSelectValueFromDetailMenuOfVendorField()
        {
            AllureLogger.LogStep("Detail Menu Of Vendor Field",
                pom.DetailMenuOfVendorField);
            AllureLogger.LogStep("Select Value Option",
                pom.SelectValueOptionVendor);
        }

        [Given("I filter table Vendor:")]
        public void GivenIFilterTableVendor(Table table)
        {
            string Company = table.Rows[0]["Company"];
            pom.FilterTableVendor(Company);
        }

        [Given("I select no. {int} record from Vendor table records")]
        public void GivenISelectNo_RecordFromVendorTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Vendor table records",
            () => pom.SelectNoRecordFromVendorTableRecords(recordNumber));
        }

        [Given("I add following data:")]
        public void GivenIAddFollowingData(Table table)
        {
            string PurchasePrice = table.Rows[0]["Purchase Price"];
            string ReplacementCost = table.Rows[0]["Replacement Cost"];
            string Budgeted = table.Rows[0]["Budgeted"];
            string Priority = table.Rows[0]["Priority"];
            pom.AddFollowingData(PurchasePrice, ReplacementCost, Budgeted, Priority);
        }


        [Given("I select action change status to ACTIVE")]
        public void GivenISelectActionChangeStatusToACTIVE()
        {
            AllureLogger.LogStep("I select action",
               pom.SelectAction);
            AllureLogger.LogStep("I select Change status button",
              pom.ChangeStatusButton);
            AllureLogger.LogStep("I select dropdown option",
              pom.DropDownOption);
            AllureLogger.LogStep("I select ACTIVE status",
              pom.ISelectActiveStatus);
        }

        [Given("I select dialog button OK")]
        public void GivenISelectDialogButtonOK()
        {

            AllureLogger.LogStep("I select dialog button OK",
              pom.SelectDialogButtonOK);
        }


        [Given("I verify asset status ACTIVE")]
        public void GivenIVerifyAssetStatusACTIVE()
        {
            AllureLogger.LogStep("I verify asset status ACTIVE",
              pom.VerifyAssetStatusACTIVE);
        }

        [Given("I take screenshot of Create Asset from Asset Template test")]
        public void GivenITakeScreenshotOfCreateAssetFromAssetTemplateTest()
        {
            AllureLogger.LogStep("I take screenshot of Create Asset from Asset Template test",
                pom.TakeScreenshotOfCreateAssetFromAssetTemplateTest);
        }



        // Delete Asset Template Step Definitions


        [Given("I filter table Assets Template:")]
        public void GivenIFilterTableAssetsTemplate(Table table)
        {
            string AssetsTemplate = table.Rows[0]["Assets Template"];
            AllureLogger.LogStep($"filter table Assets Template: {AssetsTemplate}", () =>
                pom.FilterTableAssetsTemplate(AssetsTemplate));
        }

        [Given("I select no. {int} record from Assets Template table records")]
        public void GivenISelectNo_RecordFromAssetsTemplateTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Assets Template table records",
             () => pom.SelectNoRecordFromAssetsTemplateTableRecords(recordNumber));
        }

        [Given("I select action Delete Asset Template")]
        public void GivenISelectActionDeleteAssetTemplate()
        {
            AllureLogger.LogStep("I select action",
               pom.SelectAction);
            AllureLogger.LogStep("I select Delete Asset Template",
              pom.DeleteAssetTemplate);
        }

        [Given("I select dialog button Yes")]
        public void GivenISelectDialogButtonYes()
        {
            AllureLogger.LogStep("I select dialog button Yes",
              pom.SelectDialogButtonYes);
        }

        [Given("I verify Asset table has no records")]
        public void GivenIVerifyAssetTableHasNoRecords()
        {
            AllureLogger.LogStep("I verify Asset table has no records",
               pom.VerifyAssetTableHasNoRecords);
        }


        [Given("I take screenshot of Delete Asset Template test")]
        public void GivenITakeScreenshotOfDeleteAssetTemplateTest()
        {
            AllureLogger.LogStep("I take screenshot of Delete Asset Template test",
                pom.TakeScreenshotOfDeleteAssetTemplateTest);
        }




        // Create an Asset Step Definitions

        [Given("I choose Select Value from Detail Menu of Asset Location field")]
        public void GivenIChooseSelectValueFromDetailMenuOfAssetLocationField()
        {
            AllureLogger.LogStep("Detail Menu Of Asset Location Field",
                pom.DetailMenuOfAssetLocationField);
            AllureLogger.LogStep("Select Value Option Asset Location",
                pom.SelectValueOptionAssetLocation);
        }

        [Given("I filter table Asset Location:")]
        public void GivenIFilterTableAssetLocation(Table table)
        {
            string AssetLocation = table.Rows[0]["Location"];
            pom.FilterTableAssetLocation(AssetLocation);
        }

        [Given("I select no. {int} record from Asset Location table records")]
        public void GivenISelectNo_RecordFromAssetLocationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Asset Location table records",
             () => pom.SelectNoRecordFromAssetLocationTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Rotating Item field")]
        public void GivenIChooseSelectValueFromDetailMenuOfRotatingItemField()
        {
            AllureLogger.LogStep("Detail Menu Of Rotating Item Field",
               pom.DetailMenuOfRotatingItemField);
            AllureLogger.LogStep("Select Value Option Rotating Item",
                pom.SelectValueOptionRotatingItem); 
        }

        [Given("I filter table Rotating Item:")]
        public void GivenIFilterTableRotatingItem(Table table)
        {
            string Item = table.Rows[0]["Item"];
            pom.FilterTableRotatingItem(Item);
        }

        [Given("I select no. {int} record from Rotating Item table records")]
        public void GivenISelectNo_RecordFromRotatingItemTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Rotating Item table records",
             () => pom.SelectNoRecordFromRotatingItemTableRecords(recordNumber));
        }

        [Given("I enter following Asset details:")]
        public void GivenIEnterFollowingAssetDetails(Table table)
        {
            string Description = table.Rows[0]["Description"];
            string SerialNumber = table.Rows[0]["Serial Number"];
            pom.EnterFollowingAssetDetails(Description, SerialNumber);
        }

        [Given("I open Select Value lookup of Calendar field")]
        public void GivenIOpenSelectValueLookupOfCalendarField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Calendar field",
              pom.OpenSelectValueLookupOfCalendarField);
        }

        [Given("I select no. {int} record from Calendar table records")]
        public void GivenISelectNo_RecordFromCalendarTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Calendar table records",
             () => pom.SelectNoRecordFromCalendarTableRecords(recordNumber));
        }

        [Given("I open Select Value lookup of Asset Shift field")]
        public void GivenIOpenSelectValueLookupOfAssetShiftField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Asset Shift field",
              pom.OpenSelectValueLookupOfAssetShiftField);
        }

        [Given("I select no. {int} record from Shift table records")]
        public void GivenISelectNo_RecordFromShiftTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Shift table table records",
             () => pom.SelectNoRecordFromShiftTableRecords(recordNumber));
        }


        [Given("I add following asset data:")]
        public void GivenIAddFollowingAssetData(Table table)
        {
            string PurchasePrice = table.Rows[0]["Purchase Price"];
            string ReplacementCost = table.Rows[0]["Replacement Cost"];
            string Budgeted = table.Rows[0]["Budgeted"];
            string Inventory = table.Rows[0]["Inventory"];
            pom.EnterFollowingAssetDatas(PurchasePrice, ReplacementCost, Budgeted, Inventory);
        }
               

        [Given("I select Change Status button")]
        public void GivenISelectChangeStatusButton()
        {
            AllureLogger.LogStep("I select Change Status button",
              pom.SelectChangeStatusButton);
        }

        [Given("I select Active from dropdown menu option of New Status field")]
        public void GivenISelectActiveFromDropdownMenuOptionOfNewStatusField()
        {
            AllureLogger.LogStep("I select dropdown menu option",
             pom.DropDownmenuOption);
            AllureLogger.LogStep("I select ACTIVE status",
              pom.SelectActiveStatus);
        }

        [Given("I set Memo field to test")]
        public void GivenISetMemoFieldToTest()
        {

            AllureLogger.LogStep("I set Memo field to test",
              pom.SetMemoFieldToTest);
        }

        [Given("I press dialog button OK of Change Status dialog")]
        public void GivenIPressDialogButtonOKOfChangeStatusDialog()
        {
            AllureLogger.LogStep("I press dialog button OK of Change Status dialog",
              pom.PressDialogButtonOKOfChangeStatusDialog);
        }

        [Given("I verify asset ID")]
        public void GivenIVerifyAssetID()
        {
            AllureLogger.LogStep("I verify asset ID",
           pom.VerifyAssetID);
        }


        [Given("I verify asset has status ACTIVE")]
        public void GivenIVerifyAssetHasStatusACTIVE()
        {
            AllureLogger.LogStep("I verify asset has status ACTIVE",
             pom.VerifyAssetHasStatusACTIVE);
        }

        [Given("I take screenshot of Create an Asset test")]
        public void GivenITakeScreenshotOfCreateAnAssetTest()
        {
            AllureLogger.LogStep("I take screenshot of Create an Asset test",
                pom.TakeScreenshotOfCreateAnAssetTest);
        }

        [Given("I take screenshot of Create an Asset Test Scenario")]
        public void GivenITakeScreenshotOfCreateAnAssetTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create an Asset Test Scenario",
                pom.TakeScreenshotOfCreateAnAssetTestScenario);
        }





        // Asset Update Step Definitions


        [Given("I filter asset table:")]
        public void GivenIFilterAssetTable(Table table)
        {
            string AssetDescription = table.Rows[0]["Asset Description"];
            string Status = table.Rows[0]["Status"];
            pom.FilterAssetTable(AssetDescription, Status);
        }

        [Given("I choose Select Value from Detail Menu of Classification field")]
        public void GivenIChooseSelectValueFromDetailMenuOfClassificationField()
        {
            AllureLogger.LogStep("Detail Menu Of Classification Field",
               pom.DetailMenuOfClassificationField);
            AllureLogger.LogStep("Select Value Option Classification",
                pom.SelectValueOptionClassification);
        }

        [Given("I select Classification")]
        public void GivenISelectClassification()
        {
            AllureLogger.LogStep("I select Classification",
               pom.SelectClassification);
        }

        [Given("I go to Tab Meters")]
        public void GivenIGoToTabMeters()
        {
            AllureLogger.LogStep("I go to Tab Meters",
             pom.GoToTabMeters);
        }

        [Given("I select button New Row")]
        public void GivenISelectButtonNewRow()
        {
            AllureLogger.LogStep("I select button New Row",
            pom.SelectButtonNewRow);
        }

        [Given("I choose Select Value from Detail Menu of Meter field")]
        public void GivenIChooseSelectValueFromDetailMenuOfMeterField()
        {
            AllureLogger.LogStep("Detail Menu Of Meter Field",
              pom.DetailMenuOfMeterField);
            AllureLogger.LogStep("Select Value Option Meter",
                pom.SelectValueOptionMeter);
        }

        [Given("I filter table Meter:")]
        public void GivenIFilterTableMeter(Table table)
        {
            string Meter = table.Rows[0]["Meter"];
            pom.FilterTableMeter(Meter);
        }

        [Given("I select no. {int} record from Meter table records")]
        public void GivenISelectNo_RecordFromMeterTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Meter table records",
             () => pom.SelectNoRecordFromMeterTableRecords(recordNumber));
        }

        [Given("I go to Tab Service Address")]
        public void GivenIGoToTabServiceAddress()
        {
            AllureLogger.LogStep("I go to Tab Service Address",
             pom.GoToTabServiceAddress);
        }

        [Given("I choose Select Value from Detail Menu of Service Address field")]
        public void GivenIChooseSelectValueFromDetailMenuOfServiceAddressField()
        {
            AllureLogger.LogStep("Detail Menu Of Service Address Field",
              pom.DetailMenuOfServiceAddressField);
            AllureLogger.LogStep("Select Value Option Service Address",
                pom.SelectValueOptionServiceAddress);
        }

        [Given("I filter table Service Address:")]
        public void GivenIFilterTableServiceAddress(Table table)
        {
            string ServiceAddress = table.Rows[0]["Service Address"];
            pom.FilterTableServiceAddress(ServiceAddress);
        }

        [Given("I select no. {int} record from Service Address table records")]
        public void GivenISelectNo_RecordFromServiceAddressTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Service Address table records",
            () => pom.SelectNoRecordFromServiceAddressTableRecords(recordNumber));
        }

        [Given("I go to Tab Asset")]
        public void GivenIGoToTabAsset()
        {
            AllureLogger.LogStep("I go to Tab Asset",
             pom.GoToTabAsset);
        }


        [Given("I take screenshot of Asset Update test")]
        public void GivenITakeScreenshotOfAssetUpdateTest()
        {
            AllureLogger.LogStep("I take screenshot of Asset Update test",
                pom.TakeScreenshotOfAssetUpdateTest);
        }





        // Change Asset Status Step Definitions


        [Given("I select Inactive from dropdown menu option of New Status field")]
        public void GivenISelectInactiveFromDropdownMenuOptionOfNewStatusField()
        {
            AllureLogger.LogStep("I select dropdown menu option",
             pom.DropDownmenuOption);
            AllureLogger.LogStep("I select Inactive status",
              pom.SelectInactiveStatus);
        }

        [Given("I verify asset has status INACTIVE")]
        public void GivenIVerifyAssetHasStatusINACTIVE()
        {
            AllureLogger.LogStep("I verify asset has status Inactive",
             pom.VerifyAssetHasStatusInactive);
        }

        [Given("I take screenshot of Change Asset Status test")]
        public void GivenITakeScreenshotOfChangeAssetStatusTest()
        {
            AllureLogger.LogStep("I take screenshot of Change Asset Status test",
                pom.TakeScreenshotOfChangeAssetStatusTest);
        }




        // Delete Asset Step Definitions

        [Given("I filter Assets:")]
        public void GivenIFilterAssets(Table table)
        {
            string Description = table.Rows[0]["Description"];
            pom.FilterAssets(Description);
        }

        [Given("I select action Delete Asset")]
        public void GivenISelectActionDeleteAsset()
        {
            AllureLogger.LogStep("I select action",
                pom.SelectAction);
            AllureLogger.LogStep("I select Delete Asset",
              pom.DeleteAsset);
        }

        [Given("I take screenshot of Delete Asset Test Scenario")]
        public void GivenITakeScreenshotOfDeleteAssetTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Asset Test Scenario",
               pom.TakeScreenshotOfDeleteAssetTestScenario);
        }



        // Create a Location Step Definitions



        [Given("I open application Locations \\(Tr)")]
        public void GivenIOpenApplicationLocationsTr()
        {
            AllureLogger.LogStep("Open [Go To] menu",
                pom.OpenGoToMenu);
            AllureLogger.LogStep("Open Assets Menu",
                pom.AssetMenuButton);
            AllureLogger.LogStep("I open application Locations (Tr)",
                pom.LocationsApplication);
        }

        [Given("I enter following Location details:")]
        public void GivenIEnterFollowingLocationDetails(Table table)
        {
            string LocationID = table.Rows[0]["Location ID"];
            string Description = table.Rows[0]["Description"];
            pom.EnterFollowingLocationDetails(LocationID, Description);
        }

        [Given("I open Select Value lookup of Location Type field")]
        public void GivenIOpenSelectValueLookupOfLocationTypeField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Location Type field",
                pom.OpenSelectValueLookupOfLocationTypeField);
        }

        [Given("I filter table Location Type:")]
        public void GivenIFilterTableLocationType(Table table)
        {
            string Type = table.Rows[0]["Type"];
            pom.FilterTableLocationType(Type);
        }

        [Given("I select no. {int} record from Location Type table records")]
        public void GivenISelectNo_RecordFromLocationTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Location Type table records",
              () => pom.SelectNoRecordFromLocationTypeTableRecords(recordNumber));
        }

        [Given("I verify Location has status OPERATING")]
        public void GivenIVerifyLocationHasStatusOPERATING()
        {
            AllureLogger.LogStep("I verify Location has status OPERATING",
             pom.VerifyLocationHasStatusOPERATING);
        }

        [Given("I select action Associate Systems with Location")]
        public void GivenISelectActionAssociateSystemsWithLocation()
        {
            AllureLogger.LogStep("I select action",
                pom.SelectAction);
            AllureLogger.LogStep("I Associate Systems with Location",
              pom.AssociateSystemsWithLocation);
        }

        [Given("I select add new row button of Associate Systems with Location")]
        public void GivenISelectAddNewRowButtonOfAssociateSystemsWithLocation()
        {
            AllureLogger.LogStep("I select add new row button of Associate Systems with Location",
                pom.SelectAddNewRowButtonOfAssociateSystemsWithLocation);
        }

        [Given("I open Select Value lookup of System field")]
        public void GivenIOpenSelectValueLookupOfSystemField()
        {
            AllureLogger.LogStep("I open Select Value lookup of System field",
                pom.OpenSelectValueLookupOfSystemField);
        }

        [Given("I filter table System:")]
        public void GivenIFilterTableSystem(Table table)
        {
            string System = table.Rows[0]["System"];
            pom.FilterTableSystem(System);
        }

        [Given("I select no. {int} record from System table records")]
        public void GivenISelectNo_RecordFromSystemTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from System table records",
             () => pom.SelectNoRecordFromSystemTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Parent field")]
        public void GivenIChooseSelectValueFromDetailMenuOfParentField()
        {
            AllureLogger.LogStep("Detail Menu Of Parent Field",
                pom.DetailMenuOfParentField);
            AllureLogger.LogStep("Select Value Option Parent field",
                pom.SelectValueOptionParent);
        }

        [Given("I filter table Parent:")]
        public void GivenIFilterTableParent(Table table)
        {
            string Location = table.Rows[0]["Location"];
            pom.FilterTableParent(Location);
        }

        [Given("I select no. {int} record from Parent table records")]
        public void GivenISelectNo_RecordFromParentTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Parent table records",
             () => pom.SelectNoRecordFromParentTableRecords(recordNumber));
        }

        [Given("I press Ok dialog button of Associate Systems with Location")]
        public void GivenIPressOkDialogButtonOfAssociateSystemsWithLocation()
        {
            AllureLogger.LogStep("I press Ok dialog button of Associate Systems with Location",
                pom.PressOkDialogButtonOfAssociateSystemsWithLocation);
        }

        [Given("I verify Location has associated System")]
        public void GivenIVerifyLocationHasAssociatedSystem()
        {
            AllureLogger.LogStep("I verify Location has associated System",
             pom.VerifyLocationHasAssociatedSystemRS);
        }

        [Given("I verify Location has associated Parent")]
        public void GivenIVerifyLocationHasAssociatedParent()
        {
            AllureLogger.LogStep("I verify Location has associated Parent",
             pom.VerifyLocationHasAssociatedParent);
        }
                        

        [Given("I take screenshot of Create a Location Test Scenario")]
        public void GivenITakeScreenshotOfCreateALocationTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Location Test Scenario",
               pom.TakeScreenshotOfCreateALocationTestScenario);
        }



        // Delete Location Step Definitions


        [Given("I filter Locations:")]
        public void GivenIFilterLocations(Table table)
        {
            string LocationID = table.Rows[0]["Location ID"];
            string Description = table.Rows[0]["Description"];
            pom.FilterLocations(LocationID, Description);
        }

        [Given("I select no. {int} record from Locations table records")]
        public void GivenISelectNo_RecordFromLocationsTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Locations table records",
             () => pom.SelectNoRecordFromLocationsTableRecords(recordNumber));
        }

        [Given("I select action Delete Location")]
        public void GivenISelectActionDeleteLocation()
        {
            AllureLogger.LogStep("I select action",
                pom.SelectAction);
            AllureLogger.LogStep("I select Delete Location",
              pom.DeleteLocation);
        }

        [Given("I take screenshot of Delete Locations Test Scenario")]
        public void GivenITakeScreenshotOfDeleteLocationsTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Location Test Scenario",
               pom.TakeScreenshotOfDeleteLocationsTestScenario);
        }





        // Search for Location Step Definitions



        [Given("I choose Classification from Detail Menu of Locations field")]
        public void GivenIChooseClassificationFromDetailMenuOfLocationsField()
        {
            AllureLogger.LogStep("Detail Menu Of Locations Field",
                pom.DetailMenuOfLocationsField);
            AllureLogger.LogStep("I Select Classification",
                pom.SelectLocationsClassification);
        }

        [Given("I take screenshot of Classification table records")]
        public void GivenITakeScreenshotOfClassificationTableRecords()
        {
            AllureLogger.LogStep("I take screenshot of Classification table records",
               pom.TakeScreenshotOfClassificationTableRecords);
        }

        [Given("I select no. {int} record from Classification Location table records")]
        public void GivenISelectNo_RecordFromClassificationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Classification table records",
              () => pom.SelectNoRecordFromClassificationTableRecords(recordNumber));
        }

        [Given("I verify Locations table has records")]
        public void GivenIVerifyLocationsTableHasRecords()
        {
            AllureLogger.LogStep("I verify Locations table has records",
                pom.VerifyLocationsTableHasRecords);
        }

        [Given("I take screenshot of Locations table records")]
        public void GivenITakeScreenshotOfLocationsTableRecords()
        {
            AllureLogger.LogStep("I take screenshot of Locations table records",
               pom.TakeScreenshotOfLocationsTableRecords);
        }

        [Given("I take screenshot of Location details")]
        public void GivenITakeScreenshotOfLocationDetails()
        {
            AllureLogger.LogStep("I take screenshot of Location details",
                pom.TakeScreenshotOfLocationDetails);
        }






        // View Location Drill down from an Asset Record Step Definitions




        [Given("I Open Drilldown from Detail Menu of Locations field")]
        public void GivenIOpenDrilldownFromDetailMenuOfLocationsField()
        {
            AllureLogger.LogStep("Detail Menu Of Asset Locations Field",
                pom.DetailMenuOfAssetLocationsField);
            AllureLogger.LogStep("I Select Drilldown",
                pom.SelectLocationsDrilldown);
        }

        [Given("I press Show Path to Top button")]
        public void GivenIPressShowPathToTopButton()
        {
            AllureLogger.LogStep("I press Show Path to Top button",
                 pom.PressShowPathToTopButton);
        }

        [Given("I take screenshot of Asset Location Drilldown table records")]
        public void GivenITakeScreenshotOfAssetLocationDrilldownTableRecords()
        {
            AllureLogger.LogStep("I take screenshot of Location details",
                pom.TakeScreenshotOfAssetLocationDrilldownTableRecords);
        }

        [Given("I take screenshot of Asset Location Drilldown Path to Top table records")]
        public void GivenITakeScreenshotOfAssetLocationDrilldownPathToTopTableRecords()
        {
            AllureLogger.LogStep("I take screenshot of Asset Location Drilldown Path to Top table records",
                pom.TakeScreenshotOfAssetLocationDrilldownPathToTopTableRecords);
        }

        [Given("I press dialog Cancel button")]
        public void GivenIPressDialogCancelButton()
        {
            AllureLogger.LogStep("I press dialog Cancel button",
                pom.PressDialogCancelButton);
        }




        // Update a Location's parent Step Definitions




        [Given("I select action View\\/Modify Parents")]
        public void GivenISelectActionViewModifyParents()
        {
            AllureLogger.LogStep("I select action",
                pom.SelectAction);
            AllureLogger.LogStep("I select View Modify Parents",
              pom.ViewModifyParents);
        }

        [Given("I choose Select Value from Detail Menu of New Parent field")]
        public void GivenIChooseSelectValueFromDetailMenuOfNewParentField()
        {
            AllureLogger.LogStep("Detail Menu Of New Parent Field",
                pom.DetailMenuOfNewParentField);
            AllureLogger.LogStep("Select Value Option New Parent field",
                pom.SelectValueOptionNewParent);
        }

        [Given("I filter table New Parent Location:")]
        public void GivenIFilterTableNewParentLocation(Table table)
        {
            string Location = table.Rows[0]["Location"];
            pom.FilterTableNewParentLocation(Location);
        }

        [Given("I select no. {int} record from New Parent Location table records")]
        public void GivenISelectNo_RecordFromNewParentLocationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from New Parent Location table records",
             () => pom.SelectNoRecordFromNewParentLocationTableRecords(recordNumber));
        }

        [Given("I press dialog OK button of View\\/Modify Parents")]
        public void GivenIPressDialogOKButtonOfViewModifyParents()
        {
            AllureLogger.LogStep("I press Ok dialog button of  View/Modify Parents",
                pom.PressDialogOKButtonOfViewModifyParents);
        }

        [Given("I verify New Parent Location")]
        public void GivenIVerifyNewParentLocation()
        {
            AllureLogger.LogStep("I verify New Parent Location",
            pom.VerifyNewParentLocation);
        }

        [Given("I take screenshot of Create a Location Scenario")]
        public void GivenITakeScreenshotOfCreateALocationScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Location Scenario",
                pom.TakeScreenshotOfCreateALocationScenario);
        }


        [Given("I take screenshot of New Parent Location Test Scenario")]
        public void GivenITakeScreenshotOfNewParentLocationTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of New Parent Location Test Scenario",
               pom.TakeScreenshotOfNewParentLocationTestScenario);
        }

        [Given("I take screenshot of Delete New Parent Location Test Scenario")]
        public void GivenITakeScreenshotOfDeleteNewParentLocationTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete New Parent Location Test Scenario",
               pom.TakeScreenshotOfDeleteNewParentLocationTestScenario);
        }





        // Location Decommission Step Definitions



        [Given("I select action change status")]
        public void GivenISelectActionChangeStatus()
        {
            AllureLogger.LogStep("I select action",
                pom.SelectAction);
            AllureLogger.LogStep("I select change statust",
              pom.ChangeStatus);
        }

        [Given("I select Decommission from dropdown of Change Status")]
        public void GivenISelectDecommissionFromDropdownOfChangeStatus()
        {
            AllureLogger.LogStep("I select dropdown menu option",
              pom.DropDownmenuOption);
            AllureLogger.LogStep("I select DECOMMISSIONED status",
              pom.SelectDecommissionedStatus);
        }

        [Given("I set field Memo to test")]
        public void GivenISetFieldMemoToTest()
        {
            AllureLogger.LogStep("I set field Memo to test",
              pom.SetFieldMemoToTest);
        }

        [Given("I verify Location status has DECOMMISSIONED")]
        public void GivenIVerifyLocationStatusHasDECOMMISSIONED()
        {
            AllureLogger.LogStep("I verify Location status has DECOMMISSIONED",
             pom.VerifyLocationStatusHasDECOMMISSIONED);
        }

        [Given("I take screenshot of Location Decommission Test Scenario")]
        public void GivenITakeScreenshotOfLocationDecommissionTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Location Decommission Test Scenario",
                pom.TakeScreenshotOfLocationDecommissionTestScenario);
        }

        [Given("I take screenshot of Delete Location Decommission  Test Scenario")]
        public void GivenITakeScreenshotOfDeleteLocationDecommissionTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Location Decommission Test Scenario",
                 pom.TakeScreenshotOfDeleteLocationDecommissionTestScenario);
        }




        // Asset Decommission Step Definitions




        [Given("I verify Asset status has DECOMMISSIONED")]
        public void GivenIVerifyAssetStatusHasDECOMMISSIONED()
        {
            AllureLogger.LogStep("I verify Asset status has DECOMMISSIONED",
            pom.VerifyAssetStatusHasDECOMMISSIONED);
        }


        [Given("I take screenshot of Create an Asset Scenario")]
        public void GivenITakeScreenshotOfCreateAnAssetScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create an Asset Scenario",
                 pom.TakeScreenshotOfCreateAnAssetScenario);
        }


        [Given("I take screenshot of Asset Decommission Test Scenario")]
        public void GivenITakeScreenshotOfAssetDecommissionTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Asset Decommission Test Scenario",
                 pom.TakeScreenshotOfAssetDecommissionTestScenario);
        }

        [Given("I take screenshot of Delete Asset Decommission Test Scenario")]
        public void GivenITakeScreenshotOfDeleteAssetDecommissionTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Asset Decommission Test Scenario",
                 pom.TakeScreenshotOfDeleteAssetDecommissionTestScenario);
        }




        // Create a Characteristic Meter Step Definitions



        [Given("I open application Meters")]
        public void GivenIOpenApplicationMeters()
        {
            AllureLogger.LogStep("Open [Go To] menu",
                pom.OpenGoToMenu);
            AllureLogger.LogStep("Open Assets Menu",
                pom.AssetMenuButton);
            AllureLogger.LogStep("Launch Meters Application",
                pom.MetersApplication);
        }

        [Given("I enter following Meter details:")]
        public void GivenIEnterFollowingMeterDetails(Table table)
        {
            string Meter = table.Rows[0]["Meter"];
            string Description = table.Rows[0]["Description"];
            pom.EnterFollowingMeterDetails(Meter, Description);
        }

        [Given("I open Select Value lookup of Meter Type field")]
        public void GivenIOpenSelectValueLookupOfMeterTypeField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Meter Type field",
               pom.OpenSelectValueLookupOfMeterTypeField);
        }

        [Given("I filter table Meter Type:")]
        public void GivenIFilterTableMeterType(Table table)
        {
            string MeterType = table.Rows[0]["Meter Type"];
            pom.FilterTableMeterType(MeterType);
        }

        [Given("I select no. {int} record from Meter Type table records")]
        public void GivenISelectNo_RecordFromMeterTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Meter Type table records",
              () => pom.SelectNoRecordFromMeterTypeTableRecords(recordNumber));
        }

        [Given("I open Select Value lookup of Domain field")]
        public void GivenIOpenSelectValueLookupOfDomainField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Domain field",
               pom.OpenSelectValueLookupOfDomainField);
        }

        [Given("I filter table Domain:")]
        public void GivenIFilterTableDomain(Table table)
        {
            string Domain = table.Rows[0]["Domain"];
            pom.FilterTableDomain(Domain);
        }

        [Given("I select no. {int} record from Domain table records")]
        public void GivenISelectNo_RecordFromDomainTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Domain table records",
              () => pom.SelectNoRecordFromDomainTableRecords(recordNumber));
        }

        [Given("I take screenshot of Create a Characteristic Meter test Scenario")]
        public void GivenITakeScreenshotOfCreateACharacteristicMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Characteristic Meter test Scenario",
                 pom.TakeScreenshotOfCreateACharacteristicMeterTestScenario);
        }




        // Delete Characteristic Meter Step Definitions



        [Given("I filter Meters:")]
        public void GivenIFilterMeters(Table table)
        {
            string Meter = table.Rows[0]["Meter"];
            string Description = table.Rows[0]["Description"];
            pom.FilterMeters(Meter, Description);
        }

        [Given("I select no. {int} record from Meters table records")]
        public void GivenISelectNo_RecordFromMetersTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Meters table records",
            () => pom.SelectNoRecordFromMetersTableRecords(recordNumber));
        }

        [Given("I select action Delete Meters")]
        public void GivenISelectActionDeleteMeters()
        {
            AllureLogger.LogStep("I select action",
                pom.SelectAction);
            AllureLogger.LogStep("I select Delete Meters",
              pom.DeleteMeters);
        }

        [Given("I verify Meters table has no records")]
        public void GivenIVerifyMetersTableHasNoRecords()
        {
            AllureLogger.LogStep("I verify Meters table has no records",
               pom.VerifyMetersTableHasNoRecords);
        }

        [Given("I take screenshot of Delete Characteristic Meter Test Scenario")]
        public void GivenITakeScreenshotOfDeleteCharacteristicMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Characteristic Meter Test Scenario",
                pom.TakeScreenshotOfDeleteCharacteristicMeterTestScenario);
        }




        // Create a Continuous Meter Step Definitions


        [Given("I open Select Value lookup of Reading Type field")]
        public void GivenIOpenSelectValueLookupOfReadingTypeField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Reading Type field",
                pom.OpenSelectValueLookupOfReadingTypeField);
        }

        [Given("I filter table Reading Type:")]
        public void GivenIFilterTableReadingType(Table table)
        {
            string ReadingType = table.Rows[0]["Reading Type"];
            pom.FilterTableReadingType(ReadingType);
        }

        [Given("I select no. {int} record from Reading Type table records")]
        public void GivenISelectNo_RecordFromReadingTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Reading Type table records",
              () => pom.SelectNoRecordFromReadingTypeTableRecords(recordNumber));
        }

        [Given("I open Select Value lookup of Unit of Measure field")]
        public void GivenIOpenSelectValueLookupOfUnitOfMeasureField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Unit of Measure field",
                pom.OpenSelectValueLookupOfUnitOfMeasureField);
        }

        [Given("I filter table Unit of Measure:")]
        public void GivenIFilterTableUnitOfMeasure(Table table)
        {
            string UnitofMeasure = table.Rows[0]["Unit of Measure"];
            pom.FilterTableUnitOfMeasure(UnitofMeasure);
        }


        [Given("I select no. {int} record from Unit of Measure table records")]
        public void GivenISelectNo_RecordFromUnitOfMeasureTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Unit of Measure table records",
              () => pom.SelectNoRecordFromUnitOfMeasureTableRecords(recordNumber));
        }


        [Given("I take screenshot of Create a Continuous Meter test Scenario")]
        public void GivenITakeScreenshotOfCreateAContinuousMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Continuous Meter Test Scenario",
                pom.TakeScreenshotOfCreateAContinuousMeterTestScenario);
        }


        [Given("I take screenshot of Delete Continuous Meter Test Scenario")]
        public void GivenITakeScreenshotOfDeleteContinuousMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Continuous Meter Test Scenario",
                pom.TakeScreenshotOfDeleteContinuousMeterTestScenario);
        }



        // Create a Gauge Meter Step Definitions


        [Given("I take screenshot of Create a Gauge Meter test Scenario")]
        public void GivenITakeScreenshotOfCreateAGaugeMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Gauge Meter test Scenario",
                pom.TakeScreenshotOfCreateAGaugeMeterTestScenario);
        }

        [Given("I take screenshot of Delete Gauge Meter Test Scenario")]
        public void GivenITakeScreenshotOfDeleteGaugeMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Gauge Meter Test Scenario",
                pom.TakeScreenshotOfDeleteGaugeMeterTestScenario);
        }





        // Create a Gauge CMP Step Definitions


        [Given("I open application Condition Monitoring")]
        public void GivenIOpenApplicationConditionMonitoring()
        {
            AllureLogger.LogStep("Open [Go To] menu",
                pom.OpenGoToMenu);
            AllureLogger.LogStep("Open Assets Menu",
                pom.AssetMenuButton);
            AllureLogger.LogStep("Launch Condition Monitoring Application",
                pom.ConditionMonitoringApplication);
        }

        [Given("I enter following Condition Monitoring details:")]
        public void GivenIEnterFollowingConditionMonitoringDetails(Table table)
        {
            string Description = table.Rows[0]["Description"];
            pom.EnterFollowingConditionMonitoringDetails(Description);
        }

        [Given("I choose Select Value from Detail Menu of Condition Monitoring Asset field")]
        public void GivenIChooseSelectValueFromDetailMenuOfConditionMonitoringAssetField()
        {
            AllureLogger.LogStep("Detail Menu Of Condition Monitoring Asset Field",
               pom.DetailMenuOfConditionMonitoringAssetField);
            AllureLogger.LogStep("Select Value Option Condition Monitoring Asset",
                pom.SelectValueOptionConditionMonitoringAsset);
        }

        [Given("I filter table Condition Monitoring Asset:")]
        public void GivenIFilterTableConditionMonitoringAsset(Table table)
        {
            string Asset = table.Rows[0]["Asset"];
            pom.FilterTableConditionMonitoringAsset(Asset);
        }

        [Given("I select no. {int} record from Condition Monitoring Asset table records")]
        public void GivenISelectNo_RecordFromConditionMonitoringAssetTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Condition Monitoring Asset table records",
             () => pom.SelectNoRecordFromConditionMonitoringAssetTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Condition Monitoring Meter field")]
        public void GivenIChooseSelectValueFromDetailMenuOfConditionMonitoringMeterField()
        {
            AllureLogger.LogStep("Detail Menu Of Condition Monitoring Meter Field",
               pom.DetailMenuOfConditionMonitoringMeterField);
            AllureLogger.LogStep("Select Value Option Condition Monitoring Meter",
                pom.SelectValueOptionConditionMonitoringMeter);
        }

        [Given("I filter table Condition Monitoring Meter Type:")]
        public void GivenIFilterTableConditionMonitoringMeterType(Table table)
        {
            string MeterType = table.Rows[0]["Meter Type"];
            pom.FilterTableConditionMonitoringMeterType(MeterType);
                       
        }

        [Given("I select no. {int} record from Condition Monitoring Meter Type table records")]
        public void GivenISelectNo_RecordFromConditionMonitoringMeterTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Condition Monitoring Meter Type table records",
            () => pom.SelectNoRecordFromConditionMonitoringMeterTypeTableRecords(recordNumber));
        }

        [Given("I enter following Condition Monitoring data:")]
        public void GivenIEnterFollowingConditionMonitoringData(Table table)
        {
            string UpperWarningLimit = table.Rows[0]["Upper Warning Limit"];
            string UpperActionLimit = table.Rows[0]["Upper Action Limit"];
            string LowerWarningLimit = table.Rows[0]["Lower Warning Limit"];
            string LowerActionLimit = table.Rows[0]["Lower Action Limit"];
            pom.EnterFollowingConditionMonitoringData(UpperWarningLimit, UpperActionLimit, LowerWarningLimit, LowerActionLimit);
        }

        [Given("I choose Select Value from Detail Menu of Upper Limit PM field")]
        public void GivenIChooseSelectValueFromDetailMenuOfUpperLimitPMField()
        {
            AllureLogger.LogStep("Detail Menu Of Upper Limit PM Field",
               pom.DetailMenuOfUpperLimitPMField);
            AllureLogger.LogStep("Select Value Option Upper Limit PM",
                pom.SelectValueOptionUpperLimitPM);
        }

        [Given("I select no. {int} record from Upper Limit PM table records")]
        public void GivenISelectNo_RecordFromUpperLimitPMTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Upper Limit PM table records",
            () => pom.SelectNoRecordFromUpperLimitPMTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Lower Limit PM field")]
        public void GivenIChooseSelectValueFromDetailMenuOfLowerLimitPMField()
        {
            AllureLogger.LogStep("Detail Menu Of Lower Limit PM Field",
               pom.DetailMenuOfLowerLimitPMField);
            AllureLogger.LogStep("Select Value Option Lower Limit PM",
                pom.SelectValueOptionLowerLimitPM);
        }

        [Given("I select no. {int} record from Lower Limit PM table records")]
        public void GivenISelectNo_RecordFromLowerLimitPMTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Lower Limit PM table records",
            () => pom.SelectNoRecordFromLowerLimitPMTableRecords(recordNumber));
        }

        [Given("I verify Measure Point values")]
        public void GivenIVerifyMeasurePointValues()
        {
            AllureLogger.LogStep("I verify Measure Point values",
              pom.VerifyMeasurePointValues);
        }


        [Given("I take screenshot of Create a Gauge CMP test Scenario")]
        public void GivenITakeScreenshotOfCreateAGaugeCMPTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Gauge CMP test Scenario",
                pom.TakeScreenshotOfCreateAGaugeCMPTestScenario);
        }




        // Delete Gauge CMP Step Definitions



        [Given("I filter Condition Monitoring:")]
        public void GivenIFilterConditionMonitoring(Table table)
        {
            string Description = table.Rows[0]["Description"];
            pom.FilterConditionMonitoring(Description);
        }

        [Given("I select no. {int} record from Condition Monitoring table records")]
        public void GivenISelectNo_RecordFromConditionMonitoringTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Condition Monitoring table records",
            () => pom.SelectNoRecordFromConditionMonitoringTableRecords(recordNumber));
        }

        [Given("I select action Delete Measure Point")]
        public void GivenISelectActionDeleteMeasurePoint()
        {
            AllureLogger.LogStep("I select action",
                 pom.SelectAction);
            AllureLogger.LogStep("I select Delete Measure Point",
              pom.DeleteMeasurePoint);
        }

        [Given("I verify Measure Point table has no records")]
        public void GivenIVerifyMeasurePointTableHasNoRecords()
        {
            AllureLogger.LogStep("I verify Measure Point table has no records",
              pom.VerifyMeasurePointTableHasNoRecords);
        }

        [Given("I take screenshot of Delete Gauge CMP Meter Test Scenario")]
        public void GivenITakeScreenshotOfDeleteGaugeCMPMeterTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Gauge CMP Meter Test Scenario",
                pom.TakeScreenshotOfDeleteGaugeCMPMeterTestScenario);
        }




        // Create a Characteristic CMP Step Definitions



        [Given("I enter following Measure Point details:")]
        public void GivenIEnterFollowingMeasurePointDetails(Table table)
        {
            string Point = table.Rows[0]["Point"];
            string Description = table.Rows[0]["Description"];
            pom.EnterFollowingMeasurePointDetails(Point, Description);
        }

        [Given("I select New Row under Characteristic Action Values section")]
        public void GivenISelectNewRowUnderCharacteristicActionValuesSection()
        {
            AllureLogger.LogStep("I select New Row under Characteristic Action Values section",
              pom.SelectNewRowUnderCharacteristicActionValuesSection);
        }

        [Given("I open Select Value lookup of Value field")]
        public void GivenIOpenSelectValueLookupOfValueField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Value field",
               pom.OpenSelectValueLookupOfValueField);
        }

        [Given("I select no. {int} record from Value table records")]
        public void GivenISelectNo_RecordFromValueTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Value table records",
           () => pom.SelectNoRecordFromValueTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Characteristic Action Values Job Plan field")]
        public void GivenIChooseSelectValueFromDetailMenuOfCharacteristicActionValuesJobPlanField()
        {
            AllureLogger.LogStep("Detail Menu Of Job Plan Field",
                pom.DetailMenuOfJobPlanField);
            AllureLogger.LogStep("Select Value Option Job Plan",
                pom.SelectValueOptionJobPlan);
        }

        [Given("I select no. {int} record from Characteristic Action Values Job Plan table records")]
        public void GivenISelectNo_RecordFromCharacteristicActionValuesJobPlanTableRecords(int recordNumber)
        {
             AllureLogger.LogStep($"I select no.{recordNumber} record from Characteristic Action Values Job Plan table records",
             () => pom.SelectNoRecordFromCharacteristicActionValuesJobPlanTableRecords(recordNumber));
        }

        [Given("I open Details Menu lookup of Work Order Template field")]
        public void GivenIOpenDetailsMenuLookupOfWorkOrderTemplateField()
        {
             AllureLogger.LogStep("I open Details Menu lookup of Work Order Template field",
             pom.OpenDetailsMenuLookupOfWorkOrderTemplateField);
        }

        [Given("I select no. {int} record from Characteristic Action Values Work Order Template table records")]
        public void GivenISelectNo_RecordFromCharacteristicActionValuesWorkOrderTemplateTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Characteristic Action Values Work Order Template table records",
             () => pom.SelectNoRecordFromCharacteristicActionValuesWorkOrderTemplateTableRecords(recordNumber));
        }

        [Given("I verify Point values")]
        public void GivenIVerifyPointValues()
        {
            AllureLogger.LogStep("I verify Point values",
            pom.VerifyPointValues);
        }

        [Given("I verify Meter Type")]
        public void GivenIVerifyMeterType()
        {
            AllureLogger.LogStep("I verify Meter Type",
           pom.VerifyMeterType);
        }

        [Given("I verify Characteristic Action Values")]
        public void GivenIVerifyCharacteristicActionValues()
        {
            AllureLogger.LogStep("I verify Characteristic Action Values",
            pom.VerifyCharacteristicActionValues);
        }

        [Given("I take screenshot of Create a Characteristic CMP test Scenario")]
        public void GivenITakeScreenshotOfCreateACharacteristicCMPTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Characteristic CMP test Scenario",
            pom.TakeScreenshotOfCreateACharacteristicCMPTestScenario);
        }






        // Delete Characteristic CMP Step Definitions



        [Given("I filter Measure Point details:")]
        public void GivenIFilterMeasurePointDetails(Table table)
        {
            string Point = table.Rows[0]["Point"];
            string Description = table.Rows[0]["Description"];
            pom.FilterMeasurePointDetails(Point, Description);
        }

        [Given("I select no. {int} record from Measure Point table records")]
        public void GivenISelectNo_RecordFromMeasurePointTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Measure Point table records",
            () => pom.SelectNoRecordFromMeasurePointTableRecords(recordNumber));
        }
                       

        [Given("I take screenshot of Delete Characteristic CMP Test Scenario")]
        public void GivenITakeScreenshotOfDeleteCharacteristicCMPTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Characteristic CMP Test Scenario",
            pom.TakeScreenshotOfDeleteCharacteristicCMPTestScenario);
        }




        // Enter Readings directly to a CMP Step Definitions

        [Given("I select New Row under Characteristic Action Values section")]
        public void GivenISelectNewRowUnderCharacteristicActionValuesSection()
        {
            AllureLogger.LogStep("I select New Row under Characteristic Action Values section",
              pom.SelectNewRowUnderCharacteristicActionValuesSection);
        }

        [Given("I open Select Value lookup of Value field")]
        public void GivenIOpenSelectValueLookupOfValueField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Value field",
               pom.OpenSelectValueLookupOfValueField);
        }

        [Given("I select no. {int} record from Value table records")]
        public void GivenISelectNo_RecordFromValueTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Value table records",
           () => pom.SelectNoRecordFromValueTableRecords(recordNumber));
        }

        [Given("I choose Select Value from Detail Menu of Characteristic Action Values Job Plan field")]
        public void GivenIChooseSelectValueFromDetailMenuOfCharacteristicActionValuesJobPlanField()
        {
            AllureLogger.LogStep("Detail Menu Of Job Plan Field",
                pom.DetailMenuOfJobPlanField);
            AllureLogger.LogStep("Select Value Option Job Plan",
                pom.SelectValueOptionJobPlan);
        }

        [Given("I select no. {int} record from Characteristic Action Values Job Plan table records")]
        public void GivenISelectNo_RecordFromCharacteristicActionValuesJobPlanTableRecords(int recordNumber)
        {
             AllureLogger.LogStep($"I select no.{recordNumber} record from Characteristic Action Values Job Plan table records",
             () => pom.SelectNoRecordFromCharacteristicActionValuesJobPlanTableRecords(recordNumber));
        }

        [Given("I open Details Menu lookup of Work Order Template field")]
        public void GivenIOpenDetailsMenuLookupOfWorkOrderTemplateField()
        {
             AllureLogger.LogStep("I open Details Menu lookup of Work Order Template field",
             pom.OpenDetailsMenuLookupOfWorkOrderTemplateField);
        }

        [Given("I select no. {int} record from Characteristic Action Values Work Order Template table records")]
        public void GivenISelectNo_RecordFromCharacteristicActionValuesWorkOrderTemplateTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Characteristic Action Values Work Order Template table records",
             () => pom.SelectNoRecordFromCharacteristicActionValuesWorkOrderTemplateTableRecords(recordNumber));
        }

        [Given("I verify Point values")]
        public void GivenIVerifyPointValues()
        {
            AllureLogger.LogStep("I verify Point values",
            pom.VerifyPointValues);
        }

        [Given("I verify Meter Type")]
        public void GivenIVerifyMeterType()
        {
            AllureLogger.LogStep("I verify Meter Type",
           pom.VerifyMeterType);
        }

        [Given("I verify Characteristic Action Values")]
        public void GivenIVerifyCharacteristicActionValues()
        {
            AllureLogger.LogStep("I verify Characteristic Action Values",
            pom.VerifyCharacteristicActionValues);
        }

        [Given("I take screenshot of Create a Characteristic CMP test Scenario")]
        public void GivenITakeScreenshotOfCreateACharacteristicCMPTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Create a Characteristic CMP test Scenario",
            pom.TakeScreenshotOfCreateACharacteristicCMPTestScenario);
        }






        // Delete Characteristic CMP Step Definitions



        [Given("I filter Measure Point details:")]
        public void GivenIFilterMeasurePointDetails(Table table)
        {
            string Point = table.Rows[0]["Point"];
            string Description = table.Rows[0]["Description"];
            pom.FilterMeasurePointDetails(Point, Description);
        }

        [Given("I select no. {int} record from Measure Point table records")]
        public void GivenISelectNo_RecordFromMeasurePointTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Measure Point table records",
            () => pom.SelectNoRecordFromMeasurePointTableRecords(recordNumber));
        }
                       

        [Given("I take screenshot of Delete Characteristic CMP Test Scenario")]
        public void GivenITakeScreenshotOfDeleteCharacteristicCMPTestScenario()
        {
            AllureLogger.LogStep("I take screenshot of Delete Characteristic CMP Test Scenario",
            pom.TakeScreenshotOfDeleteCharacteristicCMPTestScenario);
        }


        [Given("I take screenshot of Create a Characteristic CMP test Scenario one")]
        public void GivenITakeScreenshotOfCreateACharacteristicCMPTestScenarioOne()
        {
            AllureLogger.LogStep("I take screenshot of Create a Characteristic CMP test Scenario one",
            pom.TakeScreenshotOfCreateACharacteristicCMPTestScenarioOne);
        }

        [Given("I select New Row under Measurements section")]
        public void GivenISelectNewRowUnderMeasurementsSection()
        {
            AllureLogger.LogStep("I select New Row under Measurements section",
              pom.SelectNewRowUnderMeasurementsSection);
        }

        [Given("I open Select Value lookup of Observation field")]
        public void GivenIOpenSelectValueLookupOfObservationField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Observation field",
            pom.OpenSelectValueLookupOfObservationField);
        }

        [Given("I select no. {int} record from Observation table records")]
        public void GivenISelectNo_RecordFromObservationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I select no.{recordNumber} record from Observation table records",
            () => pom.SelectNoRecordFromObservationTableRecords(recordNumber));
        }

        [Given("I verify Readings")]
        public void GivenIVerifyReadings()
        {
            AllureLogger.LogStep("I verify Readings",
            pom.VerifyReadings);
        }

        [Given("I verify Measurement Date")]
        public void GivenIVerifyMeasurementDate()
        {
            AllureLogger.LogStep("I verify Measurement Date",
           pom.VerifyMeasurementDate);
        }

        [Given("I take screenshot of Enter Readings directly to a CMP test Scenario two")]
        public void GivenITakeScreenshotOfEnterReadingsDirectlyToACMPTestScenarioTwo()
        {
            AllureLogger.LogStep("I take screenshot of Enter Readings directly to a CMP test Scenario two",
            pom.TakeScreenshotOfEnterReadingsDirectlyToACMPTestScenarioTwo);
        }

        [Given("I take screenshot of Enter Readings directly to a CMP test Scenario three")]
        public void GivenITakeScreenshotOfEnterReadingsDirectlyToACMPTestScenarioThree()
        {
            AllureLogger.LogStep("I take screenshot of Enter Readings directly to a CMP test Scenario three",
            pom.TakeScreenshotOfEnterReadingsDirectlyToACMPTestScenarioThree);
        }





        // View and Manage Downtime against an Asset Step Definitions




        [Given("I take screenshot of Create an Asset Test Scenario one")]
        public void GivenITakeScreenshotOfCreateAnAssetTestScenarioOne()
        {
            AllureLogger.LogStep("I take screenshot of Create an Asset Test Scenario one",
            pom.TakeScreenshotOfCreateAnAssetTestScenarioOne);
        }

        [Given("I select action Report Downtime")]
        public void GivenISelectActionReportDowntime()
        {
            AllureLogger.LogStep("I select action",
                 pom.SelectAction);
            AllureLogger.LogStep("I select Report Downtime",
              pom.ReportDowntime);
        }

        [Given("I press OK dialog button of Report Downtime")]
        public void GivenIPressOKDialogButtonOfReportDowntime()
        {
            AllureLogger.LogStep("I press OK dialog button of Report Downtime",
              pom.PressOKDialogButtonOfReportDowntime);
        }

        [Given("I select action Manage Downtime History")]
        public void GivenISelectActionManageDowntimeHistory()
        {
            AllureLogger.LogStep("I select action",
                 pom.SelectAction);
            AllureLogger.LogStep("I select Manage Downtime History",
              pom.ManageDowntimeHistory);
        }

        [Given("I select View Details of Manage Downtime History")]
        public void GivenISelectViewDetailsOfManageDowntimeHistory()
        {
            AllureLogger.LogStep("I select View Details of Manage Downtime History",
             pom.SelectViewDetailsOfManageDowntimeHistory);
        }
        
        [Given("I set Start Date to tomorrow's date")]
        public void GivenISetStartDateToTomorrowsDate()
        {
            AllureLogger.LogStep("I set Start Date to tomorrow's date",
             pom.SetStartDateToTomorrowsDate);
        }

        [Given("I take screenshot of Manage Downtime History Test Scenario two")]
        public void GivenITakeScreenshotOfManageDowntimeHistoryTestScenarioTwo()
        {
            AllureLogger.LogStep("I take screenshot of Manage Downtime History Test Scenario two",
            pom.TakeScreenshotOfManageDowntimeHistoryTestScenarioTwo);
        }
               

        [Given("I press OK dialog button of Manage Downtime History")]
        public void GivenIPressOKDialogButtonOfManageDowntimeHistory()
        {
            AllureLogger.LogStep("I press OK dialog button of Manage Downtime History",
              pom.PressOKDialogButtonOfManageDowntimeHistory);
        }


        [Given("I take screenshot of Manage Downtime History Test Scenario three")]
        public void GivenITakeScreenshotOfManageDowntimeHistoryTestScenarioThree()
        {
            AllureLogger.LogStep("I take screenshot of Manage Downtime History Test Scenario three",
            pom.TakeScreenshotOfManageDowntimeHistoryTestScenarioThree);
        }




        // Update a Location Step Definitions



        [Given("I take screenshot of Update a Location Test Scenario One")]
        public void GivenITakeScreenshotOfUpdateALocationTestScenarioOne()
        {
            AllureLogger.LogStep("I take screenshot of Update a Location Test Scenario One",
            pom.TakeScreenshotOfUpdateALocationTestScenarioOne);
        }

        [Given("I verify Location Type has been updated successfully")]
        public void GivenIVerifyLocationTypeHasBeenUpdatedSuccessfully()
        {
            AllureLogger.LogStep("I verify Location Type has been updated successfully",
          pom.VerifyLocationTypeHasBeenUpdatedSuccessfully);
        }


        [Given("I take screenshot of Update a Location Test Scenario two")]
        public void GivenITakeScreenshotOfUpdateALocationTestScenarioTwo()
        {
            AllureLogger.LogStep("I take screenshot of Update a Location Test Scenario Two",
            pom.TakeScreenshotOfUpdateALocationTestScenarioTwo);
        }

        [Given("I take screenshot of Update a Location Test Scenario three")]
        public void GivenITakeScreenshotOfUpdateALocationTestScenarioThree()
        {
            AllureLogger.LogStep("I take screenshot of Update a Location Test Scenario Three",
            pom.TakeScreenshotOfUpdateALocationTestScenarioThree);
        }









    }
}