using GTR_AUTOMATED.Utilities;
using GTR_Automated_Tests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System.Diagnostics.Metrics;
using System.Reflection;

namespace GTR_AUTOMATED.Pages
{
    [Binding]
    public sealed class ALMPOM
    {

        private readonly IWebDriver driver;
        public ALMPOM(IWebDriver drv) => driver = drv;



        // Create Asset from Asset Template POM Step Definitions


        public void OpenGoToMenu() =>
        AllureLogger.LogStep("Open [Go To] menu", () =>
            SafeActions.Click(driver, By.Id("titlebar-tb_gotoButton"),
                              "Go To button"));

        public void AssetMenuButton() =>
        AllureLogger.LogStep("Open Assets Menu", () =>
           SafeActions.Click(driver, By.Id("menu0_ASSET_MODULE_a_tnode"),
                      "Open Assets Menu"));

        public void AssetApplication() =>
        AllureLogger.LogStep("Launch Assets Template Application", () =>
           SafeActions.Click(driver, By.Id("menu0_ASSET_MODULE_sub_changeapp_PLUSCTMPLT_a_tnode"),
                      "Launch Assets Template Application"));


        public void EnterFollowingAssetData(string assetTemplate, string description, string assetDescription) =>

       AllureLogger.LogStep($"I filter PM table with Asset Template = '{assetTemplate}', Description = '{description}', Asset Description = '{assetDescription}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           // Adjust column indices as per actual table structure:
           // Example assumptions:
           // Description = column 1 → C:1
           // Status = column 3 → C:3
           // Parent = column 4 → C:4

           By assetTemplateLocator = By.CssSelector("#mc538bafa-tb");
           By descriptionLocator = By.CssSelector("#mc538bafa-tb2");
           By assetDescriptionLocator = By.CssSelector("#m4859c381-tb");
                     

           IWebElement assetTemplateFilter = wait.Until(SeleniumWaits.ElementToBeClickable(assetTemplateLocator));
           assetTemplateFilter.Click();
           assetTemplateFilter.Clear();
           assetTemplateFilter.SendKeys(assetTemplate);

           IWebElement descriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(descriptionLocator));
           descriptionFilter.Click();
           descriptionFilter.Clear();
           descriptionFilter.SendKeys(description);

