using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2010.Excel;
using GTR_AUTOMATED.Pages;
using GTR_AUTOMATED.Utilities;
using GTR_Automated_Tests.Pages;
using OpenQA.Selenium;
using Reqnroll;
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








    }
}