           IWebElement assetDescriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(assetDescriptionLocator));
           assetDescriptionFilter.Click();
           assetDescriptionFilter.Clear();
           assetDescriptionFilter.SendKeys(assetDescription);
           

       });


        public void OpenSelectValueLookupOfAssetTypeField() =>
       AllureLogger.LogStep("I open Select Value lookup of Asset Type field", () =>

          SafeActions.Click(driver,
              By.CssSelector("#m4f340798-img"),
              "I open Select Value lookup of Asset Type field"));


          public void FilterTableAssetType(string AssetType) =>
       AllureLogger.LogStep($"filter table Asset Type = '{AssetType}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            
           By AssetTypeFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           

           IWebElement AssetTypeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(AssetTypeFilterLocator));
           AssetTypeFilter.Click();
           AssetTypeFilter.Clear();
           AssetTypeFilter.SendKeys(AssetType);
           AssetTypeFilter.SendKeys(Keys.Enter);


       });


        public void SelectNoRecordFromAssetTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Asset Type Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Asset Type Table Records");
            });

        }


        public void DetailMenuOfManufacturerField() =>
        AllureLogger.LogStep("Detail Menu Of Manufacturer Field", () =>
            SafeActions.Click(driver, By.CssSelector("#m3833370e-img"),
                              "Detail Menu Of Manufacturer Field"));

        public void SelectValueOption() =>
           AllureLogger.LogStep("Select Value Option", () =>
               SafeActions.Click(driver, By.Id("NORMAL_normal0_a_tnode"),
                                 "Select Value Option"));


         public void FilterTableManufacturer(string Company) =>
       AllureLogger.LogStep($"filter table Company = '{Company}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            
           By CompanyFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           

           IWebElement CompanyFilter = wait.Until(SeleniumWaits.ElementToBeClickable(CompanyFilterLocator));
           CompanyFilter.Click();
           CompanyFilter.Clear();
           CompanyFilter.SendKeys(Company);
           CompanyFilter.SendKeys(Keys.Enter);

       });


        public void SelectNoFromManufacturerTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Manufacturer Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Manufacturer Table Records");
            });

        }


        public void DetailMenuOfVendorField() =>
       AllureLogger.LogStep("Detail Menu Of Vendor Field", () =>
           SafeActions.Click(driver, By.CssSelector("#md63d5622-img"),
                             "Detail Menu Of Vendor Field"));

        public void SelectValueOptionVendor() =>
           AllureLogger.LogStep("Select Value Option Vendor", () =>
               SafeActions.Click(driver, By.Id("NORMAL_normal0_a_tnode"),
                                 "Select Value Option Vendor"));


          public void FilterTableVendor(string Company) =>
       AllureLogger.LogStep($"filter table Vendor = '{Company}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            
           By CompanyFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           

           IWebElement CompanyFilter = wait.Until(SeleniumWaits.ElementToBeClickable(CompanyFilterLocator));
           CompanyFilter.Click();
           CompanyFilter.Clear();
           CompanyFilter.SendKeys(Company);
           CompanyFilter.SendKeys(Keys.Enter);

       });

        public void SelectNoRecordFromVendorTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Vendor Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Vendor Table Records");
            });

        }

         public void AddFollowingData(string PurchasePrice, string ReplacementCost, string Budgeted, string Priority) =>

       AllureLogger.LogStep($"I add following data = Purchase Price = '{PurchasePrice}', Replacement Cost = '{ReplacementCost}', Budgeted = '{Budgeted}', Priority = {Priority}", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           // Adjust column indices as per actual table structure:
           // Example assumptions:
           // Description = column 1 → C:1
           // Status = column 3 → C:3
           // Parent = column 4 → C:4

           By PurchasePriceLocator = By.CssSelector("#me1f7d87d-tb");
           By ReplacementCostLocator = By.CssSelector("#m7f934dde-tb");
           By BudgetedLocator = By.CssSelector("#m8947d48-tb");
           By PriorityLocator = By.CssSelector("#m919d2cf2-tb");


           IWebElement PurchasePriceFilter = wait.Until(SeleniumWaits.ElementToBeClickable(PurchasePriceLocator));
           PurchasePriceFilter.Click();
           PurchasePriceFilter.Clear();
           PurchasePriceFilter.SendKeys(PurchasePrice);

           IWebElement ReplacementCostFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ReplacementCostLocator));
           ReplacementCostFilter.Click();
           ReplacementCostFilter.Clear();
           ReplacementCostFilter.SendKeys(ReplacementCost);

           IWebElement BudgetedFilter = wait.Until(SeleniumWaits.ElementToBeClickable(BudgetedLocator));
           BudgetedFilter.Click();
           BudgetedFilter.Clear();
           BudgetedFilter.SendKeys(Budgeted);

           IWebElement PriorityFilter = wait.Until(SeleniumWaits.ElementToBeClickable(PriorityLocator));
           PriorityFilter.Click();
           PriorityFilter.Clear();
           PriorityFilter.SendKeys(Priority);
       });

        public void SelectAction() =>
        AllureLogger.LogStep("select action", () =>

           SafeActions.Click(driver,
               By.CssSelector("#toolbar2_tbs_1_tbcb_0_action-tb"),
               "select action"));

        public void ChangeStatusButton() =>
        AllureLogger.LogStep("I select Change status button", () =>
            SafeActions.Click(driver,

               By.Id("menu0_STATUS_OPTION_a_tnode"),
               "I select Change status button"));


        public void DropDownOption() =>
        AllureLogger.LogStep("I select dropdown option", () =>
            SafeActions.Click(driver,

               By.CssSelector("#m2aae7d62-img"),
               "I select dropdown option"));

        public void ISelectActiveStatus() =>
        AllureLogger.LogStep("I select ACTIVE status", () =>
            SafeActions.Click(driver,

               By.Id("menu0_ACTIVE_OPTION_a_tnode"),
               "I select ACTIVE status"));


         public void SelectDialogButtonOK() =>
       AllureLogger.LogStep("I select dialog button OK", () =>

          SafeActions.Click(driver,
              By.CssSelector("#m706c31eb-pb"),
              "I select dialog button OK"));


          public void VerifyAssetStatusACTIVE() =>
         AllureLogger.LogStep("I verify asset status ACTIVE", () =>
         {


             try
             {
                 // Wait 10 seconds for the page or element to load
                 Task.Delay(15000).Wait();

                 // Find the Status field element by CSS selector (update selector if needed)
                 var statusField = driver.FindElement(By.CssSelector("#m5c31eb40-tb")); // <-- Replace with actual selector

                 // Get the 'value' attribute of the element
                 string statusValue = statusField.GetAttribute("value");

                 // Validate the value is "ACTIVE"
                 if (string.IsNullOrEmpty(statusValue))
                 {
                     throw new Exception("Status field is empty or null.");
                 }

                 if (statusValue != "ACTIVE")
                 {
                     throw new Exception($"Expected status value ACTIVE but found '{statusValue}'.");
                 }

                 Console.WriteLine("Success: Status field value is ACTIVE.");
             }
             catch (NoSuchElementException ex)
             {
                 Console.WriteLine("Error: Status field not found - " + ex.Message);
                 throw;
             }
             catch (Exception ex)
             {
                 Console.WriteLine("Error: " + ex.Message);
                 throw;
             }
                                      
         });


          public void TakeScreenshotOfCreateAssetFromAssetTemplateTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SC01", () =>
        {
            try
            {
                Task.Delay(5000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SC01.png";
                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SC01_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);
                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Delete Asset Template POM Step Definitions



         public void FilterTableAssetsTemplate(string AssetsTemplate) =>
       AllureLogger.LogStep($"filter table Assets Template'{AssetsTemplate}'", () =>
       {
           By filterFieldLocator = By.CssSelector("#m6a7dfd2f_tfrow_\\[C\\:1\\]_txt-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           IWebElement filterField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldLocator));

           filterField.Click();
           filterField.Clear();
           filterField.SendKeys(AssetsTemplate);
           filterField.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromAssetsTemplateTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Assets Template Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Assets Template Table Records");
                Task.Delay(3000).Wait();
            });

        }

        public void DeleteAssetTemplate() =>
       AllureLogger.LogStep("I select Delete Asset Template", () =>
           SafeActions.Click(driver,

              By.Id("menu0_DELETE_OPTION_a_tnode"),
              "I select Delete Asset Template"));


        public void SelectDialogButtonYes() =>
       AllureLogger.LogStep("I select dialog button Yes", () =>

          SafeActions.Click(driver,
              By.XPath("//button[@ctype='pushbutton' and normalize-space()='Yes']"),
              "I select dialog button Yes"));

        public void VerifyAssetTableHasNoRecords()
        {

            AllureLogger.LogStep("I verify Asset table has no records", () =>
            {
                // Click the refresh button
                var refreshButton = By.CssSelector("#m6a7dfd2f-img5");
                SafeActions.Click(driver, refreshButton, "Clicking refresh button on table");

                // Wait for the table to reload – use a reliable condition
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.Until(d =>
                {
                    var rows = d.FindElements(By.CssSelector("#m6a7dfd2f_tbod_tempty_tcell_statictext-lb"));
                    return rows.Count == 0 || rows.All(row => row.Text.Contains("There are no rows to display") || string.IsNullOrWhiteSpace(row.Text));
                });

                // Verify that no records exist in the table
                var tableRows = driver.FindElements(By.CssSelector("#m6a7dfd2f_tbod_tempty_tcell_statictext-lb"));
                int rowCount = tableRows.Count;

                // If table shows a "no records" placeholder row, consider it as empty
                if (rowCount > 0 && tableRows.Any(row => !row.Text.Contains("There are no rows to display.") && !string.IsNullOrWhiteSpace(row.Text)))
                {
                    throw new Exception($"Expected 0 records in the table, but found {rowCount}.");
                }
            });

        }


         public void TakeScreenshotOfDeleteAssetTemplateTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SC02", () =>
        {
            try
            {
                Task.Delay(5000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SC02.png";
                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);
                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Create an Asset POM Step Definitions



           public void DetailMenuOfAssetLocationField() =>
          AllureLogger.LogStep("Detail Menu Of Asset Location Field", () =>
              SafeActions.Click(driver, By.CssSelector("#mf054d76e-img"),
                             "Detail Menu Of Asset Location Field"));

             public void SelectValueOptionAssetLocation() =>
          AllureLogger.LogStep("Select Value Option Asset Location", () =>
               SafeActions.Click(driver, By.Id("PLUSTLOCATIONS_plustlocations0_a_tnode"),
                                 "Select Value Option Asset Location"));


         public void FilterTableAssetLocation(string AssetLocation) =>
       AllureLogger.LogStep($"filter table Asset Location = '{AssetLocation}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            
           By AssetLocationFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           

           IWebElement AssetLocationFilter = wait.Until(SeleniumWaits.ElementToBeClickable(AssetLocationFilterLocator));
           AssetLocationFilter.Click();
           AssetLocationFilter.Clear();
           AssetLocationFilter.SendKeys(AssetLocation);
           AssetLocationFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromAssetLocationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Asset Location Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Asset Location Table Records");
                Task.Delay(3000).Wait();
            });

        }


        public void DetailMenuOfRotatingItemField() =>
         AllureLogger.LogStep("Detail Menu Of Rotating Item Field", () =>
             SafeActions.Click(driver, By.CssSelector("#m80196d06-img"),
                            "Detail Menu Of Rotating Item Field"));

          public void SelectValueOptionRotatingItem() =>
         AllureLogger.LogStep("Select Value Option Rotating Item", () =>
              SafeActions.Click(driver, By.Id("ITEM_item0_a_tnode"),
                            "Select Value Option Rotating Item"));


          public void FilterTableRotatingItem(string Item) =>
        AllureLogger.LogStep($"filter table Company = '{Item}'", () =>
        {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            
           By ItemFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           

           IWebElement ItemFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ItemFilterLocator));
           ItemFilter.Click();
           ItemFilter.Clear();
           ItemFilter.SendKeys(Item);
           ItemFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
        });

        public void SelectNoRecordFromRotatingItemTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Rotating Item Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Rotating Item Table Records");
                Task.Delay(3000).Wait();
            });

        }


        public void EnterFollowingAssetDetails(string Description, string SerialNumber) =>
       AllureLogger.LogStep($"I Enter Following Asset Details Description = '{Description}', Serial Number = '{SerialNumber}','", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

           // Adjust column indices as per actual table structure:
           // Description = column 2 → C:2
           // Status = column 10 → C:10

           By DescriptionFilterLocator = By.CssSelector("#m73f28d7-tb2");
           By SerialNumberFilterLocator = By.CssSelector("#md209854a-tb");

           IWebElement DescriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
           DescriptionFilter.Click();
           DescriptionFilter.Clear();
           DescriptionFilter.SendKeys(Description);
                      
           IWebElement SerialNumberFilter = wait.Until(SeleniumWaits.ElementToBeClickable(SerialNumberFilterLocator));
           SerialNumberFilter.Click();
           SerialNumberFilter.Clear();
           SerialNumberFilter.SendKeys(SerialNumber);
       });

         public void OpenSelectValueLookupOfCalendarField() =>
       AllureLogger.LogStep("I open Select Value lookup of Calendar field", () =>

          SafeActions.Click(driver,
              By.CssSelector("#m3c07e466-img"),
              "I open Select Value lookup of Calendar field"));


        public void SelectNoRecordFromCalendarTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Calendar Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Calendar Table Records");
                Task.Delay(3000).Wait();
            });
        }


         public void OpenSelectValueLookupOfAssetShiftField() =>
       AllureLogger.LogStep("I open Select Value lookup of Asset Shift field", () =>

          SafeActions.Click(driver,
              By.CssSelector("#m104773bc-img"),
              "I open Select Value lookup of Asset Shift field"));


        public void SelectNoRecordFromShiftTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Shift table Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Shift table Table Records");
                Task.Delay(3000).Wait();
            });
        }


         public void EnterFollowingAssetDatas(string PurchasePrice, string ReplacementCost, string Budgeted, string Inventory) =>

       AllureLogger.LogStep($"I add following data = Purchase Price = '{PurchasePrice}', Replacement Cost = '{ReplacementCost}', Budgeted = '{Budgeted}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           // Adjust column indices as per actual table structure:
           // Example assumptions:
           // Description = column 1 → C:1
           // Status = column 3 → C:3
           // Parent = column 4 → C:4

           By PurchasePriceLocator = By.CssSelector("#mef9ee7d5-tb");
           By ReplacementCostLocator = By.CssSelector("#m7f21fa44-tb");
           By BudgetedLocator = By.CssSelector("#m53ba0402-tb");
           By InventoryLocator = By.CssSelector("#m24bd3494-tb");


           IWebElement PurchasePriceFilter = wait.Until(SeleniumWaits.ElementToBeClickable(PurchasePriceLocator));
           PurchasePriceFilter.Click();
           PurchasePriceFilter.Clear();
           PurchasePriceFilter.SendKeys(PurchasePrice);

           IWebElement ReplacementCostFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ReplacementCostLocator));
           ReplacementCostFilter.Click();
           ReplacementCostFilter.Clear();
           ReplacementCostFilter.SendKeys(ReplacementCost);

           IWebElement BudgetedFilter = wait.Until(SeleniumWaits.ElementToBeClickable(BudgetedLocator));
           BudgetedFilter.Click();
           BudgetedFilter.Clear();
           BudgetedFilter.SendKeys(Budgeted);

           IWebElement InventoryFilter = wait.Until(SeleniumWaits.ElementToBeClickable(InventoryLocator));
           InventoryFilter.Click();
           InventoryFilter.Clear();
           InventoryFilter.SendKeys(Inventory);

       });


        public void SelectChangeStatusButton() =>
         AllureLogger.LogStep("I select Change Status button", () =>
         {
             SafeActions.Click(
                 driver,
                 By.XPath("//img[@id='toolactions_STATUS-tbb_image' and @role='button' and contains(@alt,'Change Status')]"),
                 "I select Change Status button");
         });

        public void DropDownmenuOption() =>
       AllureLogger.LogStep("I select dropdown menu option", () =>
           SafeActions.Click(driver,

              By.CssSelector("#mc927149a-img"),
              "I select dropdown option"));

        public void SelectActiveStatus() =>
        AllureLogger.LogStep("I select ACTIVE status", () =>
        {
                SafeActions.Click(
                     driver,
                     By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Active']]"),
                     "I select ACTIVE status");
                     Task.Delay(3000).Wait();
        });


        public void SetMemoFieldToTest() =>
        AllureLogger.LogStep("I set Memo field to test", () =>
        {
            WebDriverWait wait = new WebDriverWait(
            driver,
            TimeSpan.FromSeconds(30));

            By memoField = By.CssSelector(
            "input[role='textbox'][fldinfo*='longdesc']");

            var memoElement = wait.Until(d =>
            {
                 try
                 {
                    var element = d.FindElement(memoField);
                    return element.Displayed && element.Enabled
                    ? element
                    : null;
                 }
                 catch (NoSuchElementException)
                 {
                    return null;
                 }
                 catch (StaleElementReferenceException)
                 {
                    return null;
                 }
            });

                if (memoElement == null)
                {
                    throw new Exception(
                    "Failure: Memo field was not found.");
                }

                // Clear existing value
                memoElement.Clear();

                // Enter test into Memo field
                memoElement.SendKeys("test");

                // Verify value was entered
                string memoValue =
                memoElement.GetAttribute("value")?.Trim()
                ?? string.Empty;

               if (!memoValue.Equals(
                    "test",
                    StringComparison.OrdinalIgnoreCase))
               {
                    throw new Exception(
                        $"Failure: Expected Memo field value 'test' " +
                        $"but found '{memoValue}'.");
               }

                      Console.WriteLine(
                      $"Success: Memo field has been set to '{memoValue}'.");
        });


          public void PressDialogButtonOKOfChangeStatusDialog() =>
         AllureLogger.LogStep("I press dialog button OK of Change Status dialog", () =>
         {
               SafeActions.Click(
                    driver,
                    By.XPath("//button[normalize-space()='OK']"),
                   "I press dialog button OK of Change Status dialog");
                    Task.Delay(3000).Wait();
         });


         public void VerifyAssetID() =>
        AllureLogger.LogStep("I verify asset ID", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                // Find the asset field using its CSS selector
                var assetField = driver.FindElement(
                        By.CssSelector("input[ctype='textbox'][datatype='1'][aria-readonly='true'][readonly='readonly'][maxlength='20'][id$='-tb']")
                   );

                // Get the actual asset field value dynamically
                string assetValue = assetField.GetAttribute("value");

                // Print the retrieved asset value
                Console.WriteLine($"Actual asset Value: {assetValue}");

                  // Verify the Point field is not empty or null
                  if (string.IsNullOrWhiteSpace(assetValue))
                  {
                       throw new Exception("asset field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: asset field value verified successfully. Value: {assetValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: asset field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });


        public void VerifyAssetHasStatusACTIVE() =>
        AllureLogger.LogStep("I verify asset has status ACTIVE", () =>
        {


            try
            {
                // Wait 10 seconds for the page or element to load
                Task.Delay(15000).Wait();

                // Find the Status field element by CSS selector (update selector if needed)
                var statusField = driver.FindElement(By.CssSelector("#m814716d7-tb")); // <-- Replace with actual selector

                // Get the 'value' attribute of the element
                string statusValue = statusField.GetAttribute("value");

                // Validate the value is "ACTIVE"
                if (string.IsNullOrEmpty(statusValue))
                {
                    throw new Exception("Status field is empty or null.");
                }

                if (statusValue != "ACTIVE")
                {
                    throw new Exception($"Expected status value ACTIVE but found '{statusValue}'.");
                }

                Console.WriteLine("Success: Status field value is ACTIVE.");
            }
            catch (NoSuchElementException ex)
            {
                Console.WriteLine("Error: Status field not found - " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw;
            }

        });


         public void TakeScreenshotOfCreateAnAssetTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP02SC1", () =>
        {
            try
            {
                Task.Delay(5000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP02SC1.png";
                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP02SC1_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);
                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void TakeScreenshotOfCreateAnAssetTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP04", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP04.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP04_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Asset Update POM Step Definitions


        public void FilterAssetTable(string AssetDescription, string Status) =>
       AllureLogger.LogStep($" filter asset table Asset Description = '{AssetDescription}', Status = '{Status}','", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

           // Adjust column indices as per actual table structure:
           // Description = column 2 → C:2
           // Status = column 10 → C:10

           By AssetDescriptionFilterLocator = By.CssSelector("#m6a7dfd2f_tfrow_\\[C\\:2\\]_txt-tb");
           By StatusFilterLocator = By.CssSelector("#m6a7dfd2f_tfrow_\\[C\\:4\\]_txt-tb");

           IWebElement AssetDescriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(AssetDescriptionFilterLocator));
           AssetDescriptionFilter.Click();
           AssetDescriptionFilter.Clear();
           AssetDescriptionFilter.SendKeys(AssetDescription);
                      
           IWebElement StatusFilter = wait.Until(SeleniumWaits.ElementToBeClickable(StatusFilterLocator));
           StatusFilter.Click();
           StatusFilter.Clear();
           StatusFilter.SendKeys(Status);
           StatusFilter.SendKeys(Keys.Enter);
       });


        public void DetailMenuOfClassificationField() =>
         AllureLogger.LogStep("Detail Menu Of Classification Field", () =>
             SafeActions.Click(driver, By.CssSelector("#mab0f0e9f-img"),
                            "Detail Menu Of Classification Field"));

           public void SelectValueOptionClassification() =>
         AllureLogger.LogStep("Select Value Option Classification", () =>
         {
                SafeActions.Click(
                    driver,
                    By.Id("CLASSIFICATION_classification_1_a_tnode"),
                    "Select Value Option Classification");
                     Task.Delay(5000).Wait();
         });

           public void SelectClassification() =>
         AllureLogger.LogStep("I select Classification", () =>
         {
               SafeActions.Click(
                   driver,
                   By.XPath(
                        "//a[contains(@class,'nn') " +
                        "and contains(@href,'m6b48ba09-tree_tree') " +
                        "and normalize-space()='RS:Rolling Stock']"),
                        "I select Classification");
                         Task.Delay(5000).Wait();
         });


          public void GoToTabMeters() =>
         AllureLogger.LogStep("I go to Tab Meters", () =>
            SafeActions.Click(driver, By.CssSelector("#m2a3e40e8-tab_anchor"),
                           "I go to Tab Meters"));

          public void SelectButtonNewRow() =>
         AllureLogger.LogStep("I select button New Row", () =>
         {
              SafeActions.Click(
                  driver,
                  By.XPath("//button[normalize-space()='New Row']"),
                  "I select button New Row");
                   Task.Delay(3000).Wait();
         });


        public void DetailMenuOfMeterField() =>
        AllureLogger.LogStep("Detail Menu Of Meter Field", () =>
            SafeActions.Click(driver, By.CssSelector("#m86d6e673-img"),
                           "Detail Menu Of Meter Field"));

        public void SelectValueOptionMeter() =>
       AllureLogger.LogStep("Select Value Option Meter", () =>
       {
          SafeActions.Click(
                 driver,
                 By.Id("NORMAL_normal0_a_tnode"),
                 "Select Value Option Meter");
          Task.Delay(3000).Wait();
       });


        public void FilterTableMeter(string Meter) =>
       AllureLogger.LogStep($"filter table Meter = '{Meter}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By MeterFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           IWebElement MeterFilter = wait.Until(SeleniumWaits.ElementToBeClickable(MeterFilterLocator));
           MeterFilter.Click();
           MeterFilter.Clear();
           MeterFilter.SendKeys(Meter);
           MeterFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromMeterTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Meter Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Meter Table Records");
                Task.Delay(5000).Wait();
            });

        }


        public void GoToTabServiceAddress() =>
        AllureLogger.LogStep("I go to Tab Service Address", () =>
        {
              SafeActions.Click(
                   driver,
                  By.CssSelector("a[role='tab'][title='Service Address']"),
                  "I go to Tab Service Address");
                   Task.Delay(5000).Wait();
        });


        public void DetailMenuOfServiceAddressField() =>
       AllureLogger.LogStep("Detail Menu Of Meter Field", () =>
           SafeActions.Click(driver, By.CssSelector("#m5acb0c55-img"),
                          "Detail Menu Of Meter Field"));

        public void SelectValueOptionServiceAddress() =>
       AllureLogger.LogStep("Select Value Option Meter", () =>
       {
           SafeActions.Click(
                  driver,
                  By.Id("SERVICEADDRESS_service_address_0_a_tnode"),
                  "Select Value Option Meter");
           Task.Delay(3000).Wait();
       });


         public void FilterTableServiceAddress(string ServiceAddress) =>
       AllureLogger.LogStep($"filter table Meter = '{ServiceAddress}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By ServiceAddressFilterLocator = By.CssSelector("#lookup_page1_tfrow_\\[C\\:0\\]_txt-tb");
           IWebElement ServiceAddressFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ServiceAddressFilterLocator));
           ServiceAddressFilter.Click();
           ServiceAddressFilter.Clear();
           ServiceAddressFilter.SendKeys(ServiceAddress);
           ServiceAddressFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromServiceAddressTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Service Address Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Service Address Table Records");
                Task.Delay(5000).Wait();
            });

        }

         public void GoToTabAsset() =>
        AllureLogger.LogStep("I go to Tab Asset", () =>
        {
              SafeActions.Click(
                   driver,
                  By.CssSelector("a[role='tab'][title='Asset']"),
                  "I go to Tab Asset");
                   Task.Delay(5000).Wait();
        });


         public void TakeScreenshotOfAssetUpdateTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP02SC2", () =>
        {
            try
            {
                Task.Delay(5000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP02SC2.png";
                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP02SC2_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);
                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Change Asset Status POM SteP Definitions

         public void SelectInactiveStatus() =>
        AllureLogger.LogStep("I select Inactive status", () =>
        {
                SafeActions.Click(
                     driver,
                     By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Inactive']]"),
                     "I select Inactive status");
                     Task.Delay(3000).Wait();
        });


          public void VerifyAssetHasStatusInactive() =>
        AllureLogger.LogStep("I verify asset has status INACTIVE", () =>
        {


            try
            {
                // Wait 10 seconds for the page or element to load
                Task.Delay(10000).Wait();

                // Find the Status field element by CSS selector (update selector if needed)
                var statusField = driver.FindElement(By.CssSelector("#m814716d7-tb")); // <-- Replace with actual selector

                // Get the 'value' attribute of the element
                string statusValue = statusField.GetAttribute("value");

                // Validate the value is "INACTIVE"
                if (string.IsNullOrEmpty(statusValue))
                {
                    throw new Exception("Status field is empty or null.");
                }

                if (statusValue != "INACTIVE")
                {
                    throw new Exception($"Expected status value INACTIVE but found '{statusValue}'.");
                }

                Console.WriteLine("Success: Status field value is INACTIVE.");
            }
            catch (NoSuchElementException ex)
            {
                Console.WriteLine("Error: Status field not found - " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw;
            }

        });


         public void TakeScreenshotOfChangeAssetStatusTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP03SC1", () =>
        {
            try
            {
                Task.Delay(5000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP03SC1.png";
                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP03SC1_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);
                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Delete Asset POM Step Definitions


         public void FilterAssets(string Description) =>
       AllureLogger.LogStep($"filter table Meter = '{Description}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By DescriptionFilterLocator = By.CssSelector("input.tablefilterfield.queryField[id*='[C:2]']");
           IWebElement DescriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
           DescriptionFilter.Click();
           DescriptionFilter.Clear();
           DescriptionFilter.SendKeys(Description);
           DescriptionFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


          public void DeleteAsset() =>
       AllureLogger.LogStep("I select Delete Asset", () =>
           SafeActions.Click(
               driver,
               By.XPath("//span[contains(@id,'DELETE_OPTION') and normalize-space()='Delete Asset']"),
               "I select Delete Asset"));


         public void TakeScreenshotOfDeleteAssetTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP04SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP04SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP04SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Create a Location POM Step Definitions


        public void LocationsApplication() =>
       AllureLogger.LogStep("I open application Locations (Tr)", () =>
          SafeActions.Click(driver, By.Id("menu0_ASSET_MODULE_sub_changeapp_PLUSTLOC_a_tnode"),
                     "I open application Locations (Tr)"));


          public void EnterFollowingLocationDetails(string LocationID, string Description) =>
       AllureLogger.LogStep(
            $"I Enter Following Location Details Location ID = '{LocationID}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By LocationIDFilterLocator = By.CssSelector(
                "input[aria-required='true'][maxlength='20']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input[aria-label='Location description']");

                IWebElement LocationIDFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(LocationIDFilterLocator));

                LocationIDFilter.Click();
                LocationIDFilter.SendKeys(Keys.Control + "a");
                LocationIDFilter.SendKeys(Keys.Delete);
                LocationIDFilter.SendKeys(LocationID);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                Task.Delay(5000).Wait();
            });


        public void OpenSelectValueLookupOfLocationTypeField() =>
       AllureLogger.LogStep("I open Select Value lookup of Location Type field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='valuelist'][title='Select Value']"),
               "I open Select Value lookup of Location Type field");
               Task.Delay(3000).Wait();
       });


        public void FilterTableLocationType(string Type) =>
       AllureLogger.LogStep($"filter table Location Type = '{Type}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By TypeFilterLocator = By.CssSelector("input.tablefilterfield[id*='[C:0]'][id$='_txt-tb']");
           IWebElement TypeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(TypeFilterLocator));
           TypeFilter.Click();
           TypeFilter.Clear();
           TypeFilter.SendKeys(Type);
           TypeFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromLocationTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Location Type Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Location Type Table Records");
                Task.Delay(3000).Wait();
            });
        }


         public void VerifyLocationHasStatusOPERATING() =>
        AllureLogger.LogStep("I verify location has status OPERATING", () =>
        {


            try
            {
                // Wait 10 seconds for the page or element to load
                Task.Delay(15000).Wait();

                // Find the Status field element by CSS selector (update selector if needed)
                var statusField = driver.FindElement(By.XPath("//input[@readonly='readonly' and @value='OPERATING']")); 

                // Get the 'value' attribute of the element
                string statusValue = statusField.GetAttribute("value");

                // Validate the value is "ACTIVE"
                if (string.IsNullOrEmpty(statusValue))
                {
                    throw new Exception("Status field is empty or null.");
                }

                if (statusValue != "OPERATING")
                {
                    throw new Exception($"Expected status value OPERATING but found '{statusValue}'.");
                }

                Console.WriteLine("Success: Status field value is OPERATING.");
            }
            catch (NoSuchElementException ex)
            {
                Console.WriteLine("Error: Status field not found - " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw;
            }

        });


         public void AssociateSystemsWithLocation() =>
       AllureLogger.LogStep("I select Associate Systems with Location", () =>
           SafeActions.Click(
               driver,
               By.CssSelector("span[id*='ADDSYS_OPTION']"),
               "I select Associate Systems with Location"));


         public void SelectAddNewRowButtonOfAssociateSystemsWithLocation() =>
       AllureLogger.LogStep("I select add new row button of Associate Systems with Location", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("#m8c01ebf9_bg_button_addrow-pb"),
               "I select add new row button of Associate Systems with Location");
               Task.Delay(3000).Wait();
       });


        public void OpenSelectValueLookupOfSystemField() =>
       AllureLogger.LogStep("I open Select Value lookup of System field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='system'][title='Select Value']"),
               "I open Select Value lookup of System field");
               Task.Delay(3000).Wait();
       });


          public void FilterTableSystem(string System) =>
       AllureLogger.LogStep($"filter table System = '{System}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By SystemFilterLocator = By.CssSelector("input.tablefilterfield.queryField[id*='[C:0]']");
           IWebElement SystemFilter = wait.Until(SeleniumWaits.ElementToBeClickable(SystemFilterLocator));
           SystemFilter.Click();
           SystemFilter.Clear();
           SystemFilter.SendKeys(System);
           SystemFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });

        public void SelectNoRecordFromSystemTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From System Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From System Table Records");
                Task.Delay(3000).Wait();
            });
        }


        public void DetailMenuOfParentField() =>
         AllureLogger.LogStep("Detail Menu Of Parent Field", () =>
             SafeActions.Click(driver, By.CssSelector("#m45bc68b8-img"),
                            "Detail Menu Of Parent Field"));

        public void SelectValueOptionParent() =>
        AllureLogger.LogStep("Select Value Option Parent field", () =>
        {
              SafeActions.Click(
                   driver,
                   By.Id("PLUSTLOCATIONS_plustlocations0_a_tnode"),
                  "Select Value Option Parent field");
                   Task.Delay(50000).Wait();
        });


         public void FilterTableParent(string Location) =>
       AllureLogger.LogStep($"filter table Parent = '{Location}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By ParentFilterLocator = By.CssSelector("input[id='lookup_page2_tfrow_[C:0]_txt-tb']");
           IWebElement ParentFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ParentFilterLocator));
           ParentFilter.Click();
           ParentFilter.Clear();
           ParentFilter.SendKeys(Location);
           ParentFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });

        public void SelectNoRecordFromParentTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Parent Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Parent Table Records");
                Task.Delay(3000).Wait();
            });
        }


         public void PressOkDialogButtonOfAssociateSystemsWithLocation() =>
       AllureLogger.LogStep("I press Ok dialog button of Associate Systems with Location", () =>
       {
           SafeActions.Click(
               driver,
               By.XPath("//button[normalize-space()='OK']"),
               "I press Ok dialog button of Associate Systems with Location");
               Task.Delay(10000).Wait();
       });


        public void VerifyLocationHasAssociatedSystemRS()
        {
            AllureLogger.LogStep("I verify Location has associated System", () =>
            {
                var wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                By associatedSystemLocator = By.XPath(
                    "//span[@wrapoff='true' and normalize-space()!='']");

                IWebElement associatedSystem = wait.Until(
                    SeleniumWaits.ElementIsVisible(associatedSystemLocator));

                string systemValue = associatedSystem.Text.Trim();

                Assert.That(
                    string.IsNullOrWhiteSpace(systemValue),
                    Is.False,
                    "Location does not have an associated System");

                Console.WriteLine(
                    $"Verified Location has associated System: {systemValue}");
            });
        }

        public void VerifyLocationHasAssociatedParent()
        {
            AllureLogger.LogStep("I verify Location has associated Parent", () =>
            {
                var wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                // Target the read-only Parent field in column 1
                By parentLocator = By.CssSelector(
                    "input.fld_ro[id*='[C:1]'][readonly='readonly']");

                IWebElement parentField = wait.Until(
                    SeleniumWaits.ElementIsVisible(parentLocator));

                // Input elements must be read using the value attribute
                string parentValue = parentField.GetAttribute("value")?.Trim();

                Assert.That(
                    string.IsNullOrWhiteSpace(parentValue),
                    Is.False,
                    "Location does not have an associated Parent");

                Console.WriteLine(
                    $"Verified Location has associated Parent: {parentValue}");
            });
        }


         public void TakeScreenshotOfCreateALocationTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP05SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP05SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP05SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


         public void FilterLocations(string LocationID, string Description) =>
       AllureLogger.LogStep(
            $"I Enter Following Location Details Location ID = '{LocationID}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By LocationIDFilterLocator = By.CssSelector(
                "input.tablefilterfield.queryField[id*='[C:1]']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input.tablefilterfield.queryField[id*='[C:2]']");

                IWebElement LocationIDFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(LocationIDFilterLocator));

                LocationIDFilter.Click();
                LocationIDFilter.SendKeys(Keys.Control + "a");
                LocationIDFilter.SendKeys(Keys.Delete);
                LocationIDFilter.SendKeys(LocationID);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                LocationIDFilter.SendKeys(Keys.Enter);
                Task.Delay(5000).Wait();
            });


         public void SelectNoRecordFromLocationsTableRecords(int recordNumber)
         {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Locations Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Locations Table Records");
                Task.Delay(3000).Wait();
            });
         }


          public void DeleteLocation() =>
         AllureLogger.LogStep("I select Delete Location", () =>
              SafeActions.Click(
                   driver,
                   By.CssSelector("span[id*='DELETE_OPTION']"),
                  "I select Delete Location"));


         public void TakeScreenshotOfDeleteLocationsTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP05SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP05SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP05SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



        // Search for Location POM Step Definitions




        public void DetailMenuOfLocationsField() =>
       AllureLogger.LogStep("Detail Menu Of Locations Field", () =>
           SafeActions.Click(
               driver,
               By.CssSelector("img[id*='tfrow_'][id*='txt-img'][title='Detail Menu']"),
               "Detail Menu Of Locations Field"));

        public void SelectLocationsClassification() =>
        AllureLogger.LogStep("I Select Classification", () =>
        {
            SafeActions.Click(
                 driver,
                 By.CssSelector("#LOCATIONSCLASSIFICATION_locationsclassification1_a_tnode"),
                "I Select Classification");
            Task.Delay(50000).Wait();
        });


          public void TakeScreenshotOfClassificationTableRecords() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP06SC01", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP06SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP06SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


        public void SelectNoRecordFromClassificationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Classification Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"me200abe2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Classification Table Records");
                Task.Delay(3000).Wait();
            });
        }

        public void VerifyLocationsTableHasRecords()
        {
            AllureLogger.LogStep("I verify Locations table has records", () =>
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

                // Location field
                By locationFieldLocator =
                    By.CssSelector("input[id*='tfrow_'][id*='C:1'][id$='_txt-tb']");

                // Description field
                By descriptionFieldLocator =
                    By.CssSelector("input[id*='tfrow_'][id*='C:2'][id$='_txt-tb']");

                // Wait for Location field to be visible
                IWebElement locationField =
                    wait.Until(SeleniumWaits.ElementIsVisible(locationFieldLocator));

                // Get the Location record
                string locationValue = locationField.GetAttribute("value");

                // Verify Location field contains a record
                Assert.That(
                    string.IsNullOrWhiteSpace(locationValue),
                    Is.False,
                    "Locations table does not contain a record.");

                // Write out the record found
                Console.WriteLine($"Location record found: {locationValue}");
                TestContext.Progress.WriteLine($"Location record found: {locationValue}");

                // Click into Description field
                IWebElement descriptionField =
                    wait.Until(SeleniumWaits.ElementToBeClickable(descriptionFieldLocator));

                descriptionField.Click();

                // Press Enter
                descriptionField.SendKeys(Keys.Enter);

                Task.Delay(5000).Wait();
            });
        }

        public void TakeScreenshotOfLocationsTableRecords() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP06SC02", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP06SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP06SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });

         public void TakeScreenshotOfLocationDetails() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP06SC03", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP06SC03.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP06SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });





        // View Location Drill down from an Asset Record POM Step Definitions



         public void DetailMenuOfAssetLocationsField() =>
        AllureLogger.LogStep("Detail Menu Of Asset Locations Field", () =>
           SafeActions.Click(
               driver,
               By.CssSelector("img#mf054d76e-img[alt='Detail Menu'][title='Detail Menu']"),
               "Detail Menu Of Asset Locations Field"));

        public void SelectLocationsDrilldown() =>
        AllureLogger.LogStep("I Select Drilldown", () =>
        {
            SafeActions.Click(
                 driver,
                 By.XPath("//span[normalize-space()='Open Drilldown']"),
                "I Select Drilldown");
            Task.Delay(50000).Wait();
        });


         public void PressShowPathToTopButton() =>
        AllureLogger.LogStep("I press Show Path to Top button", () =>
           SafeActions.Click(
               driver,
               By.XPath("//button[normalize-space()='Show Path to Top']"),
               "I press Show Path to Top button"));


         public void TakeScreenshotOfAssetLocationDrilldownTableRecords() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP07SC01", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP07SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP07SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });

         public void TakeScreenshotOfAssetLocationDrilldownPathToTopTableRecords() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP07SC02", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP07SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP07SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


         public void PressDialogCancelButton() =>
       AllureLogger.LogStep("I press dialog Cancel button", () =>
           SafeActions.Click(
               driver,
               By.XPath("//button[normalize-space()='Cancel']"),
               "I press dialog Cancel button"));






        // Update a Location's parent POM Step Definitions



          public void ViewModifyParents() =>
       AllureLogger.LogStep("I select View Modify Parents", () =>
           SafeActions.Click(
               driver,
               By.XPath("//span[normalize-space()='View/Modify Parents']"),
               "I select View Modify Parents"));


        public void DetailMenuOfNewParentField() =>
         AllureLogger.LogStep("Detail Menu Of New Parent Field", () =>
             SafeActions.Click(driver, By.XPath("//img[@title='Detail Menu' and contains(@id, 'tdrow_[C:3]_txt-img')]"),
                            "Detail Menu Of New Parent Field"));

        public void SelectValueOptionNewParent() =>
        AllureLogger.LogStep("Select Value Option New Parent field", () =>
        {
            SafeActions.Click(
                 driver,
                 By.Id("PLUSTASSETLOCHIER_plustassetlochier0_a_tnode"),
                "Select Value Option New Parent field");
            Task.Delay(5000).Wait();
        });


          public void FilterTableNewParentLocation(string Location) =>
       AllureLogger.LogStep($"filter table New Parent Location = '{Location}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By NewParentFilterLocator = By.CssSelector("input[id='lookup_page2_tfrow_[C:0]_txt-tb']");
           IWebElement NewParentFilter = wait.Until(SeleniumWaits.ElementToBeClickable(NewParentFilterLocator));
           NewParentFilter.Click();
           NewParentFilter.Clear();
           NewParentFilter.SendKeys(Location);
           NewParentFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromNewParentLocationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From New Parent Location Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From New Parent Location Table Records");
                Task.Delay(3000).Wait();
            });
        }


          public void PressDialogOKButtonOfViewModifyParents() =>
       AllureLogger.LogStep("I press Ok dialog button of  View/Modify Parents", () =>
       {
           SafeActions.Click(
               driver,
               By.XPath("//button[normalize-space()='OK']"),
               "I press Ok dialog button of  View/Modify Parents");
               Task.Delay(10000).Wait();
       });

        public void VerifyNewParentLocation()
        {
            AllureLogger.LogStep("I verify New Parent Location", () =>
            {
                var wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                // Stable locator for New Parent Location (Column C:1)
                By parentLocationLocator = By.XPath(
                    "//input[contains(@id, 'tdrow_[C:1]_txt-tb') and @readonly='readonly']");

                IWebElement parentLocation = wait.Until(
                    SeleniumWaits.ElementIsVisible(parentLocationLocator));

                string parentLocationValue = parentLocation.GetAttribute("value")?.Trim();

                Assert.That(
                    string.IsNullOrWhiteSpace(parentLocationValue),
                    Is.False,
                    "New Parent Location field does not have a value");

                Console.WriteLine(
                    $"Verified New Parent Location: {parentLocationValue}");

                // Stable locator for Parent Description (Column C:2)
                By parentDescriptionLocator = By.XPath(
                    "//span[@wrapoff='true' and contains(comment(), 'tdrow_[C:2]-c')]");

                IWebElement parentDescription = wait.Until(
                    SeleniumWaits.ElementIsVisible(parentDescriptionLocator));

                string parentDescriptionValue = parentDescription.Text.Trim();

                Assert.That(
                    string.IsNullOrWhiteSpace(parentDescriptionValue),
                    Is.False,
                    "Parent Description field does not have a value");

                Console.WriteLine(
                    $"Verified Parent Description: {parentDescriptionValue}");
            });
        }

        public void TakeScreenshotOfCreateALocationScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP08SC01", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP08SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP08SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


         public void TakeScreenshotOfNewParentLocationTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP08SC02", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP08SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP08SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


         public void TakeScreenshotOfDeleteNewParentLocationTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP08SC03", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP08SC03.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP08SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });




        // Location Decommission POM Step Definitions



        public void ChangeStatus() =>
       AllureLogger.LogStep("I select Change status button", () =>
           SafeActions.Click(driver,
              By.XPath("//a[@role='menuitem'][.//span[normalize-space()='Change Status']]"),
              "I select Change status button"));


        public void SelectDecommissionedStatus() =>
       AllureLogger.LogStep("I select DECOMMISSIONED status", () =>
       {
           SafeActions.Click(
                 driver,
                 By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Decommissioned']]"),
                 "I select DECOMMISSIONED status");
           Task.Delay(3000).Wait();
       });


        public void SetFieldMemoToTest() =>
        AllureLogger.LogStep("I set field Memo to test", () =>
        {
            WebDriverWait wait = new WebDriverWait(
            driver,
            TimeSpan.FromSeconds(30));

            By memoField = By.CssSelector(
            "input[ctype='textbox'][role='textbox'][maxlength='25'][async='1'][ae='setvalue'][stoptcclick='true']");

            var memoElement = wait.Until(d =>
            {
                try
                {
                    var element = d.FindElement(memoField);
                    return element.Displayed && element.Enabled
                    ? element
                    : null;
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            });

            if (memoElement == null)
            {
                throw new Exception(
                "Failure: Memo field was not found.");
            }

            // Clear existing value
            memoElement.Clear();

            // Enter test into Memo field
            memoElement.SendKeys("test");

            // Verify value was entered
            string memoValue =
            memoElement.GetAttribute("value")?.Trim()
            ?? string.Empty;

            if (!memoValue.Equals(
                 "test",
                 StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    $"Failure: Expected Memo field value 'test' " +
                    $"but found '{memoValue}'.");
            }

            Console.WriteLine(
            $"Success: Memo field has been set to '{memoValue}'.");
        });

           public void VerifyLocationStatusHasDECOMMISSIONED() =>
        AllureLogger.LogStep("I verify location has status DECOMMISSIONED", () =>
        {
            try
            {
                // Wait for status change/page refresh
                Task.Delay(15000).Wait();

                var wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                // Stable locator for Location Status field
                By statusLocator = By.CssSelector(
                    "#m94a85467-tb");

                IWebElement statusField = wait.Until(
                SeleniumWaits.ElementIsVisible(statusLocator));

                // Get current Status field value
                string statusValue =
                statusField.GetAttribute("value")?.Trim()
                ?? string.Empty;

                // Verify field contains a value
                Assert.That(
                    string.IsNullOrWhiteSpace(statusValue),
                    Is.False,
                    "Location Status field is empty.");

                Console.WriteLine(
                   $"Location Status value: {statusValue}");

                // Verify status is DECOMMISSIONED
                Assert.That(
                    statusValue,
                    Is.EqualTo("DECOMMISSIONED").IgnoreCase,
                    $"Expected Location Status 'DECOMMISSIONED' but found '{statusValue}'.");

                Console.WriteLine(
                   $"Success: Location Status is {statusValue}.");
                }
                catch (NoSuchElementException ex)
                {
                      Console.WriteLine(
                      "Error: Location Status field not found - " + ex.Message);
                       throw;
                }
                catch (Exception ex)
                {
                     Console.WriteLine(
                     "Error: " + ex.Message);
                     throw;
                }
        });


         public void TakeScreenshotOfLocationDecommissionTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP09SC01", () =>
        {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP09SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP09SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


        public void TakeScreenshotOfDeleteLocationDecommissionTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP09SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP09SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP09SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Asset Decommission POM Step Definitions



         public void VerifyAssetStatusHasDECOMMISSIONED() =>
        AllureLogger.LogStep("I verify Asset has status DECOMMISSIONED", () =>
        {
            try
            {
                // Wait for status change/page refresh
                Task.Delay(15000).Wait();

                var wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                // Stable locator for Asset Status field
                By statusLocator = By.CssSelector(
                    "#m814716d7-tb");

                IWebElement statusField = wait.Until(
                SeleniumWaits.ElementIsVisible(statusLocator));

                // Get current Status field value
                string statusValue =
                statusField.GetAttribute("value")?.Trim()
                ?? string.Empty;

                // Verify field contains a value
                Assert.That(
                    string.IsNullOrWhiteSpace(statusValue),
                    Is.False,
                    "Asset Status field is empty.");

                Console.WriteLine(
                   $"Asset Status value: {statusValue}");

                // Verify status is DECOMMISSIONED
                Assert.That(
                    statusValue,
                    Is.EqualTo("DECOMMISSIONED").IgnoreCase,
                    $"Expected Asset Status 'DECOMMISSIONED' but found '{statusValue}'.");

                Console.WriteLine(
                   $"Success: Asset Status is {statusValue}.");
                }
                catch (NoSuchElementException ex)
                {
                      Console.WriteLine(
                      "Error: Asset Status field not found - " + ex.Message);
                       throw;
                }
                catch (Exception ex)
                {
                     Console.WriteLine(
                     "Error: " + ex.Message);
                     throw;
                }
        });

         public void TakeScreenshotOfCreateAnAssetScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP10SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP10SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP10SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



        public void TakeScreenshotOfAssetDecommissionTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP10SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP10SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP10SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void TakeScreenshotOfDeleteAssetDecommissionTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP10SC03", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP10SC03.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP10SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Create a Characteristic Meter POM Step Definitions



          public void MetersApplication() =>
        AllureLogger.LogStep("Launch Meters Application", () =>
           SafeActions.Click(driver, By.XPath("//span[normalize-space()='Meters']"),
                      "Launch Meters Application"));


         public void EnterFollowingMeterDetails(string Meter, string Description) =>
       AllureLogger.LogStep(
            $"I enter following Meter details = Meter '{Meter}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By MeterFilterLocator = By.CssSelector(
                "input[aria-required='true'][maxlength='10']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input[aria-label='Meter description']");

                IWebElement MeterFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(MeterFilterLocator));

                MeterFilter.Click();
                MeterFilter.SendKeys(Keys.Control + "a");
                MeterFilter.SendKeys(Keys.Delete);
                MeterFilter.SendKeys(Meter);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                Task.Delay(5000).Wait();
            });


         public void OpenSelectValueLookupOfMeterTypeField() =>
       AllureLogger.LogStep("I open Select Value lookup of Meter Type field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='metertypelist'][title='Select Value']"),
               "I open Select Value lookup of Meter Type field");
               Task.Delay(3000).Wait();
       });


         public void FilterTableMeterType(string MeterType) =>
       AllureLogger.LogStep($"filter table Meter Type = '{MeterType}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By MeterTypeFilterLocator = By.CssSelector("input.tablefilterfield[id*='[C:0]'][id$='_txt-tb']");
           IWebElement MeterTypeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(MeterTypeFilterLocator));
           MeterTypeFilter.Click();
           MeterTypeFilter.Clear();
           MeterTypeFilter.SendKeys(MeterType);
           MeterTypeFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });

        public void SelectNoRecordFromMeterTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Meter Type Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Meter Type Table Records");
                Task.Delay(3000).Wait();
            });
        }

         public void OpenSelectValueLookupOfDomainField() =>
       AllureLogger.LogStep("I open Select Value lookup of Domain field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[title='Select Value'][ev='domain']"),
               "I open Select Value lookup of Domain field");
               Task.Delay(3000).Wait();
       });


         public void FilterTableDomain(string Domain) =>
       AllureLogger.LogStep($"filter table Domain = Domain '{Domain}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By DomainFilterLocator = By.CssSelector("input[id*='_tfrow_[C:0]_txt-tb']");
           IWebElement DomainFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DomainFilterLocator));
           DomainFilter.Click();
           DomainFilter.Clear();
           DomainFilter.SendKeys(Domain);
           DomainFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


         public void SelectNoRecordFromDomainTableRecords(int recordNumber)
         {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Domain Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Domain Table Records");
                Task.Delay(3000).Wait();
            });
         }

         public void TakeScreenshotOfCreateACharacteristicMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP12SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP12SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP12SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Delete Characteristic Meter POM Step Definitions



          public void FilterMeters(string Meter, string Description) =>
       AllureLogger.LogStep(
            $"I filter Meters = Meters '{Meter}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By MeterFilterLocator = By.CssSelector(
                "input.tablefilterfield.queryField[id*='[C:1]']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input.tablefilterfield.queryField[id*='[C:2]']");

                IWebElement MeterFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(MeterFilterLocator));

                MeterFilter.Click();
                MeterFilter.SendKeys(Keys.Control + "a");
                MeterFilter.SendKeys(Keys.Delete);
                MeterFilter.SendKeys(Meter);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                DescriptionFilter.SendKeys(Keys.Enter);
                Task.Delay(5000).Wait();
            });


         public void SelectNoRecordFromMetersTableRecords(int recordNumber)
         {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Meters Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Meters Table Records");
                Task.Delay(3000).Wait();
            });
         }

        public void DeleteMeters() =>
        AllureLogger.LogStep("I select Delete Meters", () =>
             SafeActions.Click(
                  driver,
                  By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Delete Meter']]"),
                 "I select Delete Meters"));


        public void VerifyMetersTableHasNoRecords()
        {

            AllureLogger.LogStep("I verify Meters table has no records", () =>
            {
                // Click the refresh button
                var refreshButton = By.CssSelector("#m6a7dfd2f-img5");
                SafeActions.Click(driver, refreshButton, "Clicking refresh button on table");

                // Wait for the table to reload – use a reliable condition
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.Until(d =>
                {
                    var rows = d.FindElements(By.CssSelector("#m6a7dfd2f_tbod_tempty_tcell_statictext-lb"));
                    return rows.Count == 0 || rows.All(row => row.Text.Contains("There are no rows to display") || string.IsNullOrWhiteSpace(row.Text));
                });

                // Verify that no records exist in the table
                var tableRows = driver.FindElements(By.CssSelector("#m6a7dfd2f_tbod_tempty_tcell_statictext-lb"));
                int rowCount = tableRows.Count;

                // If table shows a "no records" placeholder row, consider it as empty
                if (rowCount > 0 && tableRows.Any(row => !row.Text.Contains("There are no rows to display.") && !string.IsNullOrWhiteSpace(row.Text)))
                {
                    throw new Exception($"Expected 0 records in the table, but found {rowCount}.");
                }
            });

        }

         public void TakeScreenshotOfDeleteCharacteristicMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP12SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP12SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP12SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Create a Continuous Meter POM Step Definitions




         public void OpenSelectValueLookupOfReadingTypeField() =>
       AllureLogger.LogStep("I open Select Value lookup of Reading Type field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='readingtypelist'][title='Select Value']"),
               "I open Select Value lookup of Reading Type field");
               Task.Delay(3000).Wait();
       });


        public void FilterTableReadingType(string ReadingType) =>
       AllureLogger.LogStep($"filter table Reading Type = '{ReadingType}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By ReadingTypeFilterLocator = By.CssSelector("input.tablefilterfield[id*='[C:0]'][id$='_txt-tb']");
           IWebElement ReadingTypeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ReadingTypeFilterLocator));
           ReadingTypeFilter.Click();
           ReadingTypeFilter.Clear();
           ReadingTypeFilter.SendKeys(ReadingType);
           ReadingTypeFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromReadingTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Reading Type Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Reading Type Table Records");
                Task.Delay(3000).Wait();
            });
        }

         public void OpenSelectValueLookupOfUnitOfMeasureField() =>
       AllureLogger.LogStep("I open Select Value lookup of Unit of Measure field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='measureunit'][title='Select Value']"),
               "I open Select Value lookup of Unit of Measure field");
               Task.Delay(3000).Wait();
       });


         public void FilterTableUnitOfMeasure(string UnitofMeasure) =>
       AllureLogger.LogStep($"filter table Unit Of Measure = '{UnitofMeasure}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By UnitofMeasureFilterLocator = By.CssSelector("input.tablefilterfield[id*='[C:0]'][id$='_txt-tb']");
           IWebElement UnitofMeasureFilter = wait.Until(SeleniumWaits.ElementToBeClickable(UnitofMeasureFilterLocator));
           UnitofMeasureFilter.Click();
           UnitofMeasureFilter.Clear();
           UnitofMeasureFilter.SendKeys(UnitofMeasure);
           UnitofMeasureFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });

        public void SelectNoRecordFromUnitOfMeasureTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Unit of Measure Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Unit of Measure Table Records");
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfCreateAContinuousMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP13SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP13SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP13SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


         public void TakeScreenshotOfDeleteContinuousMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP13SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP13SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP13SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Create a Gauge Meter POM Step Definitions


         public void TakeScreenshotOfCreateAGaugeMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP14SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP14SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP14SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

         public void TakeScreenshotOfDeleteGaugeMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP14SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP14SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP14SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Create a Gauge CMP POM Step Definitions



         public void ConditionMonitoringApplication() =>
        AllureLogger.LogStep("Launch Condition Monitoring Application", () =>
           SafeActions.Click(driver, By.XPath("//span[normalize-space()='Condition Monitoring']"),
                      "Launch Condition Monitoring Application"));


         public void EnterFollowingConditionMonitoringDetails(string Description) =>
       AllureLogger.LogStep($"enter following Condition Monitoring details = Description '{Description}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By DescriptionFilterLocator = By.CssSelector("input[aria-label='Point description']");
           IWebElement DescriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
           DescriptionFilter.Click();
           DescriptionFilter.Clear();
           DescriptionFilter.SendKeys(Description);
           Task.Delay(5000).Wait();
       });


         public void DetailMenuOfConditionMonitoringAssetField() =>
          AllureLogger.LogStep("Detail Menu Of Condition Monitoring Asset Field", () =>
              SafeActions.Click(driver, By.CssSelector("img[id='m7b0033b9-img'][lc='m7b0033b9-tb']"),
                             "Detail Menu Of Condition Monitoring Asset Field"));

             public void SelectValueOptionConditionMonitoringAsset() =>
          AllureLogger.LogStep("Select Value Option Condition Monitoring Asset", () =>
               SafeActions.Click(driver, By.XPath("//a[@role='menuitem' and contains(@id,'ASSETMAIN_') and .//span[normalize-space()='Select Value']]"),
                                 "Select Value Option Condition Monitoring Asset"));

        public void FilterTableConditionMonitoringAsset(string Asset) =>
       AllureLogger.LogStep($"filter table Condition Monitoring Asset = Asset '{Asset}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By AssetFilterLocator = By.CssSelector("input[id*='_tfrow_[C:0]_txt-tb'][class~='tablefilterfield'][role='textbox']");
           IWebElement AssetFilter = wait.Until(SeleniumWaits.ElementToBeClickable(AssetFilterLocator));
           AssetFilter.Click();
           AssetFilter.Clear();
           AssetFilter.SendKeys(Asset);
           AssetFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromConditionMonitoringAssetTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Asset Location Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Asset Location Table Records");
                Task.Delay(3000).Wait();
            });

        }

         public void DetailMenuOfConditionMonitoringMeterField() =>
          AllureLogger.LogStep("Detail Menu Of Condition Monitoring Meter Field", () =>
              SafeActions.Click(driver, By.CssSelector("img[id='m950e5295-img'][title='Detail Menu']"),
                             "Detail Menu Of Condition Monitoring Meter Field"));

             public void SelectValueOptionConditionMonitoringMeter() =>
          AllureLogger.LogStep("Select Value Option Condition Monitoring Meter", () =>
               SafeActions.Click(driver, By.XPath("//span[starts-with(@id,'NORMAL_') and normalize-space()='Select Value']"),
                                 "Select Value Option Condition Monitoring Meter"));


        public void FilterTableConditionMonitoringMeterType(string MeterType) =>
       AllureLogger.LogStep($"filter table Condition Monitoring Meter Type = Meter Type '{MeterType}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By MeterTypeFilterLocator = By.CssSelector("input[id*='_tfrow_[C:2]_txt-tb'][class~='tablefilterfield'][role='textbox']");
           IWebElement MeterTypeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(MeterTypeFilterLocator));
           MeterTypeFilter.Click();
           MeterTypeFilter.Clear();
           MeterTypeFilter.SendKeys(MeterType);
           MeterTypeFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromConditionMonitoringMeterTypeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Condition Monitoring Meter Type Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Condition Monitoring Meter Type Table Records");
                Task.Delay(3000).Wait();
            });
        }


         public void EnterFollowingConditionMonitoringData(string UpperWarningLimit, string UpperActionLimit, string LowerWarningLimit, string LowerActionLimit) =>
       AllureLogger.LogStep(
            $"I filter Meters = Upper Warning Limit '{UpperWarningLimit}', '{UpperActionLimit}', '{LowerWarningLimit}', Upper Action Limit = '{LowerActionLimit}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By UpperWarningLimitLocator = By.CssSelector(
                "input[id='m96eeea3e-tb'][datatype='9']");

                // Location ID - required field with maximum length of 20
                By UpperActionLimitLocator = By.CssSelector(
               "input[id='me1e9daa8-tb'][datatype='9'][ctype='textbox']");

                // Location ID - required field with maximum length of 20
                By LowerWarningLimitLocator = By.CssSelector(
               "input[id='m88a7f9d-tb'][datatype='9'][ctype='textbox']");

                // Description - stable accessible label
                By LowerActionLimitLocator = By.CssSelector(
                "input[id='m91832e27-tb'][datatype='9'][ctype='textbox']");

                IWebElement UpperWarningLimitFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(UpperWarningLimitLocator));
                UpperWarningLimitFilter.Click();
                UpperWarningLimitFilter.SendKeys(Keys.Control + "a");
                UpperWarningLimitFilter.SendKeys(Keys.Delete);
                UpperWarningLimitFilter.SendKeys(UpperWarningLimit);

                IWebElement UpperActionLimitLocatorFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(UpperActionLimitLocator));
                UpperActionLimitLocatorFilter.Click();
                UpperActionLimitLocatorFilter.SendKeys(Keys.Control + "a");
                UpperActionLimitLocatorFilter.SendKeys(Keys.Delete);
                UpperActionLimitLocatorFilter.SendKeys(UpperActionLimit);

                IWebElement LowerWarningLimitFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(LowerWarningLimitLocator));
                LowerWarningLimitFilter.Click();
                LowerWarningLimitFilter.SendKeys(Keys.Control + "a");
                LowerWarningLimitFilter.SendKeys(Keys.Delete);
                LowerWarningLimitFilter.SendKeys(LowerWarningLimit);


                IWebElement LowerActionLimitFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(LowerActionLimitLocator));
                LowerActionLimitFilter.Click();
                LowerActionLimitFilter.SendKeys(Keys.Control + "a");
                LowerActionLimitFilter.SendKeys(Keys.Delete);
                LowerActionLimitFilter.SendKeys(LowerActionLimit);
                Task.Delay(5000).Wait();
            });


         public void DetailMenuOfUpperLimitPMField() =>
          AllureLogger.LogStep("Detail Menu Of Upper Limit PM Field Field", () =>
              SafeActions.Click(driver, By.CssSelector("img[id='me6841eb1-img'][lc='me6841eb1-tb']"),
                             "Detail Menu Of Upper Limit PM Field Field"));

             public void SelectValueOptionUpperLimitPM() =>
          AllureLogger.LogStep("Select Value Option Upper Limit PM Field", () =>
               SafeActions.Click(driver, By.XPath("//span[starts-with(@id,'NORMAL_') and normalize-space()='Select Value']"),
                                 "Select Value Option Upper Limit PM Field"));


         public void SelectNoRecordFromUpperLimitPMTableRecords(int recordNumber)
         {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Upper Limit PM Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Upper Limit PM Table Records");
                Task.Delay(3000).Wait();
            });
         }


         public void DetailMenuOfLowerLimitPMField() =>
          AllureLogger.LogStep("Detail Menu Of Upper Limit PM Field Field", () =>
              SafeActions.Click(driver, By.CssSelector("img[id='m763b0320-img'][lc='m763b0320-tb']"),
                             "Detail Menu Of Upper Limit PM Field Field"));

             public void SelectValueOptionLowerLimitPM() =>
          AllureLogger.LogStep("Select Value Option Upper Limit PM Field", () =>
               SafeActions.Click(driver, By.XPath("//span[starts-with(@id,'NORMAL_') and normalize-space()='Select Value']"),
                                 "Select Value Option Upper Limit PM Field"));


         public void SelectNoRecordFromLowerLimitPMTableRecords(int recordNumber)
         {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Lower Limit PM Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Lower Limit PM Table Records");
                Task.Delay(3000).Wait();
            });
         }

              public void VerifyMeasurePointValues() =>
        AllureLogger.LogStep("I verify Measure Point values", () =>
        {
             try
             {
                 // Wait 15 seconds for the page or element to load
                 Task.Delay(15000).Wait();

                 // Find the Measure Point field
                 var measurePointField = driver.FindElement(
                      By.CssSelector("input[id='mb6ac736-tb'][role='textbox']")
                 );

                 // Get the actual Measure Point value
                 string measurePointValue = measurePointField.GetAttribute("value");

                 // Print the retrieved Measure Point value
                 Console.WriteLine($"Measure Point Value: {measurePointValue}");

                 // Verify the value is not empty or null
                 if (string.IsNullOrWhiteSpace(measurePointValue))
                 {
                     throw new Exception("Measure Point field is empty or null.");
                 }

                 // Print success message
                 Console.WriteLine(
                      $"Success: Measure Point value retrieved successfully: {measurePointValue}"
                 );
                 }
                 catch (NoSuchElementException ex)
                 {
                      Console.WriteLine("Error: Measure Point field not found - " + ex.Message);
                      throw;
                 }
                 catch (Exception ex)
                 {
                     Console.WriteLine("Error: " + ex.Message);
                     throw;
                 }
        });



        public void TakeScreenshotOfCreateAGaugeCMPTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP15SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP15SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP15SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Delete Gauge CMP POM Step Definitions


        public void FilterConditionMonitoring(string Description) =>
       AllureLogger.LogStep($"I filter Condition Monitoring = Description '{Description}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           By DescriptionLocator = By.CssSelector("input[id*='_tfrow_[C:2]_txt-tb'][datatype='0'][class~='tablefilterfield']");
           IWebElement DescriptionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DescriptionLocator));
           DescriptionFilter.Click();
           DescriptionFilter.Clear();
           DescriptionFilter.SendKeys(Description);
           DescriptionFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


        public void SelectNoRecordFromConditionMonitoringTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Condition Monitoring Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Condition Monitoring Table Records");
                Task.Delay(3000).Wait();
            });
        }


          public void DeleteMeasurePoint() =>
        AllureLogger.LogStep("I select Delete Measure Point", () =>
             SafeActions.Click(
                  driver,
                  By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Delete Measure Point']]"),
                 "I select Delete Measure Point"));


        public void VerifyMeasurePointTableHasNoRecords()
        {

            AllureLogger.LogStep("I verify Measure Point table has no records", () =>
            {
                // Click the refresh button
                var refreshButton = By.CssSelector("#m6a7dfd2f-img5");
                SafeActions.Click(driver, refreshButton, "Clicking refresh button on table");

                // Wait for the table to reload – use a reliable condition
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.Until(d =>
                {
                    var rows = d.FindElements(By.CssSelector("#m6a7dfd2f_tbod_tempty_tcell_statictext-lb"));
                    return rows.Count == 0 || rows.All(row => row.Text.Contains("There are no rows to display") || string.IsNullOrWhiteSpace(row.Text));
                });

                // Verify that no records exist in the table
                var tableRows = driver.FindElements(By.CssSelector("#m6a7dfd2f_tbod_tempty_tcell_statictext-lb"));
                int rowCount = tableRows.Count;

                // If table shows a "no records" placeholder row, consider it as empty
                if (rowCount > 0 && tableRows.Any(row => !row.Text.Contains("There are no rows to display.") && !string.IsNullOrWhiteSpace(row.Text)))
                {
                    throw new Exception($"Expected 0 records in the table, but found {rowCount}.");
                }
            });

        }

        public void TakeScreenshotOfDeleteGaugeCMPMeterTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP15SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP15SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP15SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Create a Characteristic CMP POM Step Definitions



         public void EnterFollowingMeasurePointDetails(string Point, string Description) =>
       AllureLogger.LogStep(
            $"I filter Points = Points '{Point}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By PointFilterLocator = By.CssSelector(
                "input[datatype='1'][aria-required='true'][maxlength='8'][role='textbox']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input[aria-label='Point description']");

                IWebElement PointFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(PointFilterLocator));

                PointFilter.Click();
                PointFilter.SendKeys(Keys.Control + "a");
                PointFilter.SendKeys(Keys.Delete);
                PointFilter.SendKeys(Point);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                Task.Delay(5000).Wait();
            });

          public void SelectNewRowUnderCharacteristicActionValuesSection() =>
        AllureLogger.LogStep("I select New Row under Characteristic Action Values section", () =>

          SafeActions.Click(driver,
              By.XPath("(//button[@ctype='pushbutton' and @control='true' and contains(@id,'_bg_button_addrow-pb') and normalize-space()='New Row'])[1]"),
              "I select New Row under Characteristic Action Values section"));


         public void OpenSelectValueLookupOfValueField() =>
       AllureLogger.LogStep("I open Select Value lookup of Value field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='valuelist'][title='Select Value']"),
               "I open Select Value lookup of Value field");
               Task.Delay(3000).Wait();
       });

        public void SelectNoRecordFromValueTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Value Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Value Table Records");
                Task.Delay(3000).Wait();
            });
        }

         public void DetailMenuOfJobPlanField() =>
          AllureLogger.LogStep("Detail Menu Of Job Plan Field", () =>
              SafeActions.Click(driver, By.CssSelector("img[id='mc42f1053-img'][title='Detail Menu']"),
                             "Detail Menu Of Job Plan Field"));

             public void SelectValueOptionJobPlan() =>
          AllureLogger.LogStep("Select Value Option Job Plan", () =>
               SafeActions.Click(driver, By.XPath("//span[starts-with(@id,'NORMAL_') and normalize-space()='Select Value']"),
                                 "Select Value Option Job Plan"));

        public void SelectNoRecordFromCharacteristicActionValuesJobPlanTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Characteristic Action Values Job Plan Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Characteristic Action Values Job Plan Table Records");
                Task.Delay(3000).Wait();
            });
        }

        public void OpenDetailsMenuLookupOfWorkOrderTemplateField() =>
       AllureLogger.LogStep("I open Details Menu lookup of Work Order Template field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[id='m7b302050-img'][title='Detail Menu'][source='img_menu']"),
               "I open Details Menu lookup of Work Order Template field");
               Task.Delay(3000).Wait();
       });


        public void SelectNoRecordFromCharacteristicActionValuesWorkOrderTemplateTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Characteristic Action Values Work Order Template Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Characteristic Action Values Work Order Template Table Records");
                Task.Delay(8000).Wait();
            });
        }


              public void VerifyPointValues() =>
        AllureLogger.LogStep("I verify Point values", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Point field using its CSS selector
                   var pointField = driver.FindElement(
                        By.CssSelector("input[id='mb6ac736-tb'][role='textbox']")
                   );

                   // Get the actual Point field value dynamically
                   string pointValue = pointField.GetAttribute("value");

                   // Print the retrieved Point value
                   Console.WriteLine($"Actual Point Value: {pointValue}");

                  // Verify the Point field is not empty or null
                  if (string.IsNullOrWhiteSpace(pointValue))
                  {
                       throw new Exception("Point field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Point field value verified successfully. Value: {pointValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Point field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });

         public void VerifyMeterType() =>
        AllureLogger.LogStep("I verify Meter Type", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Meter Type field using its CSS selector
                   var meterTypeField = driver.FindElement(
                        By.CssSelector("input[datatype='1'][aria-readonly='true'][maxlength='25'][role='textbox']")
                   );

                   // Get the actual Meter Type field value dynamically
                   string meterTypeValue = meterTypeField.GetAttribute("value");

                   // Print the retrieved Meter Type value
                   Console.WriteLine($"Actual Meter Type Value: {meterTypeValue}");

                  // Verify the Meter Type field is not empty or null
                  if (string.IsNullOrWhiteSpace(meterTypeValue))
                  {
                       throw new Exception("Meter Type field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Meter Type field value verified successfully. Value: {meterTypeValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Meter Type field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });

         public void VerifyCharacteristicActionValues() =>
        AllureLogger.LogStep("I verify Characteristic Action Values", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Characteristic Action Values field using its CSS selector
                   var characteristicActionValuesField = driver.FindElement(
                        By.CssSelector("input[id$='_tdrow_[C:1]_txt-tb[R:0]'][role='textbox'][maxlength='254']")
                   );

                   // Get the actual Characteristic Action Values field value dynamically
                   string pointValue = characteristicActionValuesField.GetAttribute("value");

                   // Print the retrieved Point value
                   Console.WriteLine($"Actual Characteristic Action Values Value: {pointValue}");

                  // Verify the Point field is not empty or null
                  if (string.IsNullOrWhiteSpace(pointValue))
                  {
                       throw new Exception("Characteristic Action Values field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Characteristic Action Values field value verified successfully. Value: {pointValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Characteristic Action Values field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });

         public void TakeScreenshotOfCreateACharacteristicCMPTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP16SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP16SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP16SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Delete Characteristic CMP POM Step Definitions



         public void FilterMeasurePointDetails(string Point, string Description) =>
       AllureLogger.LogStep(
            $"I filter Points = Points '{Point}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By PointFilterLocator = By.CssSelector(
                "input[id$='_tfrow_[C:1]_txt-tb'][datatype='1'][class~='tablefilterfield']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input[id$='_tfrow_[C:2]_txt-tb'][datatype='0'][class~='tablefilterfield']");

                IWebElement PointFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(PointFilterLocator));

                PointFilter.Click();
                PointFilter.SendKeys(Keys.Control + "a");
                PointFilter.SendKeys(Keys.Delete);
                PointFilter.SendKeys(Point);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                DescriptionFilter.SendKeys(Keys.Enter);
                Task.Delay(5000).Wait();
            });

        public void SelectNoRecordFromMeasurePointTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Measure Point Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Measure Point Table Records");
                Task.Delay(3000).Wait();
            });
        }

         public void TakeScreenshotOfDeleteCharacteristicCMPTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP16SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP16SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP16SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });








        // Enter Readings directly to a CMP POM Step Definitions



         public void TakeScreenshotOfCreateACharacteristicCMPTestScenarioOne() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP17SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP17SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP17SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



         public void SelectNewRowUnderMeasurementsSection() =>
        AllureLogger.LogStep("I select New Row under Measurements section", () =>
        {
            SafeActions.Click(
                driver,
                By.CssSelector("button[id='me58dffd4_bg_button_addrow-pb']"),
                "I select New Row under Measurements section"
            );
        });


          public void OpenSelectValueLookupOfObservationField() =>
       AllureLogger.LogStep("I open Select Value lookup of Observation field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("#md9e297c9-img"),
               "I open Select Value lookup of Observation field");
               Task.Delay(3000).Wait();
       });

        public void SelectNoRecordFromObservationTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Observation Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Observation Table Records");
                Task.Delay(3000).Wait();
            });
        }


          public void VerifyReadings() =>
        AllureLogger.LogStep("I verify Readings", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                // Find the Readings field using its CSS selector
                var ReadingsField = driver.FindElement(
                        By.CssSelector("input[id$='_tdrow_[C:3]_txt-tb[R:0]'][datatype='0'][aria-required='true'][maxlength='254']")
                   );

                // Get the actual Readings field value dynamically
                string ReadingsValue = ReadingsField.GetAttribute("value");

                // Print the retrieved Readings value
                Console.WriteLine($"Actual Readings Value: {ReadingsValue}");

                  // Verify the Point field is not empty or null
                  if (string.IsNullOrWhiteSpace(ReadingsValue))
                  {
                       throw new Exception("Readings field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Readings field value verified successfully. Value: {ReadingsValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Readings field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });


          public void VerifyMeasurementDate() =>
        AllureLogger.LogStep("I verify Measurement Date", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Measurement Date field using its CSS selector
                   var MeasurementDateField = driver.FindElement(
                        By.CssSelector("input[id$='_tdrow_[C:1]_txt-tb[R:0]'][datatype='4'][popuptype='ibm.tivoli.mbs.dijit.DateTimeCalendar']")
                   );

                   // Get the actual Measurement Date field value dynamically
                   string MeasurementDateValue = MeasurementDateField.GetAttribute("value");

                   // Print the retrieved Measurement Date value
                   Console.WriteLine($"Actual Measurement Date Value: {MeasurementDateValue}");

                  // Verify the Measurement Date field is not empty or null
                  if (string.IsNullOrWhiteSpace(MeasurementDateValue))
                  {
                       throw new Exception("Measurement Date field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Measurement Date field value verified successfully. Value: {MeasurementDateValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Measurement Date field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });


         public void TakeScreenshotOfEnterReadingsDirectlyToACMPTestScenarioTwo() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP17SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP17SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP17SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


         public void TakeScreenshotOfEnterReadingsDirectlyToACMPTestScenarioThree() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP17SC03", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP17SC03.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP17SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // View and Manage Downtime against an Asset POM Step Definitions



         public void TakeScreenshotOfCreateAnAssetTestScenarioOne() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP18SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP18SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP18SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


           public void ReportDowntime() =>
        AllureLogger.LogStep("I select Report Downtime", () =>
        {
            SafeActions.Click(
                driver,
                By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Report Downtime']]"),
                "I select Report Downtime");
                 Task.Delay(5000).GetAwaiter().GetResult();
        });

           public void PressOKDialogButtonOfReportDowntime() =>
         AllureLogger.LogStep("I press OK dialog button of Report Downtime", () =>

             SafeActions.Click(driver,
                  By.XPath("//button[@ctype='pushbutton' and normalize-space()='OK']"),
                  "I press OK dialog button of Report Downtime"));


         public void ManageDowntimeHistory() =>
        AllureLogger.LogStep("I select Manage Downtime History", () =>
        {
            SafeActions.Click(
                driver,
                By.XPath("//a[@role='menuitem' and .//span[normalize-space()='Manage Downtime History']]"),
                "I select Manage Downtime History");
                 Task.Delay(5000).GetAwaiter().GetResult();
        });


         public void SelectViewDetailsOfManageDowntimeHistory() =>
       AllureLogger.LogStep("I select View Details of Manage Downtime History", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img.ti[title='View Details'][alt='View Details'][source='img_row_unselect'][id*='_tgdet-ti']"),
               "I select View Details of Manage Downtime History");
               Task.Delay(3000).Wait();
       });

          public void SetStartDateToTomorrowsDate() =>
        AllureLogger.LogStep("Set Start Date to tomorrow's date", () =>
        {
            // Date format expected by the input. Adjust if the control needs a different one.
            string tomorrow = DateTime.Today.AddDays(1).ToString("dd/MM/yy HH:mm:ss");

            var locator = By.CssSelector("input[ctype='textbox'][constraints*='Start Date'][popuptype='ibm.tivoli.mbs.dijit.DateTimeCalendar'][aria-required='true']");
            var dateBox = driver.FindElement(locator);
            dateBox.Clear();
            dateBox.SendKeys(tomorrow);
                     
        });


         public void TakeScreenshotOfManageDowntimeHistoryTestScenarioTwo() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP18SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP18SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP18SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void PressOKDialogButtonOfManageDowntimeHistory() =>
        AllureLogger.LogStep("I press OK dialog button of Manage Downtime History", () =>

            SafeActions.Click(driver,
                 By.XPath("//button[@ctype='pushbutton' and normalize-space()='OK']"),
                 "I press OK dialog button of Manage Downtime History"));

         public void TakeScreenshotOfManageDowntimeHistoryTestScenarioThree() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP18SC03", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP18SC03.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP18SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Update a Location POM Step Definitions





         public void TakeScreenshotOfUpdateALocationTestScenarioOne() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP19SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP19SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP19SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


         public void VerifyLocationTypeHasBeenUpdatedSuccessfully() =>
        AllureLogger.LogStep("I verify Location Type has been updated successfully", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                // Find the Location Type field using its CSS selector
                var locationTypeField = driver.FindElement(
                        By.CssSelector("input[ctype='textbox'][datatype='1'][aria-required='true'][maxlength='16'][fldinfo*='valuelist'][id$='-tb']")
                   );

                // Get the actual Location Type field value dynamically
                string locationTypeValue = locationTypeField.GetAttribute("value");

                // Print the retrieved Location Type value
                Console.WriteLine($"Actual Location Type Value: {locationTypeValue}");

                  // Verify the Location Type field is not empty or null
                  if (string.IsNullOrWhiteSpace(locationTypeValue))
                  {
                       throw new Exception("Location Type field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Location Type field value verified successfully. Value: {locationTypeValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Location Type field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });


         public void TakeScreenshotOfUpdateALocationTestScenarioTwo() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP19SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP19SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP19SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


         public void TakeScreenshotOfUpdateALocationTestScenarioThree() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP19SC03", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP19SC03.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP19SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Create a Characteristic CMP POM Step Definitions



         public void EnterFollowingMeasurePointDetails(string Point, string Description) =>
       AllureLogger.LogStep(
            $"I filter Points = Points '{Point}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By PointFilterLocator = By.CssSelector(
                "input[datatype='1'][aria-required='true'][maxlength='8'][role='textbox']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input[aria-label='Point description']");

                IWebElement PointFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(PointFilterLocator));

                PointFilter.Click();
                PointFilter.SendKeys(Keys.Control + "a");
                PointFilter.SendKeys(Keys.Delete);
                PointFilter.SendKeys(Point);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                Task.Delay(5000).Wait();
            });

          public void SelectNewRowUnderCharacteristicActionValuesSection() =>
        AllureLogger.LogStep("I select New Row under Characteristic Action Values section", () =>

          SafeActions.Click(driver,
              By.XPath("(//button[@ctype='pushbutton' and @control='true' and contains(@id,'_bg_button_addrow-pb') and normalize-space()='New Row'])[1]"),
              "I select New Row under Characteristic Action Values section"));


         public void OpenSelectValueLookupOfValueField() =>
       AllureLogger.LogStep("I open Select Value lookup of Value field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[ev='valuelist'][title='Select Value']"),
               "I open Select Value lookup of Value field");
               Task.Delay(3000).Wait();
       });

        public void SelectNoRecordFromValueTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Value Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Value Table Records");
                Task.Delay(3000).Wait();
            });
        }

         public void DetailMenuOfJobPlanField() =>
          AllureLogger.LogStep("Detail Menu Of Job Plan Field", () =>
              SafeActions.Click(driver, By.CssSelector("img[id='mc42f1053-img'][title='Detail Menu']"),
                             "Detail Menu Of Job Plan Field"));

             public void SelectValueOptionJobPlan() =>
          AllureLogger.LogStep("Select Value Option Job Plan", () =>
               SafeActions.Click(driver, By.XPath("//span[starts-with(@id,'NORMAL_') and normalize-space()='Select Value']"),
                                 "Select Value Option Job Plan"));

        public void SelectNoRecordFromCharacteristicActionValuesJobPlanTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Characteristic Action Values Job Plan Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Characteristic Action Values Job Plan Table Records");
                Task.Delay(3000).Wait();
            });
        }

        public void OpenDetailsMenuLookupOfWorkOrderTemplateField() =>
       AllureLogger.LogStep("I open Details Menu lookup of Work Order Template field", () =>
       {
           SafeActions.Click(
               driver,
               By.CssSelector("img[id='m7b302050-img'][title='Detail Menu'][source='img_menu']"),
               "I open Details Menu lookup of Work Order Template field");
               Task.Delay(3000).Wait();
       });


        public void SelectNoRecordFromCharacteristicActionValuesWorkOrderTemplateTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Characteristic Action Values Work Order Template Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page1_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Characteristic Action Values Work Order Template Table Records");
                Task.Delay(8000).Wait();
            });
        }


              public void VerifyPointValues() =>
        AllureLogger.LogStep("I verify Point values", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Point field using its CSS selector
                   var pointField = driver.FindElement(
                        By.CssSelector("input[id='mb6ac736-tb'][role='textbox']")
                   );

                   // Get the actual Point field value dynamically
                   string pointValue = pointField.GetAttribute("value");

                   // Print the retrieved Point value
                   Console.WriteLine($"Actual Point Value: {pointValue}");

                  // Verify the Point field is not empty or null
                  if (string.IsNullOrWhiteSpace(pointValue))
                  {
                       throw new Exception("Point field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Point field value verified successfully. Value: {pointValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Point field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });

         public void VerifyMeterType() =>
        AllureLogger.LogStep("I verify Meter Type", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Meter Type field using its CSS selector
                   var meterTypeField = driver.FindElement(
                        By.CssSelector("input[datatype='1'][aria-readonly='true'][maxlength='25'][role='textbox']")
                   );

                   // Get the actual Meter Type field value dynamically
                   string meterTypeValue = meterTypeField.GetAttribute("value");

                   // Print the retrieved Meter Type value
                   Console.WriteLine($"Actual Meter Type Value: {meterTypeValue}");

                  // Verify the Meter Type field is not empty or null
                  if (string.IsNullOrWhiteSpace(meterTypeValue))
                  {
                       throw new Exception("Meter Type field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Meter Type field value verified successfully. Value: {meterTypeValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Meter Type field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });

         public void VerifyCharacteristicActionValues() =>
        AllureLogger.LogStep("I verify Characteristic Action Values", () =>
        {
              try
              {
                    // Wait 15 seconds for the page or element to load
                    Task.Delay(15000).Wait();

                   // Find the Characteristic Action Values field using its CSS selector
                   var characteristicActionValuesField = driver.FindElement(
                        By.CssSelector("input[id$='_tdrow_[C:1]_txt-tb[R:0]'][role='textbox'][maxlength='254']")
                   );

                   // Get the actual Characteristic Action Values field value dynamically
                   string pointValue = characteristicActionValuesField.GetAttribute("value");

                   // Print the retrieved Point value
                   Console.WriteLine($"Actual Characteristic Action Values Value: {pointValue}");

                  // Verify the Point field is not empty or null
                  if (string.IsNullOrWhiteSpace(pointValue))
                  {
                       throw new Exception("Characteristic Action Values field is empty or null.");
                  }

                   // Print success message with actual value
                  Console.WriteLine(
                       $"Success: Characteristic Action Values field value verified successfully. Value: {pointValue}"
                  );
                  }
                  catch (NoSuchElementException ex)
                  {
                       Console.WriteLine("Error: Characteristic Action Values field not found - " + ex.Message);
                       throw;
                  }
                  catch (Exception ex)
                  {
                       Console.WriteLine("Error: " + ex.Message);
                       throw;
                  }
        });

         public void TakeScreenshotOfCreateACharacteristicCMPTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP16SC01", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP16SC01.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP16SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Delete Characteristic CMP POM Step Definitions



         public void FilterMeasurePointDetails(string Point, string Description) =>
       AllureLogger.LogStep(
            $"I filter Points = Points '{Point}', Description = '{Description}'",
            () =>
            {
                 WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(50));

                 // Location ID - required field with maximum length of 20
                 By PointFilterLocator = By.CssSelector(
                "input[id$='_tfrow_[C:1]_txt-tb'][datatype='1'][class~='tablefilterfield']");

                 // Description - stable accessible label
                 By DescriptionFilterLocator = By.CssSelector(
                "input[id$='_tfrow_[C:2]_txt-tb'][datatype='0'][class~='tablefilterfield']");

                IWebElement PointFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(PointFilterLocator));

                PointFilter.Click();
                PointFilter.SendKeys(Keys.Control + "a");
                PointFilter.SendKeys(Keys.Delete);
                PointFilter.SendKeys(Point);
                IWebElement DescriptionFilter = wait.Until(
                SeleniumWaits.ElementToBeClickable(DescriptionFilterLocator));
                DescriptionFilter.Click();
                DescriptionFilter.SendKeys(Keys.Control + "a");
                DescriptionFilter.SendKeys(Keys.Delete);
                DescriptionFilter.SendKeys(Description);
                DescriptionFilter.SendKeys(Keys.Enter);
                Task.Delay(5000).Wait();
            });

        public void SelectNoRecordFromMeasurePointTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Measure Point Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Measure Point Table Records");
                Task.Delay(3000).Wait();
            });
        }

         public void TakeScreenshotOfDeleteCharacteristicCMPTestScenario() =>
       AllureLogger.LogStep("Capture Screenshot for GTRUAT-ALM-SP16SC02", () =>
       {
           try
           {
               Task.Delay(5000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTRUAT-ALM-SP16SC02.png";
               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTRUAT-ALM-SP16SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);
               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




















    }
}