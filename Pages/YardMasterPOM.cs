using GTR_AUTOMATED.Utilities;
using GTR_Automated_Tests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System.Text.RegularExpressions;


namespace GTR_AUTOMATED.Pages
{
    
    public sealed class YardMasterPOM
    {
        private readonly IWebDriver driver;
        public YardMasterPOM(IWebDriver drv) => driver = drv;

        /* ---------- Menu navigation ---------- */

        public void OpenGoToMenu() =>
            AllureLogger.LogStep("Open [Go To] menu", () =>
                SafeActions.Click(driver, By.Id("titlebar-tb_gotoButton"),
                                  "Go To button"));

        public void OpenFleetAvailabilityManagementBRDFMenu() =>
           AllureLogger.LogStep("Open Fleet Availability Management(BRDF) Menu", () =>
               SafeActions.Click(driver, By.Id("menu0_BRDF_MODULE_a_tnode"),
                                 "Open Fleet Availability Management(BRDF) Menu"));

        public void OpenDepotManagementBRDF() =>
            AllureLogger.LogStep("Open Depot Management (BRDF)", () =>
                SafeActions.Click(driver,
                    By.Id("menu0_BRDF_MODULE_sub_changeapp_BRDFDM_a_tnode"),
                    "Open Depot Management (BRDF)"));

    


        public void FilterTableYardAsset(string YardAsset) =>
         AllureLogger.LogStep($"I filter table Yard Asset with '{YardAsset}'", () =>
         {
             By filterFieldYardAsset = By.CssSelector("#m6a7dfd2f_tfrow_\\[C\\:1\\]_txt-tb");

             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
             IWebElement YardAssetField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldYardAsset));

             YardAssetField.Click();
             YardAssetField.Clear();
             YardAssetField.SendKeys(YardAsset);
             YardAssetField.SendKeys(Keys.Enter);
             Task.Delay(5000).Wait();
         });

        public void SelectNoRecordYardAssetTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Yard Asset Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Yard Asset Table Records");
           Task.Delay(5000).Wait();
       });

        public void TakeScreenshotOfDepotYardView() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-000-SC00", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-000-SC00.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-000-SC00_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void SetToggleKioskMode()
        {
            AllureLogger.LogStep("I set Toggle Kiosk Mode", () =>
            {
                SafeActions.Click(
                    driver,
                    By.XPath("//td[normalize-space()='Toggle Kiosk Mode']"),
                    "Toggle Kiosk Mode");

                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfKioskMode() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-000-SC01", () =>
        {
           try
           {
              var takescreenshot = new TakeScreenShotPOM(driver);
              string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-000-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
              Console.WriteLine($"Screenshot failed: {ex.Message}");

              // Attempt fallback screenshot on failure
              var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-000-SC01_Failure.png";
              var takescreenshot = new TakeScreenShotPOM(driver);

              takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

              // Optional: Rethrow if test should fail
              throw new Exception("Test failed while taking screenshot.", ex);
           }
        });

        public void SelectToggleVirtualHoldingRoad()
        {
            AllureLogger.LogStep("I select Toggle Virtual Holding Road", () =>
            {
                SafeActions.Click(
                    driver,
                    By.XPath("//td[normalize-space()='Toggle Virtual Holding Road']"),
                    "Toggle Virtual Holding Road");

                Task.Delay(3000).Wait();
            });
        }

        public void TakeScreenshotOfVirtualHoldingRoad() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-000-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-000-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-000-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void SelectReturnToDepotSelector()
        {
            AllureLogger.LogStep("I select Return to Depot Selector", () =>
            {
                var locator = By.XPath("//td[normalize-space()='Return to Depot Selector']");

                SafeActions.Click(
                    driver,
                    locator,
                    "I select Return to Depot Selector");

                Task.Delay(5000).Wait();

                driver.SwitchTo().ActiveElement().SendKeys(Keys.Enter);

                Task.Delay(5000).Wait();
            });
        }

        public void TakeScreenshotOfDepotsAndSidingsTable() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-000-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-000-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-000-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



        public void SelectNoGapOnRoadBlockDiagram(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Gap on Road Block diagram", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

                // ✅ 1. Dynamic Road / Platform locator (from your HTML)
                By roadLocator = By.XPath(
                    "//span[starts-with(@id,'ROAD_') and contains(@id,'_label') and contains(normalize-space(.),'Platform')]"
                );

                // ✅ 2. Find Road element
                var roadElement = wait.Until(
                    SeleniumWaits.ElementExists(roadLocator)
                );

                // ✅ 3. Expand only if collapsed
                if (roadElement.GetAttribute("aria-expanded") != "true")
                {
                    roadElement = wait.Until(
                        SeleniumWaits.ElementToBeClickable(roadLocator)
                    );

                    roadElement.Click();

                    // Wait until expanded
                    wait.Until(d =>
                    {
                        var refreshed = d.FindElement(roadLocator);
                        return refreshed.GetAttribute("aria-expanded") == "true";
                    });
                }

                // ✅ 4. Re-fetch element to avoid stale reference
                roadElement = wait.Until(
                    SeleniumWaits.ElementExists(roadLocator)
                );

                // ✅ 5. Extract dynamic Road ID (e.g. ROAD_19177_label → 19177)
                string roadIdRaw = roadElement.GetAttribute("id");

                var match = Regex.Match(roadIdRaw, @"ROAD_(\d+)");
                if (!match.Success)
                {
                    throw new Exception($"Unable to extract Road ID from: {roadIdRaw}");
                }

                string roadId = match.Groups[1].Value;

                // ✅ 6. Build dynamic Gap locator (your original working structure)
                string gapXpath = $"//*[@id='RAILUNITEMPTY_ROAD_{roadId}_{recordNumber}']/div[1]/span[3]/span[1]";
                By gapLocator = By.XPath(gapXpath);

                // ✅ 7. Wait for Gap element
                var gapElement = wait.Until(
                    SeleniumWaits.ElementToBeClickable(gapLocator)
                );

                // ✅ 8. Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", gapElement);

                // ✅ 9. Click Gap (with fallback)
                try
                {
                    SafeActions.Click(driver, gapLocator, $"Select Gap no {recordNumber}");
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", gapElement);
                }
            });
        }


        public void SelectNoRoad(int recordNumber)
        {
            AllureLogger.LogStep($"I Select first Road", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

                // ✅ 1. Correct selector for ROAD (not unit, not gap)
                By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");

                // ✅ 2. Wait for visible roads and sort visually (left → right)
                var roads = wait.Until(d =>
                {
                    var elements = d.FindElements(roadLocator)
                                    .Where(e => e.Displayed)
                                    .OrderBy(e => e.Location.X)
                                    .ToList();

                    return elements.Count > 0 ? elements : null;
                });

                if (roads == null || roads.Count == 0)
                {
                    throw new Exception("No visible roads found.");
                }

                // ✅ 3. ALWAYS select FIRST road (leftmost)
                var firstRoad = roads[0];

                // ✅ 4. Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'center'});", firstRoad);

                // ✅ 5. Click road
                try
                {
                    firstRoad.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", firstRoad);
                }

                // ✅ 6. Optional wait until selected/expanded
                wait.Until(d =>
                {
                    var refreshed = d.FindElements(roadLocator)
                                     .Where(e => e.Displayed)
                                     .OrderBy(e => e.Location.X)
                                     .FirstOrDefault();

                    if (refreshed == null) return false;

                    return refreshed.GetAttribute("aria-selected") == "true"
                           || refreshed.GetAttribute("aria-expanded") == "true";
                });
            });
        }

        public void AddGapToTheRoad()
        {
            AllureLogger.LogStep("I add Gap to the Road", () =>
            {
                // 1) Locate the road element using the new XPath
                var roadElement = driver.FindElement(
                    By.XPath("//span[starts-with(@id,'RAILUNITEMPTY_ROAD_') and contains(@id,'_label')]")

                );

                // 2) Right-click on the road element
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.ContextClick(roadElement).Perform();

                // 3) Wait for the context menu item "Add Gap" to appear
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                var menuItemLocator = By.XPath("//td[normalize-space()='Add Gap']");
                wait.Until(
                    SeleniumWaits.ElementToBeClickable(menuItemLocator)
                );

                // 4) Click the menu item
                driver.FindElement(menuItemLocator).Click();

                // 5) Optional wait
                Task.Delay(5000).Wait();
            });
        }


        public void EnterGapDetails(string GapMemo, string Poistion) =>
        AllureLogger.LogStep($"I enter Gap Details = '{GapMemo}', Poistion = '{Poistion}'", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

            // Adjust column indexes if needed
            By GapMemoLocator = By.CssSelector("#m113704d9-tb");
            By PoistionLocator = By.CssSelector("#m165ac0c0-tb");

            // Description filter
            IWebElement GapMemoFilter = wait.Until(SeleniumWaits.ElementToBeClickable(GapMemoLocator));
            GapMemoFilter.Click();
            GapMemoFilter.Clear();
            GapMemoFilter.SendKeys(GapMemo);

            // Status filter
            IWebElement PoistionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(PoistionLocator));
            PoistionFilter.Click();
            PoistionFilter.Clear();
            PoistionFilter.SendKeys(Poistion);
            Task.Delay(5000).Wait();

        });


            public void SelectOkDialogButton() =>
         AllureLogger.LogStep("I select ok dialog button", () =>
         {
            By okButtonLocator = By.XPath("//button[contains(@class,'pb') and normalize-space()='OK']");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            IWebElement okButton = wait.Until(
            SeleniumWaits.ElementToBeClickable(okButtonLocator));

            okButton.Click();
         });




        public void TakeScreenshotOfGapAddedToTheRoad() =>
      AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-001-SC01", () =>
      {
          try
          {
              var takescreenshot = new TakeScreenShotPOM(driver);
              string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-001-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);
          }
          catch (Exception ex)
          {
              Console.WriteLine($"Screenshot failed: {ex.Message}");

              // Attempt fallback screenshot on failure
              var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-001-SC01_Failure.png";
              var takescreenshot = new TakeScreenShotPOM(driver);

              takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

              // Optional: Rethrow if test should fail
              throw new Exception("Test failed while taking screenshot.", ex);
          }
      });


        public void ViewGapDetails()
        {
            AllureLogger.LogStep("I View Gap details", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // 1) Wait for element to exist
                var gapLocator = By.XPath("//span[starts-with(@id,'GAP_ROAD_') and contains(@id,'_label')]");

                var gapElement = wait.Until(
                    SeleniumWaits.ElementExists(gapLocator)
                );

                // 2) Ensure it's interactable
                wait.Until(d => gapElement.Displayed && gapElement.Enabled);

                // 3) Right-click
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToElement(gapElement).ContextClick(gapElement).Perform();

                // 4) Wait for menu
                var menuLocator = By.XPath("//td[normalize-space()='View Info']");

                var menuItem = wait.Until(
                    SeleniumWaits.ElementToBeClickable(menuLocator)
                );

                // 5) Click menu
                menuItem.Click();
                Task.Delay(5000).Wait();
            });
        }


        public void TakeScreenshotOfViewedGapDetailsOne() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-001-SC02", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-001-SC02.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-001-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void ClickOKDialogButton()
        {
            AllureLogger.LogStep("I click OK dialog button", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.CssSelector("#m2c07bc9e-pb"),
                    "I click OK dialog button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }

        public void DeleteGap()
        {
            AllureLogger.LogStep("I delete Gap", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // 1) Locate Gap element
                var gapLocator = By.XPath(
                    "(//span[starts-with(@id,'GAP_ROAD_') and contains(@id,'_label')])[1]");

                var gapElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(gapLocator));

                // 2) Scroll Gap into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block: 'center', inline: 'center'});",
                    gapElement);

                Task.Delay(1000).Wait();

                // 3) Re-find Gap element after scroll
                gapElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(gapLocator));

                // 4) Right-click Gap
                try
                {
                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(gapElement)
                        .ContextClick(gapElement)
                        .Perform();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var event = new MouseEvent('contextmenu', {
                    bubbles: true,
                    cancelable: true,
                    view: window,
                    button: 2
                });
                arguments[0].dispatchEvent(event);
            ", gapElement);
                }

                Task.Delay(1000).Wait();

                // 5) Locate Delete menu item using provided element
                var deleteMenuItem = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Delete']");

                var deleteElement = wait.Until(d =>
                {
                    var elements = d.FindElements(deleteMenuItem);

                    return elements.FirstOrDefault(e =>
                        e.Displayed &&
                        e.Text.Trim().Equals("Delete", StringComparison.OrdinalIgnoreCase));
                });

                if (deleteElement == null)
                {
                    throw new NoSuchElementException("Delete menu item was not visible after right-click.");
                }

                // 6) Move to Delete option and click
                try
                {
                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(deleteElement)
                        .Click(deleteElement)
                        .Perform();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();",
                        deleteElement);
                }

                Task.Delay(12000).Wait();
            });
        }

        public void TakeScreenshotOfDeletedGap() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-001-SC03", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-001-SC03.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-001-SC03_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Depot View Tab - Adding and Removing a Block on a Road POM Steps



        public void AddBlockToTheRoad(int gapIndex = 1)
        {
            AllureLogger.LogStep($"I add Block to the Road", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

                // 1) Find the Road / Platform node dynamically
                By roadLocator = By.XPath(
                    "//span[starts-with(@id,'ROAD_') and contains(@id,'_label') and contains(normalize-space(.),'Platform')]"
                );

                var roadElement = wait.Until(
                    SeleniumWaits.ElementExists(roadLocator)
                );

                // 2) Expand Road / Platform if collapsed
                if (roadElement.GetAttribute("aria-expanded") != "true")
                {
                    roadElement = wait.Until(
                        SeleniumWaits.ElementToBeClickable(roadLocator)
                    );

                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});", roadElement);

                    roadElement.Click();

                    wait.Until(d =>
                    {
                        var refreshedRoad = d.FindElement(roadLocator);
                        return refreshedRoad.GetAttribute("aria-expanded") == "true";
                    });
                }

                // 3) Re-fetch road element after expansion
                roadElement = wait.Until(
                    SeleniumWaits.ElementExists(roadLocator)
                );

                // 4) Extract Road ID from ROAD_19177_label
                string roadIdAttribute = roadElement.GetAttribute("id");
                var roadMatch = Regex.Match(roadIdAttribute, @"ROAD_(\d+)_label");

                if (!roadMatch.Success)
                {
                    throw new Exception($"Unable to extract Road ID from element id: {roadIdAttribute}");
                }

                string roadId = roadMatch.Groups[1].Value;

                // 5) Build dynamic Gap container locator
                // This follows your original working DOM pattern, but makes roadId dynamic
                string gapClickableXpath =
                    $"//*[@id='RAILUNITEMPTY_ROAD_{roadId}_{gapIndex}']/div[1]/span[3]/span[1]";

                By gapLocator = By.XPath(gapClickableXpath);

                var gapElement = wait.Until(
                    SeleniumWaits.ElementExists(gapLocator)
                );

                // 6) Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", gapElement);

                // 7) Right-click gap element
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToElement(gapElement)
                       .Pause(TimeSpan.FromMilliseconds(500))
                       .ContextClick(gapElement)
                       .Perform();

                // 8) Wait for "Add Block" menu item
                By menuItemLocator = By.XPath("//td[normalize-space()='Add Block']");

                var menuItem = wait.Until(
                    SeleniumWaits.ElementToBeClickable(menuItemLocator)
                );

                // 9) Click menu item
                try
                {
                    menuItem.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", menuItem);
                }

                Task.Delay(3000).Wait();
            });
        }


        public void EnterBlockDetails(string Memo, string Poistion) =>
        AllureLogger.LogStep($"I enter Gap Details = '{Memo}', Poistion = '{Poistion}'", () =>
        {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Adjust column indexes if needed
                By MemoLocator = By.CssSelector("#md64503f4-tb");
                By PoistionLocator = By.CssSelector("#md128c7ed-tb");

               // Description filter
                IWebElement MemoFilter = wait.Until(SeleniumWaits.ElementToBeClickable(MemoLocator));
                MemoFilter.Click();
                MemoFilter.Clear();
                MemoFilter.SendKeys(Memo);

                // Status filter
                IWebElement PoistionFilter = wait.Until(SeleniumWaits.ElementToBeClickable(PoistionLocator));
                PoistionFilter.Click();
                PoistionFilter.Clear();
                PoistionFilter.SendKeys(Poistion);
                Task.Delay(5000).Wait();

        });


        public void SelectDialogOkButton()
        {
            AllureLogger.LogStep("I select dialog ok button", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#md23cb50f-pb"),
                    "I select dialog ok button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(8000).Wait();
            });
        }


        public void TakeScreenshotOfBlockAddedToTheRoad() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-002-SC01", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-002-SC01.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-002-SC01_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void ViewBlockDetails()
        {
            AllureLogger.LogStep("I View Block details", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var blockLocator = By.CssSelector("#BLOCK_ROAD_19177_1_label");
                var menuLocator = By.XPath("//td[normalize-space()='View Info']");

                int attempts = 0;

                while (attempts < 3)
                {
                    try
                    {
                        // 1) Re-locate block element every time (IMPORTANT)
                        var blockElement = wait.Until(
                            SeleniumWaits.ElementToBeClickable(blockLocator)
                        );

                        // 2) Right-click
                        var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                        actions.MoveToElement(blockElement).ContextClick(blockElement).Perform();

                        // 3) Re-locate menu after opening (IMPORTANT)
                        var menuItem = wait.Until(
                            SeleniumWaits.ElementToBeClickable(menuLocator)
                        );

                        // 4) Click View Info
                        menuItem.Click();

                        return; // success, exit method
                    }
                    catch (StaleElementReferenceException)
                    {
                        attempts++;
                    }
                    catch (ElementClickInterceptedException)
                    {
                        attempts++;
                    }
                    Task.Delay(8000).Wait();
                }

                throw new Exception("Failed to click 'View Info' after multiple attempts.");
                
            });
        }


        public void TakeScreenshotOfViewedBlockDetails() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-002-SC02", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-002-SC02.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-002-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });

        public void DeleteBlock()
        {
            AllureLogger.LogStep("I delete Block", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // 1) Locate the Block element
                var blockLocator = By.XPath(
                    "(//span[contains(@class,'brdfYardAssetLabel') and contains(normalize-space(.),'Block')])[1]");

                var blockElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(blockLocator));

                // 2) Scroll Block into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block: 'center', inline: 'center'});",
                    blockElement);

                Task.Delay(1000).Wait();

                // 3) Re-find element after scroll
                blockElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(blockLocator));

                // 4) Right-click on Block
                try
                {
                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(blockElement)
                        .ContextClick(blockElement)
                        .Perform();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var event = new MouseEvent('contextmenu', {
                    bubbles: true,
                    cancelable: true,
                    view: window,
                    button: 2
                });
                arguments[0].dispatchEvent(event);
            ", blockElement);
                }

                Task.Delay(1000).Wait();

                // 5) Locate Delete menu item using provided element
                var deleteMenuLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Delete']");

                var deleteElement = wait.Until(d =>
                {
                    var elements = d.FindElements(deleteMenuLocator);

                    return elements.FirstOrDefault(e =>
                        e.Displayed &&
                        e.Text.Trim().Equals("Delete", StringComparison.OrdinalIgnoreCase));
                });

                if (deleteElement == null)
                {
                    throw new NoSuchElementException("Delete menu item was not visible after right-click.");
                }

                // 6) Click Delete
                try
                {
                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(deleteElement)
                        .Click(deleteElement)
                        .Perform();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();",
                        deleteElement);
                }

                Task.Delay(12000).Wait();
            });
        }


        public void TakeScreenshotOfDeletedBlock() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-002-SC03", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-002-SC03.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-002-SC03_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });





        //Depot View Tab -  Block all the roads in a Depot (Emergency) POM STEPS


        public void SelectDepotMenuOptionChangeStatus()
        {
            AllureLogger.LogStep("I select Allocate Departure Timetable", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists
                wait.Until(d => d.FindElements(By.CssSelector("#depotMenuTrigger")).Count > 0);

                // Get the first visible action menu
                var actionMenus = driver.FindElements(By.CssSelector("#depotMenuTrigger"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Change Status" option
                var changeStatusOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']")));

                // Click the option
                changeStatusOption.Click();

                // Wait for menu to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']")));
            });
        }

        public void SelectDepotMenuOption()
        {
            AllureLogger.LogStep("I select Depot Menu Option", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                    var locator = By.Id("depotMenuTrigger");

                    var element = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(locator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (element == null)
                    {
                        throw new Exception("Failure: Depot Menu trigger not found.");
                    }

                    try
                    {
                        element.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback (handles Dojo overlays)
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Depot Menu was not clickable within timeout.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
            });
        }

        public void SelectChangeStatus()
        {
            AllureLogger.LogStep("I Select Change Status", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                    var locator = By.XPath(
                        "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']");

                    var element = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(locator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (element == null)
                    {
                        throw new Exception("Failure: Change Status menu item not found.");
                    }

                    try
                    {
                        element.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback for Dojo menu issues
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    }

                    // ✅ Wait until menu disappears (action completed)
                    wait.Until(drv => drv.FindElements(locator).Count == 0);
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Change Status menu item was not clickable within timeout.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
                Task.Delay(5000).Wait();
            });
        }

           public void EnterMemo(string memo) =>
        AllureLogger.LogStep($"I enter Memo = '{memo}'", () =>
        {
              try
              {
                   var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                   var locator = By.CssSelector("#mc3b9dd33-tb");

                   var element = wait.Until(drv =>
                   {
                       var elements = drv.FindElements(locator);
                       return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                   });

                   if (element == null)
                   {
                        throw new Exception("Failure: Memo input field is not available.");
                   }

                    element.Click();
                    element.Clear();
                    element.SendKeys(memo);

                   // ✅ Optional: ensure text is entered (useful for flaky Dojo inputs)
                   wait.Until(drv => element.GetAttribute("value") == memo);
                   }
                   catch (WebDriverTimeoutException)
                   {
                       throw new Exception("Failure: Memo field was not interactable within timeout.");
                   }
                   catch (Exception ex)
                   {
                       Console.WriteLine("❌ Error: " + ex.Message);
                       throw;
                   }
        });

        public void SelectStatusAsBLOCKED()
        {
            AllureLogger.LogStep("I select Status as BLOCKED", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                    // ✅ Step 1: Click dropdown safely
                    var dropdownLocator = By.Id("m8b0ad9f-img");

                    var dropdown = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(dropdownLocator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (dropdown == null)
                        throw new Exception("Failure: Status dropdown not found.");

                    try
                    {
                        dropdown.Click();
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", dropdown);
                    }

                    // ✅ Step 2: Use your exact element (span) but make it robust
                    var optionLocator = By.XPath(
                        "//span[normalize-space()='Blocked (BLOCKED)']");

                    var blockedOption = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(optionLocator);
                        return elements.FirstOrDefault(e => e.Displayed);
                    });

                    if (blockedOption == null)
                        throw new Exception("Failure: BLOCKED option not found in dropdown.");

                    try
                    {
                        blockedOption.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback for Dojo menu
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", blockedOption);
                    }

                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Unable to select BLOCKED status within timeout.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
                Task.Delay(5000).Wait();
            });
        }



        public void PressOKDialogButton()
        {
            AllureLogger.LogStep("I press OK dialog button", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                    var locator = By.CssSelector("#m3090fd36-pb");

                    var element = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(locator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (element == null)
                    {
                        throw new Exception("Failure: OK button not found in dialog.");
                    }

                    try
                    {
                        element.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback (important for Dojo dialog buttons)
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    }

                    // ✅ Wait for dialog to disappear (critical stability fix)
                    wait.Until(drv =>
                        drv.FindElements(locator).Count == 0);

                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: OK button was not clickable or dialog did not close.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
                Task.Delay(12000).Wait();
            });
        }



         public void TakeScreenshotOfBlockedRoads() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-003-SC01", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-003-SC01.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-003-SC01_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });

        public void ChangeStatus()
        {
            AllureLogger.LogStep("I change Status", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

                    var locator = By.XPath(
                        "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']");

                    var element = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(locator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (element == null)
                    {
                        throw new Exception("Failure: Change Status element not found.");
                    }

                    try
                    {
                        element.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback for Dojo menu
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Change Status element was not clickable within timeout.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
            });
        }


        public void SelectStatusAsACTIVE()
        {
            AllureLogger.LogStep("I select Status as ACTIVE", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

                    // ✅ Step 1: Click dropdown
                    var dropdownLocator = By.Id("m8b0ad9f-img");

                    var dropdown = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(dropdownLocator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (dropdown == null)
                        throw new Exception("Failure: Status dropdown not found.");

                    try
                    {
                        dropdown.Click();
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", dropdown);
                    }

                    // ✅ Step 2: Select Active (ACTIVE) using span element (stable)
                    var optionLocator = By.XPath(
                        "//span[normalize-space()='Active (ACTIVE)']");

                    var activeOption = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(optionLocator);
                        return elements.FirstOrDefault(e => e.Displayed);
                    });

                    if (activeOption == null)
                        throw new Exception("Failure: ACTIVE option not found in dropdown.");

                    try
                    {
                        activeOption.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback for Dojo menu
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", activeOption);
                        Task.Delay(3000).Wait();
                    }

                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Unable to select ACTIVE status within timeout.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
            });
        }


            public void EnterMemoDetails(string memo) =>
         AllureLogger.LogStep($"I enter Memo Details = '{memo}'", () =>
         {
               try
               {
                   var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                   var locator = By.CssSelector("#mc3b9dd33-tb");

                   IWebElement element = null;

                   wait.Until(drv =>
                   {
                        try
                        {
                            var elements = drv.FindElements(locator);
                            element = elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                            return element != null;
                        }
                        catch (StaleElementReferenceException)
                        {
                           return false;
                        }
               });

                        if (element == null)
                        {
                            throw new Exception("Failure: Memo input field is not available.");
                        }

                        try
                        {
                            element.Click();
                            element.Clear();
                            element.SendKeys(memo);
                            }
                            catch (StaleElementReferenceException)
                            {
                            // Re-find and retry once if field refreshes
                                 element = wait.Until(drv =>
                                 {
                                    var elements = drv.FindElements(locator);
                                    return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                                 });

                                 if (element == null)
                                 {
                                    throw new Exception("Failure: Memo input field became stale and could not be re-located.");
                                 }

                                     element.Click();
                                     element.Clear();
                                    element.SendKeys(memo);
                            }

                                 // ✅ Re-locate when validating to avoid stale reference
                        wait.Until(drv =>
                        {
                             try
                             {
                                 var current = drv.FindElements(locator)
                                 .FirstOrDefault(e => e.Displayed && e.Enabled);

                                  return current != null && current.GetAttribute("value")?.Trim() == memo;
                             }
                                 catch (StaleElementReferenceException)
                                 {
                                    return false;
                                 }
                        });
                                 }
                                 catch (WebDriverTimeoutException)
                                 {
                                    throw new Exception("Failure: Memo field was not interactable within timeout.");
                                 }
                                 catch (Exception ex)
                                 {
                                     Console.WriteLine("❌ Error: " + ex.Message);
                                     throw;
                                 }
         });



         public void TakeScreenshotOfUnBlockedRoads() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-003-SC02", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-003-SC02.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-003-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });





        // Depot View Tab - Block an Entire Road in Depot POM STEPS



        public void AddRoadAttribute()
        {
            AllureLogger.LogStep("I Add Road Attribute", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

                // ✅ 1. Correct ROAD locator (dynamic)
                By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");

                // ✅ 2. Get first visible road (leftmost)
                var roadElement = wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    return roads.Count > 0 ? roads[0] : null;
                });

                if (roadElement == null)
                {
                    throw new Exception("Road element not found.");
                }

                // ✅ 3. Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'center'});", roadElement);

                // ✅ 4. Right-click on ROAD
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToElement(roadElement)
                       .ContextClick(roadElement)
                       .Perform();

                // ✅ 5. Wait for context menu item
                By menuItemLocator = By.XPath("//td[normalize-space()='Add Road Attribute']");

                var menuItem = wait.Until(
                    SeleniumWaits.ElementToBeClickable(menuItemLocator)
                );

                // ✅ 6. Click menu item (safe click)
                try
                {
                    menuItem.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", menuItem);
                }

                // ✅ 7. Optional wait
                Task.Delay(3000).Wait();
            });
        }



        public void SelectNewRowButtonUnderFleetAvailabilityAttributes()
        {
            AllureLogger.LogStep("I select New Row button under Fleet Availability Attributes", () =>
            {
                
                SafeActions.Click(driver,
                    By.Id("mfbfe1f43_bg_button_addrow-pb"),
                    "I select New Row button under Fleet Availability Attributes");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectValueLookupOfAttributeField()
        {
            AllureLogger.LogStep("I  select Value lookup of Attribute field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m9d41a70b-img"),
                    "I  select Value lookup of Attribute field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void FilterAttributes(string Attributes) =>
         AllureLogger.LogStep($"I filter table Attributes with '{Attributes}'", () =>
         {
             By filterFieldAttributes = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
             IWebElement AttributesField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldAttributes));

             AttributesField.Click();
             AttributesField.Clear();
             AttributesField.SendKeys(Attributes);
             AttributesField.SendKeys(Keys.Enter);
             Task.Delay(5000).Wait();
         });


        public void SelectNoRecordAttributeTableRecords(int recordNumber)
        {
            AllureLogger.LogStep($"I Select No {recordNumber} Record From Attribute Table Records", () =>
            {
                // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
                int zeroBasedIndex = recordNumber - 1;

                // Build dynamic Id selector by replacing the row index [R:x]
                string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

                SafeActions.Click(driver, By.Id(selector),
                    $"I Select No {recordNumber} Record From Attribute Table Records");
            });

        }


        public void ClickOKDialogButtonOfAttributeDropdownList()
        {
            AllureLogger.LogStep("I click OK dialog button of Attribute dropdown list", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mf65f057d-pb"),
                    "I click OK dialog button of Attribute dropdown list");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(25000).Wait();
            });
        }
              

        public void TakeScreenshotOfBlockedRoadAddedToTheRoad() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-004-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-004-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-004-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectBlockedRoad()
        {
            AllureLogger.LogStep("I Select Blocked road", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));

                // 1. Locate ROAD elements dynamically
                By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");

                // 2. Get the first visible road (leftmost)
                var roadElement = wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    return roads.Count > 0 ? roads[0] : null;
                });

                if (roadElement == null)
                {
                    throw new Exception("Road element not found.");
                }

                // 3. Scroll road into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center', inline: 'center' });",
                    roadElement);

                // 4. Click road
                try
                {
                    roadElement.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", roadElement);
                }

                // 5. Optional: wait until road is selected or expanded
                wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    if (roads.Count == 0)
                        return false;

                    var refreshedRoad = roads[0];

                    var ariaSelected = refreshedRoad.GetAttribute("aria-selected");
                    var ariaExpanded = refreshedRoad.GetAttribute("aria-expanded");

                    return string.Equals(ariaSelected, "true", StringComparison.OrdinalIgnoreCase)
                           || string.Equals(ariaExpanded, "true", StringComparison.OrdinalIgnoreCase);
                });
            });
        }


        public void DeleteRoadAttribute()
        {
            AllureLogger.LogStep("I Delete Road Attribute", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(
                    typeof(StaleElementReferenceException),
                    typeof(NoSuchElementException),
                    typeof(ElementClickInterceptedException)
                );

                // 1. Locate first visible ROAD
                By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");

                var roadElement = wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    return roads.Count > 0 ? roads.First() : null;
                });

                if (roadElement == null)
                {
                    throw new Exception("Road element not found.");
                }

                // 2. Scroll road into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center', inline: 'center' });",
                    roadElement);

                // 3. Click once to focus/select the road first
                try
                {
                    roadElement.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", roadElement);
                }

                // 4. Re-locate road after focus/select to avoid stale DOM
                roadElement = wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    return roads.Count > 0 ? roads.First() : null;
                });

                // 5. Right-click the road
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToElement(roadElement)
                       .Pause(TimeSpan.FromMilliseconds(500))
                       .ContextClick(roadElement)
                       .Perform();

                // 6. Wait for Add Road Attribute menu item to become visible
                By addRoadAttributeLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Add Road Attribute']"
                );

                var addRoadAttributeMenu = wait.Until(d =>
                {
                    var items = d.FindElements(addRoadAttributeLocator)
                                 .Where(e => e.Displayed)
                                 .ToList();

                    return items.Count > 0 ? items.First() : null;
                });

                if (addRoadAttributeMenu == null)
                {
                    throw new Exception("'Add Road Attribute' menu item was not found after right-click.");
                }

                // 7. Scroll the menu item into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center', inline: 'center' });",
                    addRoadAttributeMenu);

                // 8. Click Add Road Attribute using multiple fallbacks
                bool addClicked = false;

                try
                {
                    addRoadAttributeMenu.Click();
                    addClicked = true;
                }
                catch
                {
                    // ignore and try next approach
                }

                if (!addClicked)
                {
                    try
                    {
                        new OpenQA.Selenium.Interactions.Actions(driver)
                            .MoveToElement(addRoadAttributeMenu)
                            .Pause(TimeSpan.FromMilliseconds(200))
                            .Click()
                            .Perform();

                        addClicked = true;
                    }
                    catch
                    {
                        // ignore and try JS
                    }
                }

                if (!addClicked)
                {
                    try
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", addRoadAttributeMenu);
                        addClicked = true;
                    }
                    catch
                    {
                        // ignore
                    }
                }

                if (!addClicked)
                {
                    throw new Exception("Unable to click 'Add Road Attribute' after right-click.");
                }

                // 9. Wait for popup/grid to appear
                By deleteIconLocator = By.XPath("//*[self::img or self::span][contains(@id,'toggleimage')]");

                var deleteIcon = wait.Until(d =>
                {
                    var icons = d.FindElements(deleteIconLocator)
                                 .Where(e => e.Displayed && e.Enabled)
                                 .ToList();

                    return icons.Count > 0 ? icons.First() : null;
                });

                if (deleteIcon == null)
                {
                    throw new Exception("Delete icon not found after opening 'Add Road Attribute'.");
                }

                // 10. Scroll delete icon into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({ block: 'center', inline: 'center' });",
                    deleteIcon);

                // 11. Click delete icon
                try
                {
                    deleteIcon.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", deleteIcon);
                }
            });
        }


        public void TakeScreenshotOfDeletedBlockedRoad() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-004-SC02", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-004-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-004-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });



        // Depot View Tab - Add Attributes to the Road POM STEPS



          public void TakeScreenshotOfLowSpeedAttribute() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-005-SC01", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-005-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-005-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });

         public void TakeScreenshotOfDeletedLowSpeedAttribute() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-005-SC02", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-005-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-005-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });





        // Depot View Tab - Add Attributes to the Block POM STEPS



        public void AddRoadComment()
        {
            AllureLogger.LogStep("I Add Road Comment", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(
                    typeof(StaleElementReferenceException),
                    typeof(NoSuchElementException),
                    typeof(ElementClickInterceptedException)
                );

                // ✅ 1. Locate ROAD dynamically
                By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");

                var roadElement = wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    return roads.Count > 0 ? roads.First() : null;
                });

                if (roadElement == null)
                    throw new Exception("Road element not found.");

                // ✅ 2. Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", roadElement);

                // ✅ 3. Click once to focus (IMPORTANT for context menu)
                try
                {
                    roadElement.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", roadElement);
                }

                // ✅ 4. Right-click ROAD
                var actions = new Actions(driver);
                actions.MoveToElement(roadElement)
                       .Pause(TimeSpan.FromMilliseconds(500))
                       .ContextClick(roadElement)
                       .Perform();

                // ✅ 5. Locate "Add Comment" menu item (visibility based)
                By menuLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Add Comment']"
                );

                var menuItem = wait.Until(d =>
                {
                    var items = d.FindElements(menuLocator)
                                 .Where(e => e.Displayed)
                                 .ToList();

                    return items.Count > 0 ? items.First() : null;
                });

                if (menuItem == null)
                    throw new Exception("'Add Comment' menu item not found after right-click.");

                // ✅ 6. Scroll menu into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", menuItem);

                // ✅ 7. Click menu item (robust approach)
                bool clicked = false;

                try
                {
                    menuItem.Click();
                    clicked = true;
                }
                catch { }

                if (!clicked)
                {
                    try
                    {
                        new Actions(driver)
                            .MoveToElement(menuItem)
                            .Click()
                            .Perform();
                        clicked = true;
                    }
                    catch { }
                }

                if (!clicked)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", menuItem);
                    clicked = true;
                }

                if (!clicked)
                    throw new Exception("Failed to click 'Add Comment' menu item.");
            });
        }

        public void EnterComment(string Comment) =>
        AllureLogger.LogStep($"I enter Comment '{Comment}'", () =>
        {
            By filterFieldComment = By.CssSelector("#m2ebc32e0-ta");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement CommentField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldComment));

            CommentField.Click();
            CommentField.Clear();
            CommentField.SendKeys(Comment);
            Task.Delay(3000).Wait();
        });


        public void ClickOKDialogButtonOfAddCommentDialog()
        {
            AllureLogger.LogStep("I click OK dialog button of Add Comment dialog", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#m6e123afd-pb"),
                    "I click OK dialog button of Add Comment dialog");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(10000).Wait();
            });
        }


        public void TakeScreenshotOfAddedComment() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-006-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-006-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-006-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);

           }
       });


        public void ModifyRoadComment()
        {
            AllureLogger.LogStep("I Modify Road Comment", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                    wait.IgnoreExceptionTypes(
                        typeof(StaleElementReferenceException),
                        typeof(NoSuchElementException),
                        typeof(ElementClickInterceptedException)
                    );

                    By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");
                    By menuLocator = By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Add Comment']");

                    IWebElement GetFirstVisible(By locator)
                    {
                        return wait.Until(d =>
                        {
                            var elements = d.FindElements(locator)
                                            .Where(e => e.Displayed)
                                            .OrderBy(e => e.Location.X)
                                            .ToList();

                            return elements.Count > 0 ? elements.First() : null;
                        });
                    }

                    // ✅ 1. Find road
                    var roadElement = GetFirstVisible(roadLocator);

                    if (roadElement == null)
                        throw new Exception("Failure: Road element not found.");

                    // ✅ 2. Scroll into view
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});", roadElement);

                    // ✅ 3. Click once to focus
                    try
                    {
                        roadElement.Click();
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", roadElement);
                    }

                    // ✅ 4. Re-find ROAD before right-click (important stale fix)
                    roadElement = GetFirstVisible(roadLocator);

                    if (roadElement == null)
                        throw new Exception("Failure: Road element became unavailable before right-click.");

                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});", roadElement);

                    // ✅ 5. Right-click ROAD with retry + JS fallback
                    bool contextClicked = false;

                    try
                    {
                        new Actions(driver)
                            .MoveToElement(roadElement)
                            .Pause(TimeSpan.FromMilliseconds(300))
                            .ContextClick(roadElement)
                            .Perform();

                        contextClicked = true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        roadElement = GetFirstVisible(roadLocator);

                        if (roadElement != null)
                        {
                            new Actions(driver)
                                .MoveToElement(roadElement)
                                .Pause(TimeSpan.FromMilliseconds(300))
                                .ContextClick(roadElement)
                                .Perform();

                            contextClicked = true;
                        }
                    }
                    catch
                    {
                        // JS contextmenu fallback
                        ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var evt = new MouseEvent('contextmenu', {
                        bubbles: true,
                        cancelable: true,
                        view: window,
                        button: 2
                    });
                    arguments[0].dispatchEvent(evt);", roadElement);

                        contextClicked = true;
                    }

                    if (!contextClicked)
                        throw new Exception("Failure: Unable to open context menu on road.");

                    // ✅ 6. Wait for 'Add Comment' menu item
                    var menuItem = wait.Until(d =>
                    {
                        var items = d.FindElements(menuLocator)
                                     .Where(e => e.Displayed)
                                     .ToList();

                        return items.Count > 0 ? items.First() : null;
                    });

                    if (menuItem == null)
                        throw new Exception("Failure: 'Add Comment' menu item not found after right-click.");

                    // ✅ 7. Scroll menu into view
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});", menuItem);

                    // ✅ 8. Click menu item with stale-safe retry
                    bool clicked = false;

                    try
                    {
                        menuItem.Click();
                        clicked = true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        menuItem = wait.Until(d =>
                        {
                            var items = d.FindElements(menuLocator)
                                         .Where(e => e.Displayed)
                                         .ToList();

                            return items.Count > 0 ? items.First() : null;
                        });

                        if (menuItem != null)
                        {
                            menuItem.Click();
                            clicked = true;
                        }
                    }
                    catch
                    {
                    }

                    if (!clicked)
                    {
                        try
                        {
                            menuItem = GetFirstVisible(menuLocator);

                            new Actions(driver)
                                .MoveToElement(menuItem)
                                .Click()
                                .Perform();

                            clicked = true;
                        }
                        catch
                        {
                        }
                    }

                    if (!clicked)
                    {
                        menuItem = GetFirstVisible(menuLocator);

                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", menuItem);
                        clicked = true;
                    }

                    if (!clicked)
                        throw new Exception("Failure: Failed to click 'Add Comment' menu item.");

                    // ✅ Optional: wait for context menu to close
                    wait.Until(d => !d.FindElements(menuLocator).Any(e => e.Displayed));
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Timed out while opening Road context menu or clicking 'Add Comment'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
            });
        }


        public void ModifyComment(string Comment) =>
        AllureLogger.LogStep($"I Modify Comment '{Comment}'", () =>
        {
            By filterFieldComment = By.CssSelector("#m2ebc32e0-ta");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement CommentField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldComment));

            CommentField.Click();
            CommentField.Clear();
            CommentField.SendKeys(Comment);
            Task.Delay(3000).Wait();
        });


        public void ClickOKDialogButtonOfModifyCommentDialog()
        {
            AllureLogger.LogStep("I click OK dialog button of Modify Comment dialog", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

                    var locator = By.Id("m6e123afd-pb");

                    var element = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(locator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (element == null)
                        throw new Exception("Failure: OK button not found in Modify Comment dialog.");

                    try
                    {
                        element.Click();
                    }
                    catch
                    {
                        // ✅ JS fallback for Dojo dialog
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    }

                    // ✅ Wait for dialog to close (important stability fix)
                    wait.Until(drv => drv.FindElements(locator).Count == 0);
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: OK button was not clickable or dialog did not close.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
            });
        }


        public void RemoveRoadComment()
        {
            AllureLogger.LogStep("I Remove Road Comment", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(
                    typeof(StaleElementReferenceException),
                    typeof(NoSuchElementException),
                    typeof(ElementClickInterceptedException)
                );

                // ✅ 1. Locate ROAD
                By roadLocator = By.CssSelector("span.dijitTreeLabel[id^='ROAD_'][id$='_label']");

                var roadElement = wait.Until(d =>
                {
                    var roads = d.FindElements(roadLocator)
                                 .Where(e => e.Displayed)
                                 .OrderBy(e => e.Location.X)
                                 .ToList();

                    return roads.Count > 0 ? roads.First() : null;
                });

                if (roadElement == null)
                    throw new Exception("Road element not found.");

                // ✅ 2. Scroll + focus
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", roadElement);

                try { roadElement.Click(); }
                catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", roadElement); }

                // ✅ 3. Right-click
                new Actions(driver)
                    .MoveToElement(roadElement)
                    .Pause(TimeSpan.FromMilliseconds(500))
                    .ContextClick(roadElement)
                    .Perform();

                // ✅ 4. Click "Add Comment"
                By menuLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Add Comment']"
                );

                var menuItem = wait.Until(d =>
                {
                    var items = d.FindElements(menuLocator)
                                 .Where(e => e.Displayed)
                                 .ToList();

                    return items.Count > 0 ? items.First() : null;
                });

                if (menuItem == null)
                    throw new Exception("Add Comment menu not found.");

                try { menuItem.Click(); }
                catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", menuItem); }

                // ✅ 5. Wait for comment input field (IMPORTANT)
                // Adjust selector if needed based on your UI

                By commentInputLocator = By.XPath("//textarea | //input[contains(@id,'comment')]");

                var commentInput = wait.Until(d =>
                {
                    var fields = d.FindElements(commentInputLocator)
                                  .Where(e => e.Displayed)
                                  .ToList();

                    return fields.Count > 0 ? fields.First() : null;
                });

                if (commentInput == null)
                    throw new Exception("Comment input field not found.");

                // ✅ 6. Clear existing text
                commentInput.Clear();

                // ✅ Optional: send empty string explicitly (some frameworks need it)
                commentInput.SendKeys("");

                // ✅ 7. Click OK / Save (if required)
                By okButtonLocator = By.XPath("//span[normalize-space()='OK'] | //button[normalize-space()='OK']");

                var okButton = driver.FindElements(okButtonLocator)
                                     .FirstOrDefault(e => e.Displayed);

                if (okButton != null)
                {
                    try { okButton.Click(); }
                    catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", okButton); }
                    Task.Delay(30000).Wait();
                }
            });
        }


         public void TakeScreenshotOfModifiedComment() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-006-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-006-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-006-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void TakeScreenshotOfDeletedComment() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-006-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-006-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-006-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });






        // Depot View Tab - Stopping Units in the Depot POM STEPS



        public void SelectUnitOnRoads()
        {
            AllureLogger.LogStep("I select first Unit on Roads", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var firstUnit = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//span[starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]")));

                firstUnit.Click();

                Task.Delay(3000).Wait();
            });
        }


        public void ChangeUnitStatus()
        {
            AllureLogger.LogStep("I change Status", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Locate the element to right-click
                var element = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//span[starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]")));

                // Perform right-click (context click)
                Actions actions = new Actions(driver);
                actions.ContextClick(element).Perform();

                // Wait for the context menu item and click "Change Status"
                var changeStatusOption = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']")));

                changeStatusOption.Click();

                // Optional wait if UI needs time to update
                Task.Delay(3000).Wait();
            });
        }

        public void SelectSTOPPED()
        {
            AllureLogger.LogStep("I select Status as STOPPED", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Click dropdown
                var dropdown = wait.Until(d => d.FindElement(By.CssSelector("#m212b6e73-img")));
                dropdown.Click();

                // Wait and click BLOCKED option
                var blockedOption = wait.Until(d => d.FindElement(By.Id("menu0_STOPPED_OPTION_a_tnode")));
                blockedOption.Click();
                Task.Delay(3000).Wait();
            });
        }


         public void EnterUnitMemo(string Memo) =>
        AllureLogger.LogStep($"I enter unit Memo = '{Memo}'", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            // Adjust column indexes if needed
            By MemoLocator = By.CssSelector("#m331fdb42-tb");
           

            // Description filter
            IWebElement MemoFilter = wait.Until(SeleniumWaits.ElementToBeClickable(MemoLocator));
            MemoFilter.Click();
            MemoFilter.Clear();
            MemoFilter.SendKeys(Memo);
            Task.Delay(3000).Wait();

        });


        public void SelectValueLookupOfStopCodeField()
        {
            AllureLogger.LogStep("I select value lookup of stop code field", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#m817aaa46-img"),
                    "I select value lookup of stop code field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void FilterStopCode(string StopCode) =>
        AllureLogger.LogStep($"I filter table Stop Code with '{StopCode}'", () =>
        {
            By filterFieldStopCode = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement StopCodeField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldStopCode));

            StopCodeField.Click();
            StopCodeField.Clear();
            StopCodeField.SendKeys(StopCode);
            StopCodeField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


         public void SelectNoRecordFromStopCodeTable(int recordNumber) =>
        AllureLogger.LogStep($"I Select No {recordNumber} From Stop Code Table Records", () =>
        {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Stop Code Table Records");
        });

          public void SetStopDate() =>
        AllureLogger.LogStep("I set Stop Date", () =>
        {
              var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

              // Open Stop Date picker
              var stopDatePickerIcon = By.CssSelector("#m1873fbfc-img");
              wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

             // Get today's day (e.g. "30")
             string todayDay = DateTime.Today.Day.ToString();

            // Updated selector using your new base structure
            var todayDateCell = By.XPath(
               $"//*[@id='m1873fbfc-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
            );

             wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

               // Click OK button
               var okButton = By.XPath("//*[@id='m1873fbfc-tb_popup']//button[1]");
               wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
        });


           public void SetStopEstimatedReleaseDate() =>
        AllureLogger.LogStep("I set Stop Estimated Release Date", () =>
        {
             var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Open Stop Estimated Release Date picker
            var stopDatePickerIcon = By.CssSelector("#m6f74cb6a-img");
            wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

            // Get today's day (e.g. "30")
            string todayDay = DateTime.Today.Day.ToString();

              // Updated selector with correct popup ID
             var todayDateCell = By.XPath(
                $"//*[@id='m6f74cb6a-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
             );

               wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

              // Click OK button (also updated popup ID for consistency)
              var okButton = By.XPath("//*[@id='m6f74cb6a-tb_popup']//button[1]");
              wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
        });

        public void ClickDialogOKButtonOfChangeUnitStatus()
        {
            AllureLogger.LogStep("I click dialog OK button of change unit status", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m547a2e22-pb"),
                    "I click dialog OK button of change unit status");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(12000).Wait();
            });
        }


            public void VerifyUnitStop() =>
        AllureLogger.LogStep("I verify unit stop", () =>
        {
               try
               {
                   WebDriverWait wait = new WebDriverWait(
                       driver,
                       TimeSpan.FromSeconds(50));

                   // Find a dynamically allocated unit with stop code STP
                   var stoppedUnit = wait.Until(d =>
                   {
                          try
                          {
                                var elements = d.FindElements(By.XPath(
                                     "//span[contains(@class,'dijitTreeLabel')]" +
                                     "[.//span[contains(@class,'tree-train-ref-num')]]" +
                                     "[.//span[contains(@class,'tree-train-status') " +
                                     "and contains(@class,'tree-train-stopped-status')]]"));

                               return elements.FirstOrDefault(element =>
                               {
                                    if (!element.Displayed)
                                    {
                                        return false;
                                    }

                                    var stopCodeElements = element.FindElements(
                                    By.CssSelector(
                                       "span.tree-train-status.tree-train-stopped-status"));

                                       return stopCodeElements.Any() &&
                                       stopCodeElements.First()
                                       .Text.Trim()
                                       .Equals(
                                         "STP",
                                          StringComparison.OrdinalIgnoreCase);
                          });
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

                          if (stoppedUnit == null)
                          {
                              throw new Exception(
                              "Failure: No stopped unit with stop code STP was found.");
                          }

                          // Get dynamic Unit Number
                          string unitNumber = stoppedUnit
                          .FindElement(
                          By.CssSelector("span.tree-train-ref-num"))
                          .Text.Trim();

                          // Get Stop Code
                          string stopCode = stoppedUnit
                          .FindElement(
                              By.CssSelector(
                              "span.tree-train-status.tree-train-stopped-status"))
                              .Text.Trim();

                          // Get Stop Reason
                          string stopReason = stoppedUnit
                          .FindElements(
                          By.CssSelector("span.tree-train-status-reason"))
                          .FirstOrDefault()?
                          .Text.Trim() ?? string.Empty;

                          if (string.IsNullOrWhiteSpace(unitNumber))
                          {
                              throw new Exception(
                              "Failure: Stopped unit was found but unit number is empty.");
                          }

                          if (!stopCode.Equals(
                             "STP",
                             StringComparison.OrdinalIgnoreCase))
                          {
                          throw new Exception(
                             $"Failure: Unit {unitNumber} is not stopped. " +
                             $"Expected stop code STP but found '{stopCode}'.");
                          }

                          Console.WriteLine(
                              $"Success: Unit {unitNumber} is stopped " +
                              $"with stop code {stopCode}" +
                              (string.IsNullOrWhiteSpace(stopReason)
                              ? "."
                              : $" and stop reason {stopReason}."));
                          }
                          catch (WebDriverTimeoutException ex)
                          {
                             Console.WriteLine(
                                "Failure: No unit with stop code STP was found " +
                                "in the Depot View within 50 seconds.");

                             throw new Exception(
                                "No stopped unit with stop code STP was found.",
                                 ex);
                          }
                          catch (Exception ex)
                          {
                             Console.WriteLine("Failure: " + ex.Message);
                             throw;
                          }
        });


        public void TakeScreenshotOfStoppedUnitInDepot() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-007-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-007-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-007-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectAvailableForService()
        {
            AllureLogger.LogStep("I select Available for Service", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Click dropdown
                var dropdown = wait.Until(d => d.FindElement(By.CssSelector("#m212b6e73-img")));
                dropdown.Click();

                // Wait and click Available for Service option
                var blockedOption = wait.Until(d => d.FindElement(By.Id("menu0_AFS_OPTION_a_tnode")));
                blockedOption.Click();
                Task.Delay(3000).Wait();
            });
        }

            public void IVerifyUnitStatusAFS() =>
        AllureLogger.LogStep("I verify unit status AFS", () =>
        {
              try
              {
                   WebDriverWait wait = new WebDriverWait(
                       driver,
                       TimeSpan.FromSeconds(50));

                   // Find a dynamically allocated unit with AFS status
                   var afsUnit = wait.Until(d =>
                   {
                       try
                       {
                           var elements = d.FindElements(By.XPath(
                               "//span[contains(@class,'dijitTreeLabel')]" +
                               "[.//span[contains(@class,'tree-train-ref-num')]]" +
                               "[.//span[contains(@class,'tree-train-status') " +
                               "and contains(@class,'tree-train-afs-status')]]"));

                       return elements.FirstOrDefault(element =>
                       {
                           if (!element.Displayed)
                           {
                              return false;
                           }

                           var statusElements = element.FindElements(
                               By.CssSelector(
                               "span.tree-train-status.tree-train-afs-status"));

                           return statusElements.Any() &&
                           statusElements.First()
                               .Text.Trim()
                               .Equals(
                                   "AFS",
                                   StringComparison.OrdinalIgnoreCase);
                       });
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

                               if (afsUnit == null)
                               {
                                   throw new Exception(
                                   "Failure: No unit with status AFS was found.");
                               }

                               // Get dynamic Unit Number
                               string unitNumber = afsUnit
                               .FindElement(
                               By.CssSelector("span.tree-train-ref-num"))
                               .Text.Trim();

                               // Get Unit Status
                               string unitStatus = afsUnit
                               .FindElement(
                                   By.CssSelector(
                                   "span.tree-train-status.tree-train-afs-status"))
                                   .Text.Trim();

                               if (string.IsNullOrWhiteSpace(unitNumber))
                               {
                                   throw new Exception(
                                      "Failure: Unit with AFS status was found, " +
                                      "but the unit number is empty.");
                               }

                               if (!unitStatus.Equals(
                                  "AFS",
                                  StringComparison.OrdinalIgnoreCase))
                               {
                                  throw new Exception(
                                      $"Failure: Unit {unitNumber} does not have AFS status. " +
                                      $"Expected 'AFS' but found '{unitStatus}'.");
                               }

                                  Console.WriteLine(
                                  $"Success: Unit {unitNumber} has status {unitStatus}.");
                               }
                               catch (WebDriverTimeoutException ex)
                               {
                                   Console.WriteLine(
                                      "Failure: No unit with status AFS was found " +
                                      "in the Depot View within 50 seconds.");

                                   throw new Exception(
                                      "No unit with status AFS was found.",
                                       ex);
                               }
                               catch (Exception ex)
                               {
                                   Console.WriteLine("Failure: " + ex.Message);
                                   throw;
                               }
        });




         public void TakeScreenshotOfDepotToActive() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-007-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-007-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-007-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Depot View Tab - View Units in the Yard POM STEPS


        public void SelectViewDetails()
        {
            AllureLogger.LogStep("I select View Details", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var roadElement = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')])[1]")));

                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.ContextClick(roadElement).Perform();

                SafeActions.Click(driver,
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='View Details']"),
                    "I click View Details");

                Task.Delay(3000).Wait();
            });
        }

        public void GoToVehicleTab()
        {
            AllureLogger.LogStep("I go to Vehicle tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#medfa617-tab_anchor"),
                    "I go to Vehicle tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfVehicleTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void GoToServiceLineTab()
        {
            AllureLogger.LogStep("I go to Service Line Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m238fa1c2-tab_anchor"),
                    "I go to Service Line Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfServiceLineTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

         public void GoToServiceRequestsTab()
         {
            AllureLogger.LogStep("I go to Service Requests Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m3a1aa499-tab_anchor"),
                    "I go to Service Requests Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
         }


         public void TakeScreenshotOfServiceRequestsTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC09", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC09.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC09_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void GoToSandingTab()
        {
            AllureLogger.LogStep("I go to Sanding tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m78df9623-tab_anchor"),
                    "I go to Sanding tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfSandingTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void GoToToiletAvailabilityTab()
        {
            AllureLogger.LogStep("I go to Availability tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m36a8f720-tab_anchor"),
                    "I go to Availability tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfToiletAvailabilityTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC04", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC04.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC04_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void GoToStatusHistoryTab()
        {
            AllureLogger.LogStep("I go to Status History tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mccc32762-tab_anchor"),
                    "I go to History tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

         public void TakeScreenshotOfStatusHistoryTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC05", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC05.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC05_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void GoToMileageHistoryTab()
        {
            AllureLogger.LogStep("I go to Mileage History tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m1bf45dcd-tab_anchor"),
                    "I go to Mileage History tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfMileageHistoryTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC06", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC06.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC06_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void GoToWorkOrdersTab()
        {
            AllureLogger.LogStep("I go to Work Orders tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#ma71b55a-tab_anchor"),
                    "I go to Work Orders tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfWorkOrdersTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC07", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC07.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC07_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void PressDialogOkButton()
        {
            AllureLogger.LogStep("I press dialog Ok button", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='OK']"),
                    "I press dialog Ok button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }

        public void FilterUnit(string Unit) =>
         AllureLogger.LogStep($"I filter table Unit with '{Unit}'", () =>
         {
             By filterFieldUnit = By.CssSelector("#treeSearchBox");

             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
             IWebElement UnitField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldUnit));

             UnitField.Click();
             UnitField.Clear();
             UnitField.SendKeys(Unit);
             UnitField.SendKeys(Keys.Enter);
             Task.Delay(5000).Wait();
         });


         public void TakeScreenshotOfFilteredUnit() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-008-SC08", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-008-SC08.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-008-SC08_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });





        // Depot View Tab - Create a Move Request POM STEPS



        public void SelectCreateMoveRequest()
        {
            AllureLogger.LogStep("I select Create Move Request", () =>
            {
                // 1) Locate the road element to right-click on
                var roadElement = driver.FindElement(By.XPath(
                    "(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')])[1]"));

                // 2) Right-click on the road element
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.ContextClick(roadElement).Perform();

                // 3) Wait for the context menu item "Create Move Request" to appear
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                var menuItemLocator = By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']");
                wait.Until(SeleniumWaits.ElementToBeClickable(menuItemLocator));

                // 4) Click the menu item
                driver.FindElement(menuItemLocator).Click();

                // 5) Optional: wait a little after clicking
                Task.Delay(3000).Wait();
            });
        }



        public void SelectValueLookupOfRoadField()
        {
            AllureLogger.LogStep("I select value lookup of Road field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#ma1c7c0b2-img"),
                    "I select value lookup of Road field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void FilterRoad(string Road) =>
        AllureLogger.LogStep($"I filter table Road with '{Road}'", () =>
        {
            By filterFieldRoad = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement RoadField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldRoad));

            RoadField.Click();
            RoadField.Clear();
            RoadField.SendKeys(Road);
            RoadField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


        public void SelectNoRecordFromRoadTable(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Road Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Road Table Records");
           Task.Delay(3000).Wait();
       });


        public void SetMoveByDate() =>
        AllureLogger.LogStep("I set Move By Date", () =>
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            // Open Stop Date picker
            var stopDatePickerIcon = By.CssSelector("#m5c07fb-img");
            wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

            // Get today's day (e.g. "30")
            string todayDay = DateTime.Today.Day.ToString();

            // Updated selector using your new base structure
            var todayDateCell = By.XPath(
               $"//*[@id='m5c07fb-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
            );

            wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

            // Click OK button
            var okButton = By.XPath("//*[@id=\"m5c07fb-tb_popup\"]/tbody/tr[2]/td/button[1]");
            wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
            Task.Delay(3000).Wait();
        });


        public void ClickOkDailogButtonOfCreateMoveRequest()
        {
            AllureLogger.LogStep("I click ok dailog button of Create Move Request", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.CssSelector("#m44dc6a5d-pb"),
                    "I click ok dailog button of Create Move Request");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }

        public void VeryfyMoveRequestCreated() =>
       AllureLogger.LogStep("I verify Move Request created", () =>
       {
          try
          {
              // Wait for the Move Request to be created/displayed
              Task.Delay(5000).Wait();

              // Locate the active Move Request icon
              var moveRequest = driver.FindElement(
                  By.CssSelector("span.move-request-icon.move-request-active")
              );

              // Get the aria-label containing the Move Request details
              string moveRequestDetails = moveRequest.GetAttribute("aria-label");

              // Verify the Move Request details are populated
              if (string.IsNullOrWhiteSpace(moveRequestDetails))
              {
                  throw new Exception(
                      "Failure: Move Request was found, but the Move Request details are empty."
                  );
              }

              // Verify it is an Internal Move Request
              if (!moveRequestDetails.Contains("Internal Move Request"))
              {
                  throw new Exception(
                      $"Failure: Expected an Internal Move Request, but found: {moveRequestDetails}"
                  );
              }

              Console.WriteLine(
                  $"Success: Move Request created successfully - {moveRequestDetails}"
              );
          }
          catch (NoSuchElementException ex)
          {
              Console.WriteLine(
                  "Error: Active Move Request icon was not found - " + ex.Message
              );
              throw;
          }
          catch (Exception ex)
          {
              Console.WriteLine("Error: " + ex.Message);
              throw;
          }
       });

        public void TakeScreenshotOfCreateMoveRequest() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-009-SC01", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-009-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-009-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


        public void GoToAtLocationTab()
        {
            AllureLogger.LogStep("I go to At Location Tab", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='At Location']"),
                    "I go to At Location Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void ClickActionCreateMoveRequest()
        {
            AllureLogger.LogStep("I click action Create Move Request", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait for Action menu to exist
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Any());

                var actionMenu = driver.FindElements(By.CssSelector("span.action-menu"))
                                       .FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                Task.Delay(1000).Wait();

                // Use stable text-based Dojo menu locator instead of dynamic ID
                var createMoveRequestLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']");

                var createMoveRequestOption = wait.Until(d =>
                {
                    var element = d.FindElements(createMoveRequestLocator)
                                   .FirstOrDefault(e => e.Displayed && e.Enabled);

                    return element;
                });

                if (createMoveRequestOption == null)
                    throw new NoSuchElementException("Create Move Request option was not found.");

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", createMoveRequestOption);

                try
                {
                    createMoveRequestOption.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", createMoveRequestOption);
                }

                Task.Delay(3000).Wait();
            });
        }

        public void SelectActionCreateMoveRequest()
        {
            AllureLogger.LogStep("I select action Create Move Request", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenu = driver.FindElements(By.CssSelector("span.action-menu"))
                                       .FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);

                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                // ✅ Wait for menu items to be present
                wait.Until(d => d.FindElements(By.CssSelector("td.dijitMenuItemLabel")).Count > 0);

                IWebElement createMoveRequestOption = null;

                // ✅ Try ID first (your provided element)
                try
                {
                    createMoveRequestOption = wait.Until(
                        SeleniumWaits.ElementToBeClickable(
                            By.Id("dijit_MenuItem_60_text")));
                }
                catch
                {
                    // ✅ Fallback to text-based XPath (same as sample approach)
                    createMoveRequestOption = wait.Until(
                        SeleniumWaits.ElementToBeClickable(
                            By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']")));
                }

                // Scroll into view before clicking
                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView(true);", createMoveRequestOption);

                // Click with fallback
                try
                {
                    createMoveRequestOption.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", createMoveRequestOption);
                }

                // Wait for menu item to disappear
                wait.Until(d =>
                    !d.FindElements(By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']"))
                      .Any(e => e.Displayed));
            });
        }

        public void SelectCreateMoveRequestFromTheActionMenuOptions()
        {
            AllureLogger.LogStep("I select Create Move Request from the action menu options", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                var actionMenu = driver.FindElements(By.CssSelector("span.action-menu"))
                                       .FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({ block: 'center' });", actionMenu);

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                wait.Until(d => d.FindElements(By.CssSelector("td.dijitMenuItemLabel")).Count > 0);

                IWebElement createMoveRequestOption = null;

                
                try
                {
                    createMoveRequestOption = wait.Until(
                        SeleniumWaits.ElementToBeClickable(
                            By.Id("dijit_MenuItem_8_text")));
                }
                catch
                {
                    // ✅ Stable fallback
                    createMoveRequestOption = wait.Until(
                        SeleniumWaits.ElementToBeClickable(
                            By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']")));
                }

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView(true);", createMoveRequestOption);

                try
                {
                    createMoveRequestOption.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", createMoveRequestOption);
                }

                wait.Until(d =>
                    !d.FindElements(By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']"))
                      .Any(e => e.Displayed));
            });
        }

        public void ClickSelectActionMenuCreateMoveRequest()
        {
            AllureLogger.LogStep("I click select action menu Create Move Request", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Open Select Action Menu
                IWebElement actionMenu = wait.Until(d =>
                {
                    return d.FindElements(By.CssSelector("span.action-menu"))
                            .FirstOrDefault(e => e.Displayed);
                });

                if (actionMenu == null)
                    throw new NoSuchElementException("Action Menu not found.");

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for Create Move Request menu item
                IWebElement createMoveRequest = wait.Until(d =>
                {
                    return d.FindElements(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']"))
                        .FirstOrDefault(e => e.Displayed);
                });

                if (createMoveRequest == null)
                    throw new NoSuchElementException("Create Move Request menu item not found.");

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", createMoveRequest);

                Thread.Sleep(1000);

                try
                {
                    // Click parent row (Dojo menus usually attach click handler here)
                    IWebElement menuRow = createMoveRequest.FindElement(
                        By.XPath("./ancestor::tr[contains(@class,'dijitMenuItem')]"));

                    new Actions(driver)
                        .MoveToElement(menuRow)
                        .Click()
                        .Perform();
                }
                catch
                {
                    try
                    {
                        createMoveRequest.Click();
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver)
                            .ExecuteScript("arguments[0].click();", createMoveRequest);
                    }
                }

                // Wait until menu closes
                wait.Until(d =>
                {
                    var elements = d.FindElements(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Create Move Request']"));

                    return !elements.Any(e => e.Displayed);
                });
            });
        }


        public void SelectActionManageMoveRequest()
        {
            AllureLogger.LogStep("I select action Manage Move Request", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Manage Move Request" menu item and click it
                var manageMoveRequestOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Move Request']")));

                manageMoveRequestOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Move Request']")));
            });
        }

        public void ModifyMoveByDate() =>
        AllureLogger.LogStep("I modify Move By Date", () =>
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            // Open Stop Date picker
            var stopDatePickerIcon = By.CssSelector("#m5c07fb-img");
            wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

            // Get tomorrow's day
             string tomorrowDay = DateTime.Today.AddDays(1).Day.ToString();
 
             var tomorrowDateCell = By.XPath(
                  $"//*[@id='m5c07fb-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{tomorrowDay}']"
             );

                    wait.Until(SeleniumWaits.ElementToBeClickable(tomorrowDateCell)).Click();

              // Click OK button
              var okButton = By.XPath("//*[@id=\"m5c07fb-tb_popup\"]/tbody/tr[2]/td/button[1]");
              wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
        });


        public void ClickOkDailogButtonOfMoveRequestDetails()
        {
            AllureLogger.LogStep("I click ok dailog button of Move Request Details", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m44dc6a5d-pb"),
                    "I click ok dailog button of Move Request Details");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }


        public void TakeScreenshotOfMoveRequestDetails() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-009-SC02", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-009-SC02.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-009-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void GoToPreppingTab()
        {
            AllureLogger.LogStep("I go to Prepping Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='Prepping']"),
                    "I go to Prepping Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectActionPrepConsist()
        {
            AllureLogger.LogStep("I select action Prep Consist", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Prep Consist" menu item and click it
                var prepConsistOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Prep Consist']")));

                prepConsistOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Prep Consist']")));
            });
        }



        public void SetChooseADate() =>
        AllureLogger.LogStep("I set Choose a Date", () =>
        {
              var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
 
              // Open Date picker
             var stopDatePickerIcon = By.CssSelector("#m98b419bb-img");
             wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

             // Get today's day
             string todayDay = DateTime.Today.Day.ToString();

            // Dynamic selector for today's date (UPDATED popup ID)
            var todayDateCell = By.XPath(
                $"//*[@id='m98b419bb-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
            );

                wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

              // Click OK button
              var okButton = By.XPath("//*[@id='m98b419bb-tb_popup']/tbody/tr[2]/td/button[1]");
               wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
        });


        public void SelectValueLookupOfPreppedByField()
        {
            AllureLogger.LogStep("I select value lookup of Prepped By field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mee956baa-img"),
                    "I select value lookup of Prepped By field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void FilterPerson(string Person) =>
        AllureLogger.LogStep($"I filter table Person with '{Person}'", () =>
        {
            By filterFieldPerson = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement PersonField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldPerson));

            PersonField.Click();
            PersonField.Clear();
            PersonField.SendKeys(Person);
            PersonField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


         public void SelectNoRecordFromPersonTable(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Person Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Person Table Records");
       });


        public void EnterAdditionalInfo(string AdditionalInfo) =>
       AllureLogger.LogStep($"I enter Additional info '{AdditionalInfo}'", () =>
       {
           By filterFieldAdditionalInfo = By.CssSelector("#mab4a902a-ta");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement AdditionalInfoField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldAdditionalInfo));

           AdditionalInfoField.Click();
           AdditionalInfoField.Clear();
           AdditionalInfoField.SendKeys(AdditionalInfo);
           Task.Delay(5000).Wait();
       });


        public void ClickConfirmDailogButton()
        {
            AllureLogger.LogStep("I click Confirm dailog button", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mc552b4c4-pb"),
                    "I click Confirm dailog button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }


        public void TakeScreenshotOfPrepConsist() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-009-SC03", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-009-SC03.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-009-SC03_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });

        public void TakeScreenshotOfMoveRequestInAtLocationTab() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-009-SC04", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-009-SC04.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-009-SC04_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void GoToMoveRequestTab()
        {
            AllureLogger.LogStep("I go to At Move Request Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='Move Requests (2)']"),
                    "I go to At Move Request Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void SelectActionCancelMoveRequest()
        {
            AllureLogger.LogStep("I select action Cancel Move Request", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                wait.IgnoreExceptionTypes(
                    typeof(StaleElementReferenceException),
                    typeof(NoSuchElementException)
                );

                var actionMenuLocator = By.CssSelector("span.action-menu");

                var cancelMoveRequestLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') " +
                    "and normalize-space(.)='Cancel Move Request']"
                );

                /*
                 * Locate the action menu again during every wait attempt.
                 * This prevents Selenium from retaining a stale element reference
                 * when the page refreshes or rerenders.
                 */
                wait.Until(d =>
                {
                    try
                    {
                        return d.FindElements(actionMenuLocator)
                                .Any(element => element.Displayed && element.Enabled);
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });

                // Re-find immediately before scrolling
                var actionMenu = driver.FindElements(actionMenuLocator)
                                       .FirstOrDefault(element =>
                                       {
                                           try
                                           {
                                               return element.Displayed &&
                                                      element.Enabled;
                                           }
                                           catch (StaleElementReferenceException)
                                           {
                                               return false;
                                           }
                                       });

                if (actionMenu == null)
                {
                    throw new NoSuchElementException(
                        "No visible and enabled action menu was found."
                    );
                }

                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'nearest'});",
                    actionMenu
                );

                /*
                 * The menu can become stale after scrolling, so locate it again
                 * immediately before clicking.
                 */
                wait.Until(d =>
                {
                    try
                    {
                        var menu = d.FindElements(actionMenuLocator)
                                    .FirstOrDefault(element =>
                                        element.Displayed && element.Enabled);

                        if (menu == null)
                        {
                            return false;
                        }

                        try
                        {
                            menu.Click();
                        }
                        catch (ElementClickInterceptedException)
                        {
                            ((IJavaScriptExecutor)d)
                                .ExecuteScript("arguments[0].click();", menu);
                        }

                        return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });

                /*
                 * Use the visible menu text instead of the generated Dijit ID.
                 * The ID can change, for example:
                 * dijit_MenuItem_6_text -> dijit_MenuItem_8_text.
                 */
                var cancelMoveRequestOption = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElements(cancelMoveRequestLocator)
                                .FirstOrDefault(element =>
                                    element.Displayed && element.Enabled);
                    }
                    catch (StaleElementReferenceException)
                    {
                        return null;
                    }
                });

                if (cancelMoveRequestOption == null)
                {
                    throw new NoSuchElementException(
                        "The Cancel Move Request menu option was not found."
                    );
                }

                /*
                 * Attempt the click inside a wait and re-find the option if the
                 * Dijit menu is rerendered.
                 */
                wait.Until(d =>
                {
                    try
                    {
                        var option = d.FindElements(cancelMoveRequestLocator)
                                      .FirstOrDefault(element =>
                                          element.Displayed && element.Enabled);

                        if (option == null)
                        {
                            return false;
                        }

                        ((IJavaScriptExecutor)d).ExecuteScript(
                            "arguments[0].scrollIntoView({block:'center'});",
                            option
                        );

                        try
                        {
                            option.Click();
                        }
                        catch (ElementClickInterceptedException)
                        {
                            ((IJavaScriptExecutor)d)
                                .ExecuteScript("arguments[0].click();", option);
                        }

                        return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });

                /*
                 * Wait until no visible Cancel Move Request option remains.
                 * Stale elements are treated as removed because the old menu
                 * element is no longer attached to the DOM.
                 */
                wait.Until(d =>
                {
                    try
                    {
                        var options = d.FindElements(cancelMoveRequestLocator);

                        if (options.Count == 0)
                        {
                            return true;
                        }

                        foreach (var option in options)
                        {
                            try
                            {
                                if (option.Displayed)
                                {
                                    return false;
                                }
                            }
                            catch (StaleElementReferenceException)
                            {
                                // The old menu option has been removed.
                            }
                        }

                        return true;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true;
                    }
                });
            });
        }



        public void SelectActionChangeStatus()
        {
            AllureLogger.LogStep("I select action Change Status", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Locate and click the element directly
                var element = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("(//span[@data-grid='unknownGrid'][contains(text(),'⋮')])[1]")
                ));
                element.Click();

                // Click "Change Status"
                var changeStatusOption = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//td[@id='dijit_MenuItem_6_text']")
                ));
                changeStatusOption.Click();

                // Replace with a real wait condition if possible
                wait.Until(d => changeStatusOption.Displayed == false);
            });
        }


        public void SelectCancelled()
        {
            AllureLogger.LogStep("I select Cancelled", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Locate the element to right-click
                var element = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.CssSelector("#ma3826107-img")));

                // Perform right-click (context click)
                Actions actions = new Actions(driver);
                actions.ContextClick(element).Perform();

                // Wait for the context menu item and click "Cancelled"
                var changeStatusOption = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.Id("menu0_CAN_OPTION_a")));

                changeStatusOption.Click();

                // Optional wait if UI needs time to update
                Task.Delay(3000).Wait();
            });
        }

        public void EnterMemoNotes(string MemoNotes) =>
        AllureLogger.LogStep($"I enter Memo Notes: {MemoNotes}", () =>
        {
            By filterFieldMemoNotes = By.CssSelector("#mad6cfe7d-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement MemoNotesField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldMemoNotes));

            MemoNotesField.Click();
            MemoNotesField.Clear();
            MemoNotesField.SendKeys(MemoNotes);
            Task.Delay(5000).Wait();
        });

        public void ClickOkDailogButtonOfChangeMoveRequestStatus()
        {
            AllureLogger.LogStep("I click ok dailog button of Create Move Request", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mebf9785c-pb"),
                    "I click ok dailog button of Create Move Request");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }


        public void TakeScreenshotOfCancelledMoveRequest() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-009-SC05", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-009-SC05.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-009-SC05_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });





        // Depot View Tab - Actioning a Move Request POM STEPS



        public void ClickOkDailogButtonOfMoveRequest()
        {
            AllureLogger.LogStep("I click ok dailog button of Move Request", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#ma3b4d197-pb"),
                    "I click ok dailog button of Move Request");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(25000).Wait();
            });
        }

        public void TakeScreenshotOfCreateMoveRequestTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-010-SC01", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-010-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-010-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


        public void GoToTabMoveRequest()
        {
            AllureLogger.LogStep("I go to At Move Request Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='Move Requests (1)']"),
                    "I go to At Move Request Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void GoToDepotViewTab()
        {
            AllureLogger.LogStep("I go to At Depot View Tab", () =>
            {
               
                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='Depot View']"),
                    "I go to At Depot View");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }


        public void MoveUnitToNextRoad()
        {
            AllureLogger.LogStep("I Move Unit to second empty Road", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var sourceElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(
                        By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]/ancestor::div[contains(@class,'dijitTreeRow')])[1]")));

                var emptyRoads = wait.Until(driver =>
                {
                    var elements = driver.FindElements(By.XPath(
                        "//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNITEMPTY_ROAD_') and contains(@id,'_label')]/ancestor::div[contains(@class,'dijitTreeRow')]"));
                    return elements.Count > 0 ? elements : null;
                });

                var sourceX = sourceElement.Location.X;

                var matchingRoads = emptyRoads
                    .Where(e => e.Displayed && e.Location.X > sourceX)
                    .OrderBy(e => e.Location.X)
                    .ToList();

                if (matchingRoads.Count < 2)
                {
                    throw new NoSuchElementException("Less than two empty roads were found to the right of the source unit.");
                }

                IWebElement targetElement = matchingRoads[1]; // second empty road

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", sourceElement);
                Task.Delay(500).Wait();

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", targetElement);
                Task.Delay(500).Wait();

                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions
                    .MoveToElement(sourceElement)
                    .ClickAndHold(sourceElement)
                    .Pause(TimeSpan.FromMilliseconds(1000))
                    .MoveToElement(targetElement)
                    .Pause(TimeSpan.FromMilliseconds(1200))
                    .Release()
                    .Build()
                    .Perform();

                Task.Delay(3000).Wait();
            });
        }
               
        public void ClickYesDailogButtonOfSystemMessage()
        {
            AllureLogger.LogStep("I click Yes dailog button of system message", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#me1720906-pb"),
                    "I click Yes dailog button of system message");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(8000).Wait();
            });
        }


          public void SetActualMoveByDate() =>
         AllureLogger.LogStep("I set Actual Move By Date to Today", () =>
         {
               var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

               // Open Date picker
               var stopDatePickerIcon = By.CssSelector("#m2e9183f-img");
               wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

               // Get today's day
               string todayDay = DateTime.Today.Day.ToString();

               // Select today's date (ignoring disabled dates)
              var todayDateCell = By.XPath(
                   $"//*[@id='m2e9183f-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
              );

               wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

              // Click OK button
              var okButton = By.XPath("//*[@id=\"m2e9183f-tb_popup\"]/tbody/tr[2]/td/button[1]");
              wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
         });


        public void SelectValueLookupOfActualMovedByField()
        {
            AllureLogger.LogStep("I select value lookup of Actual Moved By field", () =>
            {
              
                SafeActions.Click(driver,
                    By.CssSelector("#m25bb4a0-img"),
                    "I select value lookup of Actual Moved By field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void FilterActualPerson(string ActualPerson) =>
        AllureLogger.LogStep($"I filter table Actual Person with '{ActualPerson}'", () =>
        {
            By filterFieldActualPerson = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement ActualPersonField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldActualPerson));

            ActualPersonField.Click();
            ActualPersonField.Clear();
            ActualPersonField.SendKeys(ActualPerson);
            ActualPersonField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


         public void SelectNoRecordFromActualPersonTable(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Actual Person Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Actual Person Table Records");
       });


        public void ClickOkDailogButtonOfConfirmRequest()
        {
            AllureLogger.LogStep("I click ok dailog button of Confirm Request", () =>
            {


                SafeActions.Click(driver,
                    By.XPath("//button[contains(@class,'pb') and normalize-space()='Confirm Request']"),
                    "I click Confirm Request button");

                Task.Delay(8000).Wait();
            });

        }


        public void TakeScreenshotOfMovedUnitInDepotViewTab() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-010-SC02", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-010-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-010-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });





        // Prepping Tab Viewing Prepping / Prepping a Train POM STEPS




          public void TakeScreenshotOfCreatedMoveRequest() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-011-SC01", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-011-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-011-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });


        public void TakeScreenshotOfMoveRequestInPreppingTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-011-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-011-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-011-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectPreppedSubTab()
        {
            AllureLogger.LogStep("I select prepped sub tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#preppingContainer_tablist_preppedTab"),
                    "I select prepped sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void SelectNoPrepRequiredSubTab()
        {
            AllureLogger.LogStep("I select No Prep Required sub Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#preppingContainer_tablist_noPrepReqTab"),
                    "I select No Prep Required sub Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectUnpreppedSubTab()
        {
            AllureLogger.LogStep("I select unprepped sub Tab", () =>
            {
              
                SafeActions.Click(driver,
                    By.CssSelector("#preppingContainer_tablist_unPreppedTab"),
                    "I select unprepped sub Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfCompletedPrepConsist() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-011-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-011-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-011-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void SelectActionUnprepConsist()
        {
            AllureLogger.LogStep("I select action Unprep Consist", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Unprep Consist" menu item and click it
                var unprepConsistOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-Prep Consist']")));

                unprepConsistOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-Prep Consist']")));
            });
        }

        public void SelectDialogYesButtomOfSystemMessage()
        {
            AllureLogger.LogStep("I select dialog Yes buttom of system message", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m837dea79-pb"),
                    "I select dialog Yes buttom of system message");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }


        public void TakeScreenshotOfUnprepConsist() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-011-SC04", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-011-SC04.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-011-SC04_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectActionNoPrepRequired()
        {
            AllureLogger.LogStep("I select action No Prep Required", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "No Prep Required" menu item and click it
                var noPrepRequiredOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='No Prep Required']")));

                noPrepRequiredOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='No Prep Required']")));
            });
        }

        public void SelectYesDialogButtonOfSystemMessage()
        {
            AllureLogger.LogStep("I select Yes dialog button of system message", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m862b5a7c-pb"),
                    "I select Yes dialog button of system message");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }


        public void GoToNoPrepRequiredSubTab()
        {
            AllureLogger.LogStep("I go to No Prep Required sub tab", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#preppingContainer_tablist_noPrepReqTab"),
                    "I go to No Prep Required sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfNoPrepRequired() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-011-SC05", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-011-SC05.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-011-SC05_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });







        // In Service / Arriving Tab - View Planned Arrivals POM STEPS 



        public void GoToInServiceArrivingTab()
        {
            AllureLogger.LogStep("I go to In Service \\/ Arriving Tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.XPath("//button[normalize-space()='In Service / Arriving']"),
                    "I go to In Service \\/ Arriving Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfPlannedArrivalsInInServiceArrivingTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-012-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-012-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-012-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectInServiceArrivalsSubTab()
        {
            AllureLogger.LogStep("I select In Service Arrivals sub tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#arrivalsContainer_tablist_inServiceTab"),
                    "I select In Service Arrivals sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfInServiceSubTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-012-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-012-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-012-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectRecentlyArriveSubTab()
        {
            AllureLogger.LogStep("I select Recently Arrive sub tab", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#arrivalsContainer_tablist_recentlyArrivedTab"),
                    "I select Recently Arrive sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }


        public void TakeScreenshotOfRecentlyArriveSubTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-012-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-012-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-012-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectNonArrivalSubTab()
        {
            AllureLogger.LogStep("I select Non Arrival sub tab", () =>
            {
                Task.Delay(8000).Wait();

                SafeActions.Click(
                    driver,
                    By.XPath("//span[@role='tab' and normalize-space(.)='Non Arrival']"),
                    "I select Non Arrival sub tab"
                );

                Task.Delay(3000).Wait();
            });
        }

        public void TakeScreenshotOfNonArrivalSubTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-012-SC04", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-012-SC04.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-012-SC04_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void SelectActionManageNonArrivals()
        {
            AllureLogger.LogStep("I select action Manage Non-Arrival", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // ---------------------------------------------------------
                // 1. Find the visible Action menu
                // ---------------------------------------------------------
                var actionMenu = wait.Until(d =>
                {
                    var menus = d.FindElements(By.CssSelector("span.action-menu"));

                    return menus.FirstOrDefault(x =>
                    {
                        try
                        {
                            return x.Displayed && x.Enabled;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return false;
                        }
                    });
                });

                if (actionMenu == null)
                {
                    throw new NoSuchElementException(
                        "No visible action menu was found.");
                }

                // ---------------------------------------------------------
                // 2. Scroll Action menu into view
                // ---------------------------------------------------------
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});",
                    actionMenu);

                Task.Delay(500).Wait();

                // ---------------------------------------------------------
                // 3. Click Action menu
                // ---------------------------------------------------------
                try
                {
                    actionMenu.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();",
                        actionMenu);
                }
                catch (StaleElementReferenceException)
                {
                    // Re-find the Action menu if Dojo rebuilt the element
                    actionMenu = driver
                        .FindElements(By.CssSelector("span.action-menu"))
                        .First(x => x.Displayed);

                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();",
                        actionMenu);
                }

                Task.Delay(1000).Wait();

                // ---------------------------------------------------------
                // 4. Locate the visible Manage Non-Arrival option
                // ---------------------------------------------------------
                By manageNonArrivalLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel')" +
                    " and normalize-space(.)='Manage Non-Arrival']");

                var manageNonArrival = wait.Until(d =>
                {
                    var elements = d.FindElements(manageNonArrivalLocator);

                    return elements.FirstOrDefault(x =>
                    {
                        try
                        {
                            return x.Displayed && x.Enabled;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return false;
                        }
                    });
                });

                if (manageNonArrival == null)
                {
                    throw new NoSuchElementException(
                        "Manage Non-Arrival option was not visible.");
                }

                // ---------------------------------------------------------
                // 5. Scroll menu option into view
                // ---------------------------------------------------------
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});",
                    manageNonArrival);

                Task.Delay(300).Wait();

                // ---------------------------------------------------------
                // 6. Click Manage Non-Arrival
                // ---------------------------------------------------------
                try
                {
                    manageNonArrival.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();",
                        manageNonArrival);
                }
                catch (StaleElementReferenceException)
                {
                    // Dojo may recreate the menu item after interaction
                    manageNonArrival = driver
                        .FindElements(manageNonArrivalLocator)
                        .First(x => x.Displayed);

                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();",
                        manageNonArrival);
                }

                Task.Delay(1000).Wait();
            });
        }




        // In Service / Arriving Tab - Action an Unplanned Arrival POM STEPS


        public void clickOnTheUnplannedArrivalButton()
        {
            AllureLogger.LogStep("I click on the Unplanned Arrival button", () =>
            {
               
                SafeActions.Click(driver,
                    By.XPath("//*[@id=\"arrivals\"]/div/div[1]/span[2]/button"),
                    "I click on the Unplanned Arrival button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfUnplannedArrivalDialog() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-013-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-013-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-013-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


            public void SelectNoRecordFromUnplannedArrivalTable(int recordNumber) =>
         AllureLogger.LogStep($"I Select No {recordNumber} From Unplanned Arrival Table Records", () =>
         {
             // Convert to zero-based index
             int zeroBasedIndex = recordNumber - 1;

             // Build dynamic Id selector using new pattern
             string selector = $"m1e2d5537_tdrow_[C:0]_tbselrow-ti[R:{zeroBasedIndex}]_img";

             SafeActions.Click(driver, By.Id(selector),
            $"I Select No {recordNumber} Record From Unplanned Arrival Table Records");
         });


        public void SelectOKButton()
        {
            AllureLogger.LogStep("I select OK button", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#mafd625d8-pb"),
                    "I select OK button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(8000).Wait();
            });
        }

         public void TakeScreenshotOfUnplannedArrivalServiceAddedToPlannedArrivals() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-013-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-013-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-013-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void SelectActionArriveToRoad()
        {
            AllureLogger.LogStep("I select Arrive to Road", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                By actionMenuLocator = By.CssSelector("span.action-menu");
                By arriveToRoadLocator = By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Arrive to road']");

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(actionMenuLocator).Count > 0);

                IWebElement actionMenu = null;

                // Retry to handle stale element issues
                for (int attempt = 0; attempt < 3; attempt++)
                {
                    try
                    {
                        // Re-find the first visible action menu each time
                        actionMenu = driver.FindElements(actionMenuLocator)
                                           .FirstOrDefault(x => x.Displayed);

                        if (actionMenu == null)
                            throw new NoSuchElementException("No visible action menu was found.");

                        // Scroll into view
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                        Task.Delay(500).Wait();

                        // Click action menu
                        try
                        {
                            actionMenu.Click();
                        }
                        catch
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                        }

                        // Exit retry loop if successful
                        break;
                    }
                    catch (StaleElementReferenceException)
                    {
                        if (attempt == 2)
                            throw;

                        Task.Delay(500).Wait();
                    }
                }

                // Wait for "Arrive to Road" menu item and click it
                var arriveToRoadOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(arriveToRoadLocator));

                arriveToRoadOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(arriveToRoadLocator));
            });
        }

        public void SelectValueLookupOfArrivalRoadField()
        {
            AllureLogger.LogStep("I select value lookup of Arrival Road field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m64daaac4-img"),
                    "I select value lookup of Arrival Road field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        
        public void FilterArrivalRoad(string ArrivalRoad) =>
        AllureLogger.LogStep($"I filter table Arrival Road with '{ArrivalRoad}'", () =>
        {
            By filterFieldArrivalRoad = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement ArrivalRoadField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldArrivalRoad));

            ArrivalRoadField.Click();
            ArrivalRoadField.Clear();
            ArrivalRoadField.SendKeys(ArrivalRoad);
            ArrivalRoadField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


         public void SelectNoRecordFromArrivalRoadTable(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Arrival Road Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Arrival Road Table Records");
       });


        public void SetArrived()
        {
            AllureLogger.LogStep("I set Arrived", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Open DateTime picker
                var dateTimePickerIcon = By.CssSelector("#mce152038-img");
                wait.Until(SeleniumWaits.ElementToBeClickable(dateTimePickerIcon)).Click();

                // ---- DATE ----
                string todayDay = DateTime.Today.Day.ToString();

                var todayDateCell = By.XPath(
                    $"//*[@id='mce152038-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
                );
                wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

                // ---- TIME (last enabled of the day) ----
                var lastTimeOption = By.XPath(
                    "(//*[@id='mce152038-tb_popup_time']//div[contains(@class,'dijitTimePickerItem') and not(contains(@class,'dijitTimePickerItemDisabled'))])[last()]"
                );
                wait.Until(SeleniumWaits.ElementToBeClickable(lastTimeOption)).Click();

                // ---- OK ----
                var okButton = By.XPath("//*[@id='mce152038-tb_popup']//button[1]");
                wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
            });
        }


        public void SetAccepted()
        {
            AllureLogger.LogStep("I set Accepted", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Open DateTime picker
                var dateTimePickerIcon = By.CssSelector("#mfce55f68-img");
                wait.Until(SeleniumWaits.ElementToBeClickable(dateTimePickerIcon)).Click();

                // ---- DATE ----
                string todayDay = DateTime.Today.Day.ToString();

                var todayDateCell = By.XPath(
                    $"//*[@id='mfce55f68-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
                );
                wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

                // ---- TIME (last available, not disabled) ----
                var lastTimeOption = By.XPath(
                    "(//*[@id='mfce55f68-tb_popup_time']//div[contains(@class,'dijitTimePickerItem') and not(contains(@class,'dijitTimePickerItemDisabled'))])[last()]"
                );
                wait.Until(SeleniumWaits.ElementToBeClickable(lastTimeOption)).Click();

                // ---- OK ----
                var okButton = By.XPath("//*[@id='mfce55f68-tb_popup']//button[1]");
                wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
            });
        }

        public void SetYard() =>
        AllureLogger.LogStep("I set Arrived", () =>
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            // Open Date picker
            var stopDatePickerIcon = By.CssSelector("#m42bff135-img");
            wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

            // Get today's day
            string todayDay = DateTime.Today.Day.ToString();

            // Select today's date
           var todayDateCell = By.XPath(
               $"//*[@id='m42bff135-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
           );
            wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

           // Select LAST available time dynamically
           var lastTimeOption = By.XPath(
               "//*[@id='m42bff135-tb_popup_time']/div[not(contains(@class,'dijitTimePickerItemDisabled'))][last()]"
           );
            wait.Until(SeleniumWaits.ElementToBeClickable(lastTimeOption)).Click();

            // Click OK button
            var okButton = By.XPath("//*[@id='m42bff135-tb_popup']/tbody/tr[2]/td/button[1]");
            wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
            Task.Delay(3000).Wait();
        });

        public void SelectDialogArriveServiceButton()
        {
            AllureLogger.LogStep("I select dialog Arrive Service button", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m3e7d5b40-pb"),
                    "I select dialog Arrive Service button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }



        public void TakeScreenshotOfArriveService() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-013-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-013-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-013-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // In Service / Arriving Tab - Manually Allocating Units (If TRENT Integration is not available) POM STEPS



        public void SelectGenerateButton()
        {
            AllureLogger.LogStep("I select Generate button", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#brdfsmcontrol_div_dhtmlx > div.dhxlayout_cont > div:nth-child(2) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(1) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(1) > div.dhx_cell_ribbon_def > div > div > div > div:nth-child(1) > div.dhxrb_block_items > div:nth-child(1)"),
                    "I select Generate button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }


        public void SelectValueLookupOfTimetableNameField()
        {
            AllureLogger.LogStep("I select value lookup of Timetable Name field", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#m51920565-img"),
                    "I select value lookup of Timetable Name field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


      
         public void SelectNoRecordFromTimetableNameTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Timetable Name Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Timetable Name Table Records");
       });


        public void PressDialogOKButtonOfGenerateDailyService()
        {
            AllureLogger.LogStep("I press dialog OK button of Generate Daily Service", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#m1790e1a3-pb"),
                    "I press dialog OK button of Generate Daily Service");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfServiceManagementDailyServiceGenerated() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-014-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-014-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-014-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void SelectServiceLinesFromTableRecords()
        {
            AllureLogger.LogStep("I Service lines from table records", () =>
            {
               
                SafeActions.Click(driver,
                    By.XPath("//body[1]/form[1]/div[1]/table[2]/tbody[1]/tr[1]/td[1]/table[1]/tbody[1]/tr[1]/td[1]/table[1]/tbody[1]/tr[1]/td[1]/table[1]/tbody[1]/tr[2]/td[1]/div[1]/table[1]/tbody[1]/tr[1]/td[1]/div[1]/table[1]/tbody[1]/tr[1]/td[1]/table[1]/tbody[1]/tr[1]/td[1]/div[1]/table[1]/tbody[1]/tr[1]/td[1]/table[1]/tbody[1]/tr[2]/td[1]/table[1]/tbody[1]/tr[2]/td[1]/div[1]/table[1]/tbody[1]/tr[3]/td[1]/table[1]/tbody[1]/tr[1]/td[1]/div[1]/table[1]/tbody[1]/tr[1]/td[1]/div[1]/table[1]/tbody[1]/tr[1]/td[1]/table[1]/tbody[1]/tr[1]/td[1]/div[1]/div[1]/div[1]/div[2]/div[2]/div[1]/div[1]/div[1]/div[2]/div[1]/div[1]/div[2]/div[2]/div[1]/div[1]/div[1]/div[2]/div[1]/div[1]/div[2]/table[1]/tbody[1]/tr[2]/td[1]"),
                    "I Service lines from table records");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void SelectAddLineButton()
        {
            AllureLogger.LogStep("I select Add Line button", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#brdfsmcontrol_div_dhtmlx > div.dhxlayout_cont > div:nth-child(2) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(1) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(1) > div.dhx_cell_ribbon_def > div > div > div > div:nth-child(1) > div.dhxrb_block_items > div.dhxrb_3rows_block > div:nth-child(1) > div"),
                    "I select Add Line button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectValueLookupOfDestinationField()
        {
            AllureLogger.LogStep("I select value lookup of Destination field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mc1cb3a7d-img"),
                    "I select value lookup of Destination field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void FilterDestination(string Destination) =>
        AllureLogger.LogStep($"I filter table Destination with '{Destination}'", () =>
        {
            By filterFieldDestination = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            IWebElement DestinationField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldDestination));

            DestinationField.Click();
            DestinationField.Clear();
            DestinationField.SendKeys(Destination);
            DestinationField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


        public void SelectNoRecordFromDestinationTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Destination Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Destination Table Records");
       });

        public void EnterRunNumber(string RunNumber) =>
       AllureLogger.LogStep($"I filter table Run Number with '{RunNumber}'", () =>
       {
           By filterFieldRunNumber = By.CssSelector("#mc9c5ec08-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement RunNumberField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldRunNumber));

           RunNumberField.Click();
           RunNumberField.Clear();
           RunNumberField.SendKeys(RunNumber);
           Task.Delay(3000).Wait();
       });


          public void EnterAddAServiceLineMemo(string Memo) =>
        AllureLogger.LogStep($"I enter Memo = '{Memo}'", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

            // Adjust column indexes if needed
            By MemoLocator = By.CssSelector("#mbec2dc9e-ta");
           

            // Description filter
            IWebElement MemoFilter = wait.Until(SeleniumWaits.ElementToBeClickable(MemoLocator));
            MemoFilter.Click();
            MemoFilter.Clear();
            MemoFilter.SendKeys(Memo);
                      
        });


        public void SetDepartureTime(string DepartureTime) =>
        AllureLogger.LogStep($"I set Departure Time = '{DepartureTime}'", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

            // Adjust column indexes if needed
            By DepartureTimeLocator = By.CssSelector("#mbf7a46c0-tb");


            // Description filter
            IWebElement DepartureTimeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DepartureTimeLocator));
            DepartureTimeFilter.Click();
            DepartureTimeFilter.Clear();
            DepartureTimeFilter.SendKeys(DepartureTime);

        });


        public void SetArrivalTime(string ArrivalTime) =>
        AllureLogger.LogStep($"I set Arrival Time = '{ArrivalTime}'", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

            // Adjust column indexes if needed
            By ArrivalTimeLocator = By.CssSelector("#mc87d7656-tb");


            // Description filter
            IWebElement ArrivalTimeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ArrivalTimeLocator));
            ArrivalTimeFilter.Click();
            ArrivalTimeFilter.Clear();
            ArrivalTimeFilter.SendKeys(ArrivalTime);

        });


        public void PressDialogOKButtonOfAddAServiceLine()
        {
            AllureLogger.LogStep("I press dialog OK button of Add a Service Line", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#m5645eeec-pb"),
                    "I press dialog OK button of Add a Service Line");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(12000).Wait();
            });
        }

       
        public void TakeScreenshotOfDestinationTableWithNewServiceLineAdded() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-014-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-014-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-014-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectServiceLinesToPrep()
        {
            AllureLogger.LogStep("I select Service lines to prep", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("/html/body/form/div/table[2]/tbody/tr/td/table/tbody/tr/td/table/tbody/tr/td/table/tbody/tr[2]/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr[2]/td/table/tbody/tr[2]/td/div/table/tbody/tr[3]/td/table/tbody/tr/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/div[1]/div[3]/div[2]/div[2]/div/div/div[1]/div[2]/div/div/div[2]/div[2]/div/div/div/div[2]/div[1]/div/div[2]/table/tbody/tr[2]/td[1]"),
                    "I select Service lines to prep");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(10000).Wait();
            });
        }


        public void SelectPrepButton()
        {
            AllureLogger.LogStep("I select Prep button", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                var locator = By.XPath("//*[@id=\"brdfsmcontrol_div_dhtmlx\"]/div[1]/div[2]/div[2]/div/div/div[1]/div[2]/div/div/div[1]/div[2]/div/div/div/div[1]/div[1]/div[2]/img");

                var element = wait.Until(SeleniumWaits.ElementToBeClickable(locator));

                element.Click();
                Task.Delay(10000).Wait();

            });
        }


        public void SelectServiceLinesToDepart()
        {
            AllureLogger.LogStep("I select Service lines to depart", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("/html/body/form/div/table[2]/tbody/tr/td/table/tbody/tr/td/table/tbody/tr/td/table/tbody/tr[2]/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr[2]/td/table/tbody/tr[2]/td/div/table/tbody/tr[3]/td/table/tbody/tr/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/div[1]/div[5]/div[2]/div[2]/div/div/div[1]/div[2]/div/div/div[2]/div[2]/div/div/div/div[2]/div[1]/div/div[2]/table/tbody/tr[2]/td[4]"),
                    "I select Service lines to depart");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }

        public void SelectPrepUnitFromTableRecords()
        {
            AllureLogger.LogStep("I select Prep unit from table records", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(120));

                var locator = By.XPath("//body/form/div/table[2]/tbody/tr/td/table/tbody/tr/td/table/tbody/tr/td/table/tbody/tr[2]/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr[2]/td/table/tbody/tr[2]/td/div/table/tbody/tr[3]/td/table/tbody/tr/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/div[1]/div[3]/div[2]/div[2]/div/div/div[1]/div[2]/div/div/div[2]/div[2]/div/div/div/div[2]/div[1]/div/div[2]/table/tbody/tr[2]/td[1]");

                var element = wait.Until(SeleniumWaits.ElementToBeClickable(locator));

                element.Click();
                Task.Delay(5000).Wait();
            });
        }


        public void SelectDepartButton()
        {
            AllureLogger.LogStep("I select Depart button", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                var locator = By.XPath("/html/body/form/div/table[2]/tbody/tr/td/table/tbody/tr/td/table/tbody/tr/td/table/tbody/tr[2]/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr[2]/td/table/tbody/tr[2]/td/div/table/tbody/tr[3]/td/table/tbody/tr/td/div/table/tbody/tr/td/div/table/tbody/tr/td/table/tbody/tr/td/div/div[1]/div[3]/div[2]/div[2]/div/div/div[1]/div[2]/div/div/div[1]/div[2]/div/div/div/div[2]/div[1]/div[1]/div");

                var element = wait.Until(SeleniumWaits.ElementToBeClickable(locator));

                element.Click();
                Task.Delay(5000).Wait();
            });
        }


        public void SelectValueLookupOfDelayCodeField()
        {
            AllureLogger.LogStep("I select value lookup of Delay Code field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#mf7d21bb1_tdrow_\\[C\\:5\\]_txt-img\\[R\\:0\\]"),
                    "I select value lookup of Delay Code field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

         public void FilterTableDelayCode(string DelayCode) =>
       AllureLogger.LogStep($"I filter table Delay Code = '{DelayCode}'", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

           // Adjust column indexes if needed
           By DelayCodeLocator = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");


           // Description filter
           IWebElement DelayCodeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DelayCodeLocator));
           DelayCodeFilter.Click();
           DelayCodeFilter.Clear();
           DelayCodeFilter.SendKeys(DelayCode);
           DelayCodeFilter.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();

       });

        public void SelectNoRecordDelayCodeTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Delay Code Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Delay Code Table Records");
           Task.Delay(5000).Wait();
       });

        public void EnterFollowingData(string DelayReason, string DepartureTimeChangeReason) =>
       AllureLogger.LogStep($"I enter following Depart Run details Delay Reason = '{DelayReason}', Departure Time Change Reason = '{DepartureTimeChangeReason}','", () =>
       {
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

           // Adjust column indices as per actual table structure:
           // Description = column 2 → C:2
           // Status = column 10 → C:10

           By DelayReasonFilterLocator = By.CssSelector("#mf7d21bb1_tdrow_\\[C\\:6\\]_txt-tb\\[R\\:0\\]");
           By DepartureTimeChangeReasonFilterLocator = By.CssSelector("#mf7d21bb1_tdrow_\\[C\\:7\\]_txt-tb\\[R\\:0\\]");

           IWebElement DelayReasonFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DelayReasonFilterLocator));
           DelayReasonFilter.Click();
           DelayReasonFilter.Clear();
           DelayReasonFilter.SendKeys(DelayReason);
           
           IWebElement DepartureTimeChangeReasonFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DepartureTimeChangeReasonFilterLocator));
           DepartureTimeChangeReasonFilter.Click();
           DepartureTimeChangeReasonFilter.Clear();
           DepartureTimeChangeReasonFilter.SendKeys(DepartureTimeChangeReason);
           Task.Delay(3000).Wait();

       });

        public void PressDialogOKButtonOfDepartRun()
        {
            AllureLogger.LogStep("I press dialog OK button of Depart Run", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.CssSelector("#m3e275b38-pb"),
                    "I press dialog OK button of Depart Run");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void GoToInServiceTab()
        {
            AllureLogger.LogStep("I go to In Service Tab", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.CssSelector("#brdfsmcontrol_div_dhtmlx > div.dhxlayout_cont > div:nth-child(2) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(1) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(2) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div > div.dhxtabbar_tabs.dhxtabbar_tabs_top > div.dhxtabbar_tabs_base > div > div:nth-child(4)"),
                    "I go to In Service Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

         public void TakeScreenshotOfServiceTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-014-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-014-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-014-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void SelectListViewButton()
        {
            AllureLogger.LogStep("I select List View button", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.Id("m397b0593-tabs_middle"),
                    "I select List View button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }

        public void GoToScheduledArrivalsTab()
        {
            AllureLogger.LogStep("I go to Scheduled Arrivals Tab", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.CssSelector("#brdfsmcontrol_div_dhtmlx > div.dhxlayout_cont > div:nth-child(2) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(1) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div:nth-child(2) > div.dhx_cell_cont_layout.dhx_cell_cont_no_borders > div > div > div > div.dhxtabbar_tabs.dhxtabbar_tabs_top > div.dhxtabbar_tabs_base > div > div.dhxtabbar_tab.dhxtabbar_tab_actv"),
                    "I go to Scheduled Arrivals Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void TakeScreenshotOfScheduledArrivalsTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-014-SC04", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-014-SC04.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-014-SC04_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

         public void TakeScreenshotOfArriveServiceTest() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-015-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-015-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-015-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


         public void TakeScreenshotOfDepotViewTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-015-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-015-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-015-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void ICoupleUnit()
        {
            AllureLogger.LogStep("I couple unit", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // 1) Locate the first source unit row
                var sourceElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(
                        By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]/ancestor::div[contains(@class,'dijitTreeRow')])[1]")));

                // 2) Locate the second unit row as the target
                var targetElement = wait.Until(
                    SeleniumWaits.ElementIsVisible(
                        By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]/ancestor::div[contains(@class,'dijitTreeRow')])[2]")));

                // 3) Scroll both elements into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", sourceElement);
                Task.Delay(500).Wait();

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", targetElement);
                Task.Delay(500).Wait();

                // 4) Perform drag-and-drop from first unit to second unit
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions
                    .MoveToElement(sourceElement)
                    .ClickAndHold(sourceElement)
                    .Pause(TimeSpan.FromMilliseconds(1000))
                    .MoveToElement(targetElement)
                    .Pause(TimeSpan.FromMilliseconds(1200))
                    .Release()
                    .Build()
                    .Perform();

                // 5) Optional wait after action
                Task.Delay(10000).Wait();
            });
        }


        public void TakeScreenshotOfCoupledUnit() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-014-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-014-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-014-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
           Task.Delay(20000).Wait();
       });


        public void IUncoupleUnit()
        {
            AllureLogger.LogStep("I uncouple unit", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
                var js = (IJavaScriptExecutor)driver;

                // Wait for loader overlay to disappear
                wait.Until(d =>
                {
                    try
                    {
                        var overlay = d.FindElement(By.Id("wait"));
                        return !overlay.Displayed;
                    }
                    catch (NoSuchElementException) { return true; }
                    catch (StaleElementReferenceException) { return true; }
                });

                // Locate the first available unit label
                var unitLabel = wait.Until(
                    SeleniumWaits.ElementIsVisible(
                        By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_')])[1]")));

                string unitId = unitLabel.GetAttribute("id");

                // Use the row node / tree node for better right-click stability
                var unitRow = wait.Until(
                    SeleniumWaits.ElementExists(
                        By.XPath($"//span[@id='{unitId}']/ancestor::div[contains(@class,'dijitTreeRow')]")));

                js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", unitRow);
                Task.Delay(500).Wait();

                // Select the unit first
                try
                {
                    unitLabel.Click();
                }
                catch
                {
                    js.ExecuteScript("arguments[0].click();", unitLabel);
                }

                Task.Delay(1000).Wait();

                // Wait again for overlay after selection
                wait.Until(d =>
                {
                    try
                    {
                        var overlay = d.FindElement(By.Id("wait"));
                        return !overlay.Displayed;
                    }
                    catch (NoSuchElementException) { return true; }
                    catch (StaleElementReferenceException) { return true; }
                });

                // Re-find row after DOM refresh
                unitRow = wait.Until(
                    SeleniumWaits.ElementExists(
                        By.XPath($"//span[@id='{unitId}']/ancestor::div[contains(@class,'dijitTreeRow')]")));

                js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", unitRow);
                Task.Delay(500).Wait();

                // Right-click the row, not the label
                new Actions(driver)
                    .MoveToElement(unitRow)
                    .ContextClick(unitRow)
                    .Perform();

                Task.Delay(1000).Wait();

                // Wait for a visible Dijit menu to appear
                wait.Until(d =>
                {
                    var menus = d.FindElements(By.XPath("//div[contains(@class,'dijitMenu') and not(contains(@style,'display: none'))]"));
                    return menus.Count > 0;
                });

                // Locate the Uncouple option more robustly
                var uncoupleOption = wait.Until(d =>
                {
                    var elements = d.FindElements(By.XPath(
                        "//td[contains(@class,'dijitMenuItemLabel') and contains(normalize-space(.),'Uncouple')] | " +
                        "//div[contains(@class,'dijitMenuItem')]//td[contains(normalize-space(.),'Uncouple')] | " +
                        "//div[contains(@class,'dijitMenuItem')]//*[self::td or self::span][contains(normalize-space(.),'Uncouple')]"));

                    return elements.FirstOrDefault(e => e.Displayed);
                });

                if (uncoupleOption == null)
                    throw new NoSuchElementException("Uncouple option was not found in the visible context menu.");

                js.ExecuteScript("arguments[0].scrollIntoView({block:'center'});", uncoupleOption);
                Task.Delay(300).Wait();

                try
                {
                    uncoupleOption.Click();
                }
                catch
                {
                    js.ExecuteScript("arguments[0].click();", uncoupleOption);
                }

                // Wait for UI update
                Task.Delay(30000).Wait();
            });
        }


        public void TakeScreenshotOfUncoupledUnit() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-014-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-014-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-014-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // In Service / Arriving Tab - Un-Arrive a Recently Arrived Train POM STEPS





        public void SelectActionUnArrive()
        {
            AllureLogger.LogStep("I select action Un-arrive", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Un-arrive" menu item and click it
                var unArriveOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-arrive']")));

                unArriveOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-arrive']")));
            });
        }


        public void TakeScreenshotOfUnArriveARecentlyArrivedTrainDialog() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-016-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-016-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-016-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // In Service / Arriving Tab - Mark a Unit as No Show or Delayed POM STEPS



        public void SelectActionManageNonArrival()
        {
            AllureLogger.LogStep("I select action Manage Non-Arrival", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Manage Non-Arrival" menu item and click it
                var manageNonArrivalOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Non-Arrival']")));

                manageNonArrivalOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Non-Arrival']")));
            });
        }

        public void AddMemo(string Comment) =>
       AllureLogger.LogStep($"I Add Memo '{Comment}'", () =>
       {
           By filterFieldComment = By.CssSelector("#mb0c3892c-ta");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement CommentField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldComment));

           CommentField.Click();
           CommentField.Clear();
           CommentField.SendKeys(Comment);
           Task.Delay(3000).Wait();
       });


        public void SelectConfirmNonArrivalButton()
        {
            AllureLogger.LogStep("I select Confirm Non-Arrival button", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#md84e25e6-pb"),
                    "I select Confirm Non-Arrival button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(18000).Wait();
            });
        }

         public void TakeScreenshotOfNoShow() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-017-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-017-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-017-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectServiceIsNowArrivingButton()
        {
            AllureLogger.LogStep("I select Service is now arriving button", () =>
            {
                SafeActions.Click(
                    driver,
                    By.XPath("//button[contains(@id,'-pb') and normalize-space(.)='Service is now arriving']"),
                    "I select Service is now arriving button"
                );

                Task.Delay(25000).Wait();
            });
        }

         public void TakeScreenshotOfNonArrival() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-017-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-017-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-017-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

         public void TakeScreenshotOfInServiceArrivingTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-017-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-017-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-017-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        // In Service / Arriving Tab Mark as Delayed POM STEPS



        public void SelectActionManageDelay()
        {
            AllureLogger.LogStep("I select action Manage Delay", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Manage Delay" menu item and click it
                var manageDelayOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Delay']")));

                manageDelayOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Delay']")));
            });
        }


        public void SetExpectedArrivalTime(string ExpectedArrivalTime) =>
       AllureLogger.LogStep($"I set Expected Arrival Time '{ExpectedArrivalTime}'", () =>
       {
           By filterFieldExpectedArrivalTime = By.CssSelector("#m8efe1e60-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement ExpectedArrivalTimeField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldExpectedArrivalTime));

           ExpectedArrivalTimeField.Click();
           ExpectedArrivalTimeField.Clear();
           ExpectedArrivalTimeField.SendKeys(ExpectedArrivalTime);
           Task.Delay(3000).Wait();
       });


        public void SelectValueLookupOfArrivalDelayCodeField()
        {
            AllureLogger.LogStep("I select value lookup of Arrival Delay Code field", () =>
            {
                
                SafeActions.Click(driver,
                    By.CssSelector("#md64040f2-img"),
                    "I select value lookup of Arrival Delay Code field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


          public void FilterTableArrivalDelayCode(string ArrivalDelayCode) =>
         AllureLogger.LogStep($"I filter table Arrival Delay Code '{ArrivalDelayCode}'", () =>
         {
             By filterFieldArrivalDelayCode = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
             IWebElement ArrivalDelayCodeField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldArrivalDelayCode));

             ArrivalDelayCodeField.Click();
             ArrivalDelayCodeField.Clear();
             ArrivalDelayCodeField.SendKeys(ArrivalDelayCode);
             ArrivalDelayCodeField.SendKeys(Keys.Enter);
             Task.Delay(5000).Wait();
         });


         public void SelectNoRecordArrivalDelayCodeTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Arrival Delay Code Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Arrival Delay Code Table Records");
           Task.Delay(8000).Wait();
       });


        public void EnterArrivalDelayReason(string ArrivalDelayReason) =>
        AllureLogger.LogStep($"I filter table Arrival Delay Code '{ArrivalDelayReason}'", () =>
        {
            By filterFieldArrivalDelayReason = By.CssSelector("#m79cf5cae-ta");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            IWebElement ArrivalDelayReasonField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldArrivalDelayReason));

            ArrivalDelayReasonField.Click();
            ArrivalDelayReasonField.Clear();
            ArrivalDelayReasonField.SendKeys(ArrivalDelayReason);
            Task.Delay(5000).Wait();
        });


        public void PressDialogOKButtonOfManageDelay()
        {
            AllureLogger.LogStep("I press dialog OK button of Manage Delay", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#mb6a23101-pb"),
                    "I press dialog OK button of Manage Delay");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }

        public void TakeScreenshotOfDelayedTrainInServiceArrivalsSubTab() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-018-SC01", () =>
        {
          try
          {
              var takescreenshot = new TakeScreenShotPOM(driver);
              string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-018-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);
          }
          catch (Exception ex)
          {
              Console.WriteLine($"Screenshot failed: {ex.Message}");

              // Attempt fallback screenshot on failure
              var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-018-SC01_Failure.png";
              var takescreenshot = new TakeScreenShotPOM(driver);

              takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

              // Optional: Rethrow if test should fail
              throw new Exception("Test failed while taking screenshot.", ex);
          }
        });


        public void SelectArrivedOnTimeButton()
        {
            AllureLogger.LogStep("I select Arrived on Time button", () =>
            {
               
                SafeActions.Click(driver,
                    By.CssSelector("#m8f03c361-pb"),
                    "I select Arrived on Time button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(12000).Wait();
            });
        }

        public void TakeScreenshotOfRemovedDelay() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-018-SC02", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-018-SC02.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-018-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });






        // Available for Service Tab - Allocate a Unit to a Service POM STEPS




        public void GoToAvailableForServiceTab()
        {
            AllureLogger.LogStep("I go to Available for Service Tab", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("(//button[normalize-space()='Available for Service'])[1]"),
                    "I go to Available for Service Tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }

        public void SelectActionAllocateDepartureTimetable()
        {
            AllureLogger.LogStep("I select Allocate Departure Timetable", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first visible action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Allocate Departure Timetable" option
                var allocateDepartureOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Allocate Departure Timetable']")));

                // Click the option
                allocateDepartureOption.Click();

                // Wait for menu to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Allocate Departure Timetable']")));
            });
        }

        public void ClickOnYesDialogButtonOfSystemMessage()
        {
            AllureLogger.LogStep("I click on Yes dialog button of system message", () =>
            {
                var yesButton = By.XPath("//button[@ctype='pushbutton' and normalize-space()='Yes']");

                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
                wait.Until(SeleniumWaits.ElementToBeClickable(yesButton));

                SafeActions.Click(
                    driver,
                    yesButton,
                    "I click on Yes dialog button of system message");

                Task.Delay(5000).Wait();
            });
        }


        public void SelectNoRecordAllocateDepartureTimetableTableRecords(int recordNumber)
        {
            AllureLogger.LogStep(
                $"I Select No {recordNumber} Record From Allocate Departure Timetable Table Records",
                () =>
                {
                    // Convert to zero-based row index
                    int zeroBasedIndex = recordNumber - 1;

                    // Build selector using the new pattern
                    string selector =
                        $"m58ca38fc_tdrow_[C:0]_tbselrow-ti[R:{zeroBasedIndex}]_img";

                    SafeActions.Click(
                        driver,
                        By.Id(selector),
                        $"I Select No {recordNumber} Record From Allocate Departure Timetable Table Records"
                    );
                });
        }



        public void SelectAllocateDepartureService()
        {
            AllureLogger.LogStep("I select Allocate Departure Service", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#mb1cfa261-pb"),
                    "I select Allocate Departure Service");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }


        public void TakeScreenshotOfAllocateDepartureService() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-019-SC01", () =>
       {
           try
           {
               Task.Delay(10000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-019-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-019-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);
               Task.Delay(15000).Wait();

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
               

           }
       });


        public void TakeScreenshotOfAllocatedUnitInDepotViewTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-019-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-019-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-019-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Available for Service Tab - Change Unit Status POM STEPS




        public void SelectActionChangeUnitStatus()
        {
            AllureLogger.LogStep("I select action Change Unit Status", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Change Status" menu item
                var changeStatusOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']")));

                // Click the option
                changeStatusOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Change Status']")));
            });
        }


        public void SelectOKDialogButtonOfChangeStatusOfRailUnit()
        {
            AllureLogger.LogStep("I select OK dialog button of Change Status of Rail Unit", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m547a2e22-pb"),
                    "I select OK dialog button of Change Status of Rail Unit");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(10000).Wait();
            });
        }


        public void TakeScreenshotOfStoppedStatusInAvailableForServiceTab() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-020-SC01", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-020-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-020-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });




        // Available for Service Tab - Un-assign Train from Service POM STEPS




        public void SelectActionUnAssignTrain()
        {
            AllureLogger.LogStep("I select action Un-assign Train", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Un-assign Train" menu item
                var unassignTrainOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-assign Train']")));

                // Click the option
                unassignTrainOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-assign Train']")));
                Task.Delay(8000).Wait();
            });
        }


        public void TakeScreenshotOfAllocatedUnitInDepotViewTabTest() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-021-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-021-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-021-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void TakeScreenshotOfUnAssignedTrainInAvailableForServiceTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-021-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-021-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-021-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Available for Service Tab - Cancel a Service POM STEPS



        public void GoToDeparturesSubTab()
        {
            AllureLogger.LogStep("I go to Departures sub tab", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("(//span[@id='availTabContainer_tablist_departuresTab'])[1]"),
                    "I go to Departures sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void GoToAvailableForServiceSubTab()
        {
            AllureLogger.LogStep("I go to Available for Service sub tab", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("(//span[@id='availTabContainer_tablist_availableTab'])[1]"),
                    "I go to Available for Service sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectActionCancelServiceLine()
        {
            AllureLogger.LogStep("I select action Cancel Service Line", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Cancel Service Line" menu item
                var cancelServiceLineOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Cancel Service Line']")));

                // Click the option
                cancelServiceLineOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Cancel Service Line']")));
            });
        }



        public void SelectOKDialogButtonOfCancelServiceLine()
        {
            AllureLogger.LogStep("I select OK dialog button of Cancel Service Line", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#mda4e956e-pb"),
                    "I select OK dialog button of Cancel Service Line");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(10000).Wait();
            });
        }

        public void SelectOkDialogSystemMessageOfCancelServiceLine()
        {
            AllureLogger.LogStep("I select Ok dialog system message of Cancel Service Line", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m88dbf6ce-pb"),
                    "I select Ok dialog system message of Cancel Service Line");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }

        public void TakeScreenshotOfCanceledServiceInAvailableForServiceTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-022-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-022-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-022-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Available for Service Tab - Depart a Service POM STEPS




        public void SelectActionDepartTrain()
        {
            AllureLogger.LogStep("I select action Depart Train", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll element into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Depart Train" menu item
                var departTrainOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Depart Train']")));

                // Click the option
                departTrainOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Depart Train']")));
            });
        }

        public void SetOffBerthTimeToTodaysDateAndTime()
        {
            AllureLogger.LogStep("I set Off Berth Time to today's Time", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Open DateTime picker
                var dateTimePickerIcon = By.CssSelector("#mfa371f0c-img");
                wait.Until(SeleniumWaits.ElementToBeClickable(dateTimePickerIcon)).Click();

                // Select first enabled time option
                var timeOption = By.XPath(
                    "(//div[contains(@class,'dijitTimePickerItem') and not(contains(@class,'dijitTimePickerItemDisabled'))])[1]"
                );

                wait.Until(SeleniumWaits.ElementToBeClickable(timeOption)).Click();
            });
        }


        public void SelectValueLookupOfDelayCode()
        {
            AllureLogger.LogStep("I select value lookup of Delay Code", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m9f37c214-img"),
                    "I select value lookup of Delay Code");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void FilterDelayCode(string DelayCode) =>
       AllureLogger.LogStep($"I filter table Delay Code with '{DelayCode}'", () =>
       {
           By filterFieldDelayCode = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement DelayCodeField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldDelayCode));

           DelayCodeField.Click();
           DelayCodeField.Clear();
           DelayCodeField.SendKeys(DelayCode);
           DelayCodeField.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


          public void SelectNoRecordFromDelayCodeTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Delay Code Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Delay Code Table Records");
           Task.Delay(5000).Wait();
       });

         public void FilterDelayReason(string DelayReason) =>
       AllureLogger.LogStep($"I filter table Delay Reason with '{DelayReason}'", () =>
       {
           By filterFieldDelayReason = By.CssSelector("#mbd7c73af-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           IWebElement DelayReasonField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldDelayReason));

           DelayReasonField.Click();
           DelayReasonField.Clear();
           DelayReasonField.SendKeys(DelayReason);
           Task.Delay(5000).Wait();
       });

        public void ClickOKDialogButtonOfDepartTrain()
        {
            AllureLogger.LogStep("I click OK dialog button of Depart Train", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m10ba48d3-pb"),
                    "I click OK dialog button of Depart Train");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(8000).Wait();
            });
        }


        public void TakeScreenshotOfDepartedTrain() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-023-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-023-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-023-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void GoToRecentlyDepartedSubTab()
        {
            AllureLogger.LogStep("I go to Recently Departed sub tab", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#availTabContainer_tablist_recentDeparturesTab"),
                    "I go to Recently Departed sub tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfRecentlyDepartedSubTab() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-023-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-023-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-023-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectActionRevokeDepartTrain()
        {
            AllureLogger.LogStep("I select action Revoke Depart Train", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", actionMenu);
                }

                // ✅ FIXED locator (was incorrectly using By.Id with XPath)
                var revokeDepartOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Revoke Depart Train']")));

                // Click the option
                revokeDepartOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Revoke Depart Train']")));
            });
        }



        public void SelectValueLookupOfReturnRoad()
        {
            AllureLogger.LogStep("I select value lookup of Return Road", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m53517043-img"),
                    "I select value lookup of Return Road");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void FilterReturnRoad(string ReturnRoad) =>
       AllureLogger.LogStep($"I filter table Return Road with '{ReturnRoad}'", () =>
       {
           By filterFieldReturnRoad = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement ReturnRoadField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldReturnRoad));

           ReturnRoadField.Click();
           ReturnRoadField.Clear();
           ReturnRoadField.SendKeys(ReturnRoad);
           ReturnRoadField.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


         public void SelectNoRecordFromReturnRoadTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Return Road Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Return Road Table Records");
       });


        public void FilterReturnPosition(string ReturnPosition) =>
       AllureLogger.LogStep($"I filter table Return Position with '{ReturnPosition}'", () =>
       {
           By filterFieldReturnPosition = By.CssSelector("#me28af9e6-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement ReturnPositionField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldReturnPosition));

           ReturnPositionField.Click();
           ReturnPositionField.Clear();
           ReturnPositionField.SendKeys(ReturnPosition);
           Task.Delay(5000).Wait();
       });

         public void AddComment(string Comment) =>
       AllureLogger.LogStep($"I add Comment: {Comment}", () =>
       {
           By commentField   = By.CssSelector("#m6f1d5fe-ta");
           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           IWebElement CommentField = wait.Until(SeleniumWaits.ElementToBeClickable(commentField));

           CommentField.Click();
           CommentField.Clear();
           CommentField.SendKeys(Comment);
           Task.Delay(5000).Wait();
       });



        public void ClickOKDialogButtonOfRevokeDeparture()
        {
            AllureLogger.LogStep("I click OK dialog button of Revoke Departure", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m5b0410ed-pb"),
                    "I click OK dialog button of Revoke Departure");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(12000).Wait();
            });
        }


         public void TakeScreenshotOfRecentlyRevokeDeparture() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-023-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-023-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-023-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



        //Available for Service Tab - Add a New Service Line POM STEPS




        public void SelectAddANewServiceLine()
        {
            AllureLogger.LogStep("I select Add a New Service Line", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#departuresTabContent > span"),
                    "I select Add a New Service Line");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectValueLookupOfDestination()
        {
            AllureLogger.LogStep("I select value lookup of Destination", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#mc1cb3a7d-img"),
                    "I select value lookup of Destination");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void FilterTableDestination(string Destination) =>
       AllureLogger.LogStep($"I filter table Destination with '{Destination}'", () =>
       {
           By filterFieldDestination = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement DestinationField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldDestination));

           DestinationField.Click();
           DestinationField.Clear();
           DestinationField.SendKeys(Destination);
           DestinationField.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });

         public void FilterDirection(string Direction) =>
       AllureLogger.LogStep($"I filter table Direction with '{Direction}'", () =>
       {
           By filterFieldDirection = By.CssSelector("#lookup_page2_tfrow_\\[C\\:0\\]_txt-tb");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
           IWebElement DirectionField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldDirection));

           DirectionField.Click();
           DirectionField.Clear();
           DirectionField.SendKeys(Direction);
           DirectionField.SendKeys(Keys.Enter);
           Task.Delay(5000).Wait();
       });


         public void SelectNoRecordDestinationTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Destination Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Destination Table Records");
       });

        public void SelectValueLookupOfDirection()
        {
            AllureLogger.LogStep("I select value lookup of Direction", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m58c26bc7-img"),
                    "I select value lookup of Direction");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

         public void SelectNoRecordDirectionTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Direction Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Direction Table Records");
       });


        public void EnterDepartureAndArrivalTime(string DepartureTime, string ArrivalTime) =>
        AllureLogger.LogStep($"I enter Departure and Arrival Time = '{DepartureTime}', Arrival Time = '{ArrivalTime}','", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            // Adjust column indices as per actual table structure:
            // Description = column 2 → C:2
            // Status = column 10 → C:10

            By DepartureTimeFilterLocator = By.CssSelector("#mbf7a46c0-tb");
            By ArrivalTimeFilterLocator = By.CssSelector("#mc87d7656-tb");

            IWebElement DepartureTimeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DepartureTimeFilterLocator));
            DepartureTimeFilter.Click();
            DepartureTimeFilter.Clear();
            DepartureTimeFilter.SendKeys(DepartureTime);

            IWebElement ArrivalTimeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ArrivalTimeFilterLocator));
            ArrivalTimeFilter.Click();
            ArrivalTimeFilter.Clear();
            ArrivalTimeFilter.SendKeys(ArrivalTime);
            Task.Delay(2000).Wait();

        });


        public void EnterServiceLineDetails(string DiagramID, string Notes, string DutyNumber) =>
        AllureLogger.LogStep($"I filter CM Work Order table with Diagram ID = '{DiagramID}', Notes = '{Notes}', Duty Number = '{DutyNumber}','", () =>
        {
             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

             // Adjust column indices as per actual table structure:
             // Description = column 2 → C:2
             // Status = column 10 → C:10

             By DiagramIDFilterLocator = By.CssSelector("#m7ee0d47b-tb");
             By NotesFilterLocator = By.CssSelector("#m10233e27-ta");
             By DutyNumberFilterLocator = By.CssSelector("#mc9c5ec08-tb");

             IWebElement DiagramIDFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DiagramIDFilterLocator));
             DiagramIDFilter.Click();
             DiagramIDFilter.Clear();
             DiagramIDFilter.SendKeys(DiagramID);
                         
            IWebElement NotesFilter = wait.Until(SeleniumWaits.ElementToBeClickable(NotesFilterLocator));
            NotesFilter.Click();
            NotesFilter.Clear();
            NotesFilter.SendKeys(Notes);

            IWebElement DutyNumberFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DutyNumberFilterLocator));
            DutyNumberFilter.Click();
            DutyNumberFilter.Clear();
            DutyNumberFilter.SendKeys(DutyNumber);
            Task.Delay(2000).Wait();

        });

        public void SelectOKDialogButtonOfAddANewServiceLine()
        {
            AllureLogger.LogStep("I select OK dialog button of Add a New Service Line", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m5645eeec-pb"),
                    "I select OK dialog button of Add a New Service Line");

                // Wait for 8 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }

        public void TakeScreenshotOfNewServiceLine() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-024-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-024-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-024-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Available for Service Tab - Edit a Service Line POM STEPS



        public void SelectActionEditServiceLine()
        {
            AllureLogger.LogStep("I select action Edit Service Line", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait until at least one action menu exists in DOM
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                // Get the first displayed action menu
                var actionMenus = driver.FindElements(By.CssSelector("span.action-menu"));
                var actionMenu = actionMenus.FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", actionMenu);
                Task.Delay(500).Wait();

                // Click action menu (with fallback)
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for "Edit Service Line" menu item
                var editServiceLineOption = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Edit Service Line']")));

                // Click the option
                editServiceLineOption.Click();

                // Wait for menu item to disappear
                wait.Until(SeleniumWaits.InvisibilityOfElementLocated(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Edit Service Line']")));
            });
        }

        public void SelectValueLookupOfServiceLineDestinationField()
        {
            AllureLogger.LogStep("I select value lookup of Service Line Destination field", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m4b7d91d8-img"),
                    "I select value lookup of Service Line Destination field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectValueLookupOfServiceLineDirectionField()
        {
            AllureLogger.LogStep("I select value lookup of Service Line Direction field", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#mf041d15-img"),
                    "I select value lookup of Service Line Direction field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void SetDepartureAndArrivalTime(string DepartureTime, string ArrivalTime) =>
        AllureLogger.LogStep($"I set Departure and Arrival Time = '{DepartureTime}', Arrival Time = '{ArrivalTime}','", () =>
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            // Adjust column indices as per actual table structure:
            // Description = column 2 → C:2
            // Status = column 10 → C:10

            By DepartureTimeFilterLocator = By.CssSelector("#me46afb59-tb");
            By ArrivalTimeFilterLocator = By.CssSelector("#mcc65c596-tb");

            IWebElement DepartureTimeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DepartureTimeFilterLocator));
            DepartureTimeFilter.Click();
            DepartureTimeFilter.Clear();
            DepartureTimeFilter.SendKeys(DepartureTime);

            IWebElement ArrivalTimeFilter = wait.Until(SeleniumWaits.ElementToBeClickable(ArrivalTimeFilterLocator));
            ArrivalTimeFilter.Click();
            ArrivalTimeFilter.Clear();
            ArrivalTimeFilter.SendKeys(ArrivalTime);
            Task.Delay(2000).Wait();

        });


        public void EditServiceLineDetails( string Notes, string DutyNumber) =>
        AllureLogger.LogStep($"I Edit Service Line Details with Memo = 'Notes = '{Notes}', Duty Number = '{DutyNumber}','", () =>
        {
             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

             // Adjust column indices as per actual table structure:
             // Description = column 2 → C:2
             // Status = column 10 → C:10

             By NotesFilterLocator = By.CssSelector("#m5b81df87-ta");
             By DutyNumberFilterLocator = By.CssSelector("#ma14f9986-tb");
                                                 
            IWebElement NotesFilter = wait.Until(SeleniumWaits.ElementToBeClickable(NotesFilterLocator));
            NotesFilter.Click();
            NotesFilter.Clear();
            NotesFilter.SendKeys(Notes);

            IWebElement DutyNumberFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DutyNumberFilterLocator));
            DutyNumberFilter.Click();
            DutyNumberFilter.Clear();
            DutyNumberFilter.SendKeys(DutyNumber);
            Task.Delay(2000).Wait();

        });


        public void ClickOKDialogButtonOfEditServiceLine()
        {
            AllureLogger.LogStep("I click OK dialog button of Edit Service Line", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m1e7f25d0-pb"),
                    "I click OK dialog button of Edit Service Line");

                // Wait for 8 seconds (or whatever delay you need)
                Task.Delay(15000).Wait();
            });
        }


        public void TakeScreenshotOfEditedServiceLine() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-025-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-025-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-025-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void ClearNotes()
        {
            AllureLogger.LogStep("I clear Notes", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var notesField = wait.Until(
                    SeleniumWaits.ElementIsVisible(
                        By.CssSelector("#m5b81df87-ta")));

                // Scroll into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", notesField);

                // Click to focus
                notesField.Click();

                // Clear using standard method
                notesField.Clear();

                // Fallback (in case .Clear() fails)
                if (!string.IsNullOrEmpty(notesField.GetAttribute("value")))
                {
                    notesField.SendKeys(Keys.Control + "a");
                    notesField.SendKeys(Keys.Delete);
                }

                // Optional small wait for stability
                Task.Delay(3000).Wait();
            });
        }




        // Available for Service Tab - Add a Sliding Comment to the Departure Service Line POM STEPS


        public void EnterNotes(string Notes,string DutyNumber) =>
       AllureLogger.LogStep($"I enter Notes 'Duty Number = '{DutyNumber}',{Notes}'", () =>
       {

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
           By filterFieldNotes = By.CssSelector("#m5b81df87-ta");
           By DutyNumberFilterLocator = By.CssSelector("#ma14f9986-tb");

           IWebElement DutyNumberFilter = wait.Until(SeleniumWaits.ElementToBeClickable(DutyNumberFilterLocator));
           DutyNumberFilter.Click();
           DutyNumberFilter.Clear();
           DutyNumberFilter.SendKeys(DutyNumber);

           IWebElement NotesFilter = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldNotes));
           NotesFilter.Click();
           NotesFilter.Clear();
           NotesFilter.SendKeys(Notes);
           Task.Delay(2000).Wait();
                      
       });


         public void TakeScreenshotOfNoteAddedToServiceLine() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-026-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-026-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-026-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Move Request Tab - View Move Requests POM STEPS



          public void TakeScreenshotOfMoveRequestDetailsTestScenario() =>
         AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-027-SC01", () =>
         {
             try
             {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-027-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
             }
             catch (Exception ex)
             {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-027-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
             }
         });


              public void VerifyStatus() =>
          AllureLogger.LogStep("Verify Status", () =>
          {
               try
               {
                   var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

                   var expectedStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                       "AFS",
                       "INS",
                       "STOPPED"
               };

                    var statusElement = wait.Until(drv =>
                    {
                        var cells = drv.FindElements(By.XPath(
                       "//td[@role='gridcell' and contains(@class,'dojoxGridCell')]"));

                        return cells.FirstOrDefault(e =>
                             e.Displayed &&
                             !string.IsNullOrWhiteSpace(e.Text) &&
                             expectedStatuses.Contains(e.Text.Trim()));
                    });

                         if (statusElement == null)
                         {
                            throw new Exception("Failure: None of the expected statuses (STOPPED, INS, AFS) are displayed.");
                         }

                      string actualStatus = statusElement.Text.Trim();

                              Console.WriteLine($"✅ Success: Status '{actualStatus}' is displayed.");
                      }
                      catch (WebDriverTimeoutException)
                      {
                          throw new Exception("Failure: Timed out waiting for status to be displayed.");
                      }
                      catch (Exception ex)
                      {
                          Console.WriteLine("❌ Error: " + ex.Message);
                          throw;
                      }
          });



            public void VerifyLocation() =>
         AllureLogger.LogStep("Verify Location", () =>
         {
              try
              {
                     var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
                     // Dynamically locate the Location column using idx="4"
                     By locationLocator = By.XPath(
                         "//td[@role='gridcell' and " +
                         "contains(@class,'dojoxGridCell') and @idx='4']");

                     // Wait until a location is displayed with a non-empty value
                     var locationElement = wait.Until(drv =>
                     {
                          var cells = drv.FindElements(locationLocator);

                          return cells.FirstOrDefault(e =>
                              e.Displayed &&
                              !string.IsNullOrWhiteSpace(e.Text));
                     });

                     if (locationElement == null)
                     {
                           throw new Exception(
                          "Failure: Location was not found.");
                     }

                     string actualLocation = locationElement.Text.Trim();

                     if (string.IsNullOrWhiteSpace(actualLocation))
                     {
                          throw new Exception(
                          "Failure: Location field is empty.");
                     }

                       Console.WriteLine(
                       $"✅ Success: Location '{actualLocation}' is displayed.");
                     }
                     catch (WebDriverTimeoutException)
                     {
                          throw new Exception(
                         "Failure: Timed out waiting for Location to be displayed.");
                     }
                     catch (Exception ex)
                     {
                         Console.WriteLine("❌ Error: " + ex.Message);
                         throw;
                     }
         });




           public void VerifyMoveTo() =>
         AllureLogger.LogStep("Verify Move To", () =>
         {
               try
               {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

                   // Dynamically locate the Move To column using idx="7"
                   By moveToLocator = By.XPath(
                       "//td[@role='gridcell' and " +
                       "contains(@class,'dojoxGridCell') and @idx='7']");

                   // Wait until Move To is displayed with a non-empty value
                   var moveToElement = wait.Until(drv =>
                   {
                       var cells = drv.FindElements(moveToLocator);
                       return cells.FirstOrDefault(e =>
                       e.Displayed &&
                       !string.IsNullOrWhiteSpace(e.Text));
                   });

                   if (moveToElement == null)
                   {
                       throw new Exception(
                       "Failure: Move To value was not found.");
                   }

                       string moveToValue = moveToElement.Text.Trim();

                   if (string.IsNullOrWhiteSpace(moveToValue))
                   {
                        throw new Exception(
                        "Failure: Move To field is empty.");
                   }

                      Console.WriteLine(
                      $"✅ Success: Move To value '{moveToValue}' is displayed.");
                   }
                   catch (WebDriverTimeoutException)
                   {
                       throw new Exception(
                       "Failure: Timed out waiting for Move To value to be displayed.");
                   }
                   catch (Exception ex)
                   {
                       Console.WriteLine("❌ Error: " + ex.Message);
                       throw;
                   }
         });


        public void VerifyRequested() =>
          AllureLogger.LogStep("Verify Requested", () =>
          {
               try
               {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

                     var requestedElement = wait.Until(drv =>
                     {
                         var cells = drv.FindElements(By.XPath(
                         "//td[@role='gridcell' and contains(@class,'dojoxGridCell')]"));

                         return cells.FirstOrDefault(e =>
                            e.Displayed &&
                            !string.IsNullOrWhiteSpace(e.Text) &&
                            (e.Text.Contains("/") || e.Text.Contains(":"))); // handles date or datetime
                     });

                          if (requestedElement == null)
                          {
                              throw new Exception("Failure: Requested value is not displayed in the grid.");
                          }

                           string displayedValue = requestedElement.Text?.Trim();

                          if (string.IsNullOrEmpty(displayedValue))
                          {
                              throw new Exception("Failure: Requested displayed value is empty or null.");
                          }

                            // Get attributes
                           string idx = requestedElement.GetAttribute("idx");
                           string role = requestedElement.GetAttribute("role");
                           string className = requestedElement.GetAttribute("class");

                           // Logs
                          Console.WriteLine($"✅ Success: Requested Value = {displayedValue}");
                          Console.WriteLine("📌 Element Stats:");
                          Console.WriteLine($"   - idx   : {idx}");
                          Console.WriteLine($"   - role  : {role}");
                          Console.WriteLine($"   - class : {className}");
                          }
                          catch (WebDriverTimeoutException)
                          {
                              throw new Exception("Failure: Timed out waiting for Requested value to be displayed.");
                          }
                          catch (Exception ex)
                          {
                              Console.WriteLine("❌ Error: " + ex.Message);
                              throw;
                          }
          });


            public void VerifyMoveByDate() =>
          AllureLogger.LogStep("Verify Move By Date", () =>
          {
              try
              {
                 // Wait 10 seconds for the page or element to load
                 Task.Delay(10000).Wait();

                 // Find the Requested element (dynamic date/time cell)
                 var requestedElement = driver.FindElement(
                      By.XPath("(//td[@role='gridcell' and contains(normalize-space(), '/')])[2]")
                 );

                 // Get displayed text (actual value shown in UI)
                 string displayedValue = requestedElement.Text?.Trim();

                 if (string.IsNullOrEmpty(displayedValue))
                 {
                     throw new Exception("Failure: Requested displayed value is empty or null.");
                 }

                 // Get element attribute "stats"
                 string idx = requestedElement.GetAttribute("idx");
                 string role = requestedElement.GetAttribute("role");
                 string className = requestedElement.GetAttribute("class");

                 // Log results
                 Console.WriteLine($"✅ Success: Requested Value = {displayedValue}");
                 Console.WriteLine($"📌 Element Stats:");
                 Console.WriteLine($"   - idx   : {idx}");
                 Console.WriteLine($"   - role  : {role}");
                 Console.WriteLine($"   - class : {className}");
                 }
                 catch (NoSuchElementException ex)
                 {
                    Console.WriteLine("❌ Error: Requested element not found - " + ex.Message);
                    throw;
                 }
                 catch (Exception ex)
                 {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                 }
          });


             public void VerifyDetails() =>
          AllureLogger.LogStep("Verify Details", () =>
          {
              try
              {
                 // Wait for page / grid to load
                 Task.Delay(5000).Wait();

                 // Dictionary of statuses and their selectors
                 var statusSelectors = new Dictionary<string, string>
                  {
                  { "Move Request 1", "(//td[normalize-space()='Move Request for rail unit U171806'])[1]" },
                  { "Move Request 2",  "(//td[normalize-space()='Move Request for rail unit U171201'])[1]" },
                  { "Move Request 3", "(//td[normalize-space()='Move Request for rail unit U171202'])[1]" },
                  { "Move Request 4", "(//td[normalize-space()='Move Request for rail unit U171203'])[1]" },
                  { "Move Request 5", "(//td[normalize-space()='Move Request for rail unit U379011'])[1]" },
                  };

                   bool statusFound = false;

                  foreach (var status in statusSelectors)
                  {
                     var elements = driver.FindElements(By.XPath(status.Value));

                      if (elements.Count > 0)
                      {
                         string statusValue = elements[0].Text?.Trim();

                         if (string.IsNullOrEmpty(statusValue))
                         {
                             throw new Exception($"Failure: {status.Key} status is displayed but value is empty.");
                         }

                         Console.WriteLine($"✅ Success: Status '{statusValue}' found using selector: {status.Value}");
                         statusFound = true;
                         break;
                      }
                  }

                 if (!statusFound)
                 {
                     throw new Exception("Failure: None of the expected statuses (STOPPED, INS, AFS) are displayed.");
                 }
                 }
                 catch (Exception ex)
                 {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                 }
          });


           public void TakeScreenshotOfMoveRequestDetailsTab() =>
          AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-027-SC01", () =>
          {
               try
               {
                  var takescreenshot = new TakeScreenShotPOM(driver);
                  string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-027-SC01.png";

                  takescreenshot.TakeScreenshot(driver, successPath);
               }
               catch (Exception ex)
               {
                   Console.WriteLine($"Screenshot failed: {ex.Message}");

                   // Attempt fallback screenshot on failure
                   var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-027-SC01_Failure.png";
                   var takescreenshot = new TakeScreenShotPOM(driver);

                    takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                    // Optional: Rethrow if test should fail
                    throw new Exception("Test failed while taking screenshot.", ex);
               }
          });





           // Move Request Tab - Update an Existing Move Request POM STEPS



          public void TakeScreenshotOfCreateAMoveRequestTestScenario() =>
         AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-028-SC01", () =>
         {
             try
             {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-028-SC01.png";

                takescreenshot.TakeScreenshot(driver, successPath);
             }
             catch (Exception ex)
             {
                 Console.WriteLine($"Screenshot failed: {ex.Message}");

                 // Attempt fallback screenshot on failure
                 var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-028-SC01_Failure.png";
                 var takescreenshot = new TakeScreenShotPOM(driver);

                 takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                 // Optional: Rethrow if test should fail
                 throw new Exception("Test failed while taking screenshot.", ex);
             }
         });

            public void ModifyMoveByDateField() =>
         AllureLogger.LogStep("I modify Move By Date field", () =>
         {
             var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

             // Open Stop Date picker
             var stopDatePickerIcon = By.CssSelector("#m20fc6152-img");
             wait.Until(SeleniumWaits.ElementToBeClickable(stopDatePickerIcon)).Click();

             // Get today's day (e.g. "30")
             string todayDay = DateTime.Today.Day.ToString();

             // Updated selector using your new base structure
             var todayDateCell = By.XPath(
                $"//*[@id='m20fc6152-tb_popup_date']//td[not(contains(@class,'dijitCalendarDisabledDate'))]/span[text()='{todayDay}']"
             );

             wait.Until(SeleniumWaits.ElementToBeClickable(todayDateCell)).Click();

             // Click OK button
             var okButton = By.XPath("//*[@id=\"m20fc6152-tb_popup\"]/tbody/tr[2]/td/button[1]");
             wait.Until(SeleniumWaits.ElementToBeClickable(okButton)).Click();
         });


         public void OpenSelectValueLookupOfDestination()
         {
            AllureLogger.LogStep("I open value lookup of Destination field", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#me944ada6-img"),
                    "I open value lookup of Destination field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
         }


          public void TakeScreenshotOfUpdateMoveRequestDetailsTestScenario() =>
         AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-028-SC02", () =>
         {
             try
             {
                 var takescreenshot = new TakeScreenShotPOM(driver);
                 string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-028-SC02.png";

                  takescreenshot.TakeScreenshot(driver, successPath);
             }
             catch (Exception ex)
             {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-028-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
             }
         });



        // Move Request Tab - Cancel a Move Request POM STEPS


         public void TakeScreenshotOfCreateMoveRequestTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-029-SC01", () =>
        {
          try
          {
              var takescreenshot = new TakeScreenShotPOM(driver);
              string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-029-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);
          }
          catch (Exception ex)
          {
              Console.WriteLine($"Screenshot failed: {ex.Message}");

              // Attempt fallback screenshot on failure
              var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-029-SC01_Failure.png";
              var takescreenshot = new TakeScreenShotPOM(driver);

              takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

              // Optional: Rethrow if test should fail
              throw new Exception("Test failed while taking screenshot.", ex);
          }
        });


        public void TakeScreenshotOfCancelledMoveRequestTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-029-SC02", () =>
        {
            try
            {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-029-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-029-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
            }
        });



        // At Location Tab - Allocate Unit to Service POM STEPS



          public void TakeScreenshotOfAllocatedUnitToServiceTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-030-SC01", () =>
        {
           try
           {
              var takescreenshot = new TakeScreenShotPOM(driver);
              string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-030-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
              Console.WriteLine($"Screenshot failed: {ex.Message}");

              // Attempt fallback screenshot on failure
              var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-030-SC01_Failure.png";
              var takescreenshot = new TakeScreenShotPOM(driver);

              takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

              // Optional: Rethrow if test should fail
              throw new Exception("Test failed while taking screenshot.", ex);
           }
        });



        // At Location Tab - View Units in the Yard POM STEPS



         public void TakeScreenshotOfViewUnitsInTheYardTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-031-SC01", () =>
        {
           try
           {
              var takescreenshot = new TakeScreenShotPOM(driver);
              string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-031-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
              Console.WriteLine($"Screenshot failed: {ex.Message}");

              // Attempt fallback screenshot on failure
              var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-031-SC01_Failure.png";
              var takescreenshot = new TakeScreenShotPOM(driver);

              takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

              // Optional: Rethrow if test should fail
              throw new Exception("Test failed while taking screenshot.", ex);
           }
        });



        // At Location Tab - Create Move Requests POM STEPS



        public void TakeScreenshotOfMoveRequestTestScenario() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-032-SC01", () =>
        {
            try
            {
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-032-SC01.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-032-SC01_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Verifying a Unit After its Arrival to the Yard POM STEPS

        public void ClickVerifyByEngineer()
        {
            AllureLogger.LogStep("I click Verify by Engineer", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var roadElement = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')])[1]")));

                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.ContextClick(roadElement).Perform();

                SafeActions.Click(driver,
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Verify by Engineer']"),
                    "I click Verify by Engineer");

                Task.Delay(3000).Wait();
            });
        }


        public void SelectUnitAttributes()
        {
            AllureLogger.LogStep("I select Unit Attributes", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m4f262e2e_tdrow_\\[C\\:0\\]_checkbox-cb\\[R\\:0\\]_img"),
                    "I select Unit Attributes");

                // Wait for 8 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectDialogButtonContinue()
        {
            AllureLogger.LogStep("I select dialog button Continue", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m5861c8c-pb"),
                    "I select dialog button Continue");

                // Wait for 8 seconds (or whatever delay you need)
                Task.Delay(20000).Wait();
            });
        }

            public void VerifyTheUnit() =>
        AllureLogger.LogStep("Verify unit number, AFS status and green colour", () =>
        {
             try
             {
                   WebDriverWait wait = new WebDriverWait(
                      driver,
                      TimeSpan.FromSeconds(50));

                   // Find a dynamically allocated Rail Unit with AFS status
                   var afsUnit = wait.Until(d =>
                   {
                        try
                        {
                             var elements = d.FindElements(By.XPath(
                                 "//span[contains(@class,'dijitTreeLabel')]" +
                                 "[.//span[contains(@class,'tree-train-ref-num')]]" +
                                 "[.//span[contains(@class,'tree-train-status') " +
                                 "and contains(@class,'tree-train-afs-status')]]"));

                             return elements.FirstOrDefault(element =>
                             element.Displayed);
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

                            if (afsUnit == null)
                            {
                                throw new Exception(
                                "Failure: No unit with AFS status was found.");
                            }

                           // Get dynamic Unit Number
                           string unitNumber = afsUnit
                           .FindElement(
                           By.CssSelector("span.tree-train-ref-num"))
                           .Text.Trim();

                           // Get Unit Status element
                           var statusElement = afsUnit
                           .FindElement(
                           By.CssSelector("span.tree-train-status"));

                           // Get Unit Status
                           string unitStatus = statusElement.Text.Trim();

                           // Get class used for the status colour
                           string statusClass = statusElement
                           .GetAttribute("class") ?? string.Empty;

                            // Verify Unit Number
                            if (string.IsNullOrWhiteSpace(unitNumber))
                            {
                                throw new Exception(
                                "Failure: Unit number is empty or null.");
                            }

                           // Verify status is AFS
                           if (!unitStatus.Equals(
                              "AFS",
                              StringComparison.OrdinalIgnoreCase))
                           {
                           throw new Exception(
                               $"Failure: Unit {unitNumber} does not have AFS status. " +
                               $"Expected 'AFS' but found '{unitStatus}'.");
                           }

                          // Verify AFS green status class
                           if (!statusClass.Contains("tree-train-afs-status"))
                           {
                               throw new Exception(
                                   $"Failure: Unit {unitNumber} has status {unitStatus}, " +
                                   "but the expected green AFS status is not displayed.");
                           }

                          Console.WriteLine(
                               $"Success: Unit {unitNumber} has status {unitStatus} " +
                               "and is displayed with the green AFS status.");
                          }
                          catch (WebDriverTimeoutException ex)
                          {
                          Console.WriteLine(
                             "Failure: No unit with green AFS status was found " +
                             "within 50 seconds.");

                             throw new Exception(
                                "No unit with green AFS status was found.",
                                ex);
                          }
                          catch (NoSuchElementException ex)
                          {
                              Console.WriteLine(
                                 "Failure: Unit, status or unit number element was not found - " +
                                  ex.Message);

                                 throw;
                          }
                          catch (Exception ex)
                          {
                              Console.WriteLine("Failure: " + ex.Message);
                              throw;
                          }
        });

        public void TakeScreenshotOfVerifiedUnit() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-033-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-033-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-033-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // View Tab - Block to a Unit POM STEPS


        public void AddABlockToAUnit()
        {
            AllureLogger.LogStep("I Add a block to a unit", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var roadElement = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("(//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')])[1]")));

                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.ContextClick(roadElement).Perform();

                SafeActions.Click(driver,
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Block/Unblock Unit']"),
                    "I Add a block to a unit");

                Task.Delay(10000).Wait();
            });
        }


              public void VerifyTheUnitIsBlocked() =>
         AllureLogger.LogStep("I verify the unit is blocked", () =>
         {
               try
               {
                      WebDriverWait wait = new WebDriverWait(
                          driver,
                          TimeSpan.FromSeconds(50));

                      // Find a unit that has the not-verified/blocked status
                      var blockedUnit = wait.Until(d =>
                      {
                             try
                             {
                                   var elements = d.FindElements(By.CssSelector(
                                   "span.dijitTreeLabel.brdfYardAssetLabel"));

                                   return elements.FirstOrDefault(element =>
                                   {
                                        if (!element.Displayed)
                                        {
                                            return false;
                                        }

                                        // Unit must have a unit number
                                        var unitNumberElements = element.FindElements(
                                        By.CssSelector("span.tree-train-ref-num"));

                                       // Unit must have the not-verified status
                                       var statusElements = element.FindElements(
                                          By.CssSelector(
                                          "span.tree-train-status.tree-train-notverified-status"));

                                      // Unit must have the verification warning
                                      var warningElements = element.FindElements(
                                          By.CssSelector(
                                          "span.tree-train-verify-warning"));

                                      return unitNumberElements.Any() &&
                                      statusElements.Any() &&
                                      warningElements.Any();
                      });
                                      }
                                      catch (StaleElementReferenceException)
                                      {
                                         return null;
                                      }
                                      catch (NoSuchElementException)
                                      {
                                          return null;
                                      }
               });

                                      if (blockedUnit == null)
                                      {
                                          throw new Exception(
                                          "Failure: No blocked/not-verified unit was found.");
                                      }

                                      // Get dynamic Unit Number
                                      string unitNumber = blockedUnit
                                      .FindElement(
                                      By.CssSelector("span.tree-train-ref-num"))
                                      .Text.Trim();

                                      // Get Unit Status
                                      var statusElement = blockedUnit
                                      .FindElement(
                                          By.CssSelector(
                                          "span.tree-train-status.tree-train-notverified-status"));

                                      string unitStatus = statusElement.Text.Trim();
                                      // Get verification warning
                                      var warningElement = blockedUnit
                                      .FindElement(
                                      By.CssSelector("span.tree-train-verify-warning"));

                                      string warningMessage = warningElement
                                      .GetAttribute("data-tip")?
                                      .Trim() ?? string.Empty;

                                      // Verify Unit Number
                                      if (string.IsNullOrWhiteSpace(unitNumber))
                                      {
                                            throw new Exception(
                                                "Failure: Blocked unit was found but " +
                                                "the unit number is empty.");
                                      }

                                      // Verify Status is AFS
                                      if (!unitStatus.Equals(
                                         "AFS",
                                          StringComparison.OrdinalIgnoreCase))
                                      {
                                          throw new Exception(
                                              $"Failure: Unit {unitNumber} does not have AFS status. " +
                                              $"Expected 'AFS' but found '{unitStatus}'.");
                                      }

                                      // Verify not-verified class
                                      string statusClass = statusElement
                                      .GetAttribute("class") ?? string.Empty;

                                      if (!statusClass.Contains(
                                         "tree-train-notverified-status"))
                                      {
                                           throw new Exception(
                                           $"Failure: Unit {unitNumber} does not have " +
                                           "the blocked/not-verified status.");
                                      }

                                     // Verify warning exists
                                     if (string.IsNullOrWhiteSpace(warningMessage))
                                     {
                                          throw new Exception(
                                             $"Failure: Unit {unitNumber} does not have " +
                                             "a verification warning.");
                                     }

                                    // Verify correct blocked warning
                                    if (!warningMessage.Contains(
                                        "not been verified by an engineer",
                                         StringComparison.OrdinalIgnoreCase))
                                    {
                                          throw new Exception(
                                               $"Failure: Unit {unitNumber} does not have the expected " +
                                               $"not-verified warning. Actual warning: " +
                                               $"'{warningMessage}'.");
                                    }

                                    Console.WriteLine(
                                        $"Success: Unit {unitNumber} is blocked/not verified. " +
                                        $"Status: {unitStatus}. " +
                                        $"Warning: {warningMessage}.");
                                    }
                                   catch (WebDriverTimeoutException ex)
                                   {
                                          Console.WriteLine(
                                              "Failure: No blocked/not-verified unit was found " +
                                              "within 50 seconds.");

                                           throw new Exception(
                                              "No blocked/not-verified unit was found.",
                                              ex);
                                   }
                                   catch (NoSuchElementException ex)
                                   {
                                         Console.WriteLine(
                                             "Failure: Blocked unit element was not found - " +
                                              ex.Message);

                                         throw;
                                   }
                                   catch (Exception ex)
                                   {
                                       Console.WriteLine(
                                       "Failure: " + ex.Message);

                                        throw;
                                   }
         });

        public void TakeScreenshotOfBlockedUnit() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-034-SC01", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-034-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-034-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });

        public void RemoveBlockFromAUnit()
        {
            AllureLogger.LogStep("I remove block from a unit", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                wait.IgnoreExceptionTypes(
                    typeof(NoSuchElementException),
                    typeof(StaleElementReferenceException),
                    typeof(ElementClickInterceptedException));

                // Locator for the first visible rail unit
                var railUnitLocator = By.XPath(
                    "(//span[contains(@class,'brdfYardAssetLabel') " +
                    "and starts-with(@id,'RAILUNIT_') " +
                    "and contains(@id,'_label')])[1]");

                // Wait until rail unit is visible and clickable
                var unitElement = wait.Until(d =>
                {
                    var element = d.FindElements(railUnitLocator)
                                   .FirstOrDefault(e =>
                                   {
                                       try
                                       {
                                           return e.Displayed && e.Enabled;
                                       }
                                       catch
                                       {
                                           return false;
                                       }
                                   });

                    return element;
                });

                if (unitElement == null)
                    throw new NoSuchElementException("Rail unit element was not visible or clickable.");

                // Scroll rail unit into view
                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", unitElement);

                Task.Delay(1000).Wait();

                // Open context menu
                new OpenQA.Selenium.Interactions.Actions(driver)
                    .MoveToElement(unitElement)
                    .ContextClick()
                    .Perform();

                Task.Delay(1000).Wait();

                // Stable locator using menu text
                var blockUnblockUnitLocator = By.XPath(
                    "//td[normalize-space()='Block/Unblock Unit']");

                // Wait until Block/Unblock Unit menu option is visible
                var menuTextCell = wait.Until(d =>
                {
                    return d.FindElements(blockUnblockUnitLocator)
                            .FirstOrDefault(e =>
                            {
                                try
                                {
                                    return e.Displayed && e.Enabled;
                                }
                                catch
                                {
                                    return false;
                                }
                            });
                });

                if (menuTextCell == null)
                    throw new NoSuchElementException(
                        "Block/Unblock Unit menu option was not visible or clickable.");

                // Scroll into view
                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", menuTextCell);

                Task.Delay(500).Wait();

                try
                {
                    var clickableMenuItem = wait.Until(d =>
                    {
                        try
                        {
                            var textCell = d.FindElement(blockUnblockUnitLocator);
                            var row = textCell.FindElement(By.XPath("./ancestor::tr[1]"));

                            return row.Displayed && row.Enabled ? row : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(clickableMenuItem)
                        .Click()
                        .Perform();
                }
                catch
                {
                    // Fallback JS click
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", menuTextCell);
                }

                // Wait until menu disappears
                wait.Until(d =>
                {
                    var remaining = d.FindElements(blockUnblockUnitLocator)
                                     .Where(e =>
                                     {
                                         try
                                         {
                                             return e.Displayed;
                                         }
                                         catch
                                         {
                                             return false;
                                         }
                                     });

                    return !remaining.Any();
                });

                Task.Delay(20000).Wait();
            });
        }

            public void VerifyTheUnitIsUnblocked() =>
        AllureLogger.LogStep("I verify the current unit status and colour", () =>
        {
            try
            {
                  WebDriverWait wait = new WebDriverWait(
                     driver,
                     TimeSpan.FromSeconds(50));

                  // Find the Rail Unit dynamically.
                  // Do not depend on dijitTreeRowSelected because
                  // the current row may have aria-selected="false".
                  var currentUnit = wait.Until(d =>
                  {
            try
            {
                       var railUnits = d.FindElements(By.XPath(
                          "//div[starts-with(@id,'RAILUNIT_')]" +
                          "[.//span[contains(@class,'tree-train-ref-num')]]" +
                          "[.//span[contains(@class,'tree-train-status')]]"));

                       return railUnits.FirstOrDefault(element =>
                       element.Displayed);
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

                       if (currentUnit == null)
                       {
                          throw new Exception(
                          "Failure: No Rail Unit was found.");
                       }

                      // Get dynamic Unit Number
                      string unitNumber = currentUnit
                      .FindElement(
                      By.CssSelector("span.tree-train-ref-num"))
                      .Text.Trim();

                      if (string.IsNullOrWhiteSpace(unitNumber))
                      {
                         throw new Exception(
                         "Failure: Rail Unit was found but unit number is empty.");
                      }

                     // Get current Unit Status element
                     var statusElement = currentUnit
                     .FindElement(
                     By.CssSelector("span.tree-train-status"));

                     // Get current Unit Status
                     string unitStatus = statusElement
                     .Text.Trim();

                     if (string.IsNullOrWhiteSpace(unitStatus))
                     {
                         throw new Exception(
                         $"Failure: Unit {unitNumber} does not have a status.");
                     }

                     // Get status CSS classes
                     string statusClass = statusElement
                     .GetAttribute("class") ?? string.Empty;

                     // Get actual rendered text colour
                     string textColour = statusElement
                     .GetCssValue("color");

                     // Get actual rendered background colour
                     string backgroundColour = statusElement
                     .GetCssValue("background-color");

                    // Get Rail Unit container class.
                    // This can also indicate the current status colour/border.
                    string unitContainerClass = currentUnit
                    .GetAttribute("class") ?? string.Empty;

                    // Determine the current application status type
                    string statusType;

                    if (statusClass.Contains(
                       "tree-train-afs-status"))
                    {
                       statusType = "AFS";
                    }
                    else if (statusClass.Contains(
                       "tree-train-notverified-status"))
                    {
                       statusType = "NOT VERIFIED";
                    }
                    else if (statusClass.Contains(
                        "tree-train-stopped-status"))
                    {
                        statusType = "STOPPED";
                    }
                    else
                    {
                        statusType = "UNKNOWN";
                    }

                    // Check verification warning
                    var warningElements = currentUnit
                    .FindElements(
                    By.CssSelector(
                    "span.tree-train-verify-warning"));

                    bool hasVerificationWarning =
                    warningElements.Any();

                    string warningMessage = string.Empty;

                    if (hasVerificationWarning)
                    {
                        warningMessage = warningElements
                        .First()
                        .GetAttribute("data-tip")?
                        .Trim() ?? string.Empty;
                    }

                   // Determine verification state
                   string verificationState;

                   if (statusClass.Contains(
                       "tree-train-notverified-status") ||
                        unitContainerClass.Contains(
                       "tree-train-notverified-status-border") ||
                        hasVerificationWarning)
                   {
                        verificationState = "BLOCKED / NOT VERIFIED";
                   }
                   else
                   {
                       verificationState = "UNBLOCKED / VERIFIED";
                   }

                   // Log current Unit information
                   Console.WriteLine(
                   $"Unit Number: {unitNumber}");

                   Console.WriteLine(
                   $"Current Status: {unitStatus}");

                   Console.WriteLine(
                   $"Status Type: {statusType}");

                   Console.WriteLine(
                   $"Verification State: {verificationState}");

                   Console.WriteLine(
                   $"Text Colour: {textColour}");

                   Console.WriteLine(
                   $"Background Colour: {backgroundColour}");

                   Console.WriteLine(
                   $"Status Class: {statusClass}");

                   Console.WriteLine(
                   $"Unit Container Class: {unitContainerClass}");

                   if (hasVerificationWarning)
                   {
                       Console.WriteLine(
                       $"Verification Warning: {warningMessage}");
                   }

                   Console.WriteLine(
                       $"Success: Unit {unitNumber} current status is " +
                       $"{unitStatus}. Status type is {statusType}. " +
                       $"Verification state is {verificationState}. " +
                       $"Text colour is {textColour}. " +
                       $"Background colour is {backgroundColour}.");
                   }
                   catch (WebDriverTimeoutException ex)
                   {
                       Console.WriteLine(
                       "Failure: No Rail Unit was found within 50 seconds.");

                        throw new Exception(
                           "Rail Unit was not found.",
                            ex);
                   }
                   catch (NoSuchElementException ex)
                   {
                       Console.WriteLine(
                            "Failure: Rail Unit status element was not found - " +
                            ex.Message);

                        throw;
                   }
                   catch (Exception ex)
                   {
                       Console.WriteLine(
                       "Failure: " + ex.Message);

                          throw;
                   }
        });

        public void TakeScreenshotOfUnblockedUnit() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-034-SC02", () =>
        {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-034-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-034-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
        });




        // In Service / Arriving Tab - Arrive a Consist POM STEPS

         public void SelectActionManageConsist()
         {
             AllureLogger.LogStep("I select action Manage Consist", () =>
             {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Wait for action menus
                wait.Until(d => d.FindElements(By.CssSelector("span.action-menu")).Count > 0);

                var actionMenu = driver.FindElements(By.CssSelector("span.action-menu"))
                                       .FirstOrDefault(x => x.Displayed);

                if (actionMenu == null)
                    throw new NoSuchElementException("No visible action menu was found.");

                // Scroll into view
                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", actionMenu);

                Task.Delay(500).Wait();

                // Click action menu
                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Wait for Manage Consist menu item to appear
                wait.Until(d => d.FindElements(By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Consist']")).Count > 0);

                IWebElement manageConsistOption = null;

                // ✅ Try ID first (updated to your new element)
                try
                {
                    manageConsistOption = wait.Until(
                        SeleniumWaits.ElementToBeClickable(
                            By.Id("dijit_MenuItem_9_text")));
                }
                catch
                {
                    // ✅ Fallback (dynamic & stable)
                    manageConsistOption = wait.Until(
                        SeleniumWaits.ElementToBeClickable(
                            By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Consist']")));
                }

                // Scroll into view
                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView(true);", manageConsistOption);

                Task.Delay(300).Wait();

                // Click menu option
                try
                {
                    manageConsistOption.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", manageConsistOption);
                }

                // Wait for menu to disappear
                wait.Until(d =>
                    !d.FindElements(By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Manage Consist']"))
                      .Any(e => e.Displayed));
             });
         }


               public void FilterConsist(string yardAsset, string status) =>
          AllureLogger.LogStep($"I filter table with Yard Asset '{yardAsset}' and Status '{status}'", () =>
          {
                try
                {
                     var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
 
                     // ✅ Step 1: Click Filter menu
                     var filterMenuLocator = By.Id("mec9848de-lb2");

                     var filterMenu = wait.Until(drv =>
                     {
                        var elements = drv.FindElements(filterMenuLocator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                     });

                      if (filterMenu == null)
                      throw new Exception("Failure: Filter menu not found.");

                     try
                     {
                        filterMenu.Click();
                     }
                     catch
                     {
                         ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", filterMenu);
                     }

                       // ✅ Step 2: Enter Yard Asset (Column C:0)
                       var yardAssetLocator = By.CssSelector("#mec9848de_tfrow_\\[C\\:0\\]_txt-tb");

                       var yardAssetField = wait.Until(drv =>
                       {
                           var elements = drv.FindElements(yardAssetLocator);
                           return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                       });

                          if (yardAssetField == null)
                          throw new Exception("Failure: Yard Asset field not available.");

                          yardAssetField.Click();
                          yardAssetField.Clear();
                          yardAssetField.SendKeys(yardAsset);
 
                        // ✅ Step 3: Enter Status (Column C:1)
                        var statusLocator = By.CssSelector("#mec9848de_tfrow_\\[C\\:1\\]_txt-tb");

                        var statusField = wait.Until(drv =>
                        {
                            var elements = drv.FindElements(statusLocator);
                            return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                        });

                         if (statusField == null)
                         throw new Exception("Failure: Status field not available.");

                         statusField.Click();
                         statusField.Clear();
                         statusField.SendKeys(status);
                         statusField.SendKeys(Keys.Enter); // ✅ trigger filter

                         // ✅ Step 4: Wait for grid refresh
                        wait.Until(drv =>
                        {
                           var cells = drv.FindElements(By.XPath("//td[@role='gridcell']"));
                           return cells.Any(e => e.Displayed);
                        });
                        }
                        catch (WebDriverTimeoutException)
                        {
                           throw new Exception("Failure: Unable to apply filters within timeout.");
                        }
                        catch (Exception ex)
                        {
                           Console.WriteLine("❌ Error: " + ex.Message);
                           throw;
                        }
          });

            public void SelectNoRecordConsistTableRecords(int recordNumber) =>
          AllureLogger.LogStep($"I Select No {recordNumber} From Consist Table Records", () =>
          {
              // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
              int zeroBasedIndex = recordNumber - 1;

              // Build dynamic Id selector by replacing the row index [R:x]
              string selector = $"mec9848de_tdrow_[C:3]_button_NONE-pb[R:{zeroBasedIndex}]";

               SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Consist Table Records");
               Task.Delay(8000).Wait();
          });

          public void RemoveNoUnarrivedUnits(int recordNumber) =>
          AllureLogger.LogStep($"I Remove No {recordNumber} Unarrived Units", () =>
          {
              // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
              int zeroBasedIndex = recordNumber - 1;

              // Build dynamic Id selector by replacing the row index [R:x]
              string selector = $"m75911964_tdrow_[C:4]_button_NONE-pb[R:{zeroBasedIndex}]";

              SafeActions.Click(driver, By.Id(selector),
              $"I Remove No {recordNumber} Unarrived Units");
              Task.Delay(8000).Wait();
          });


          public void UpdateConsist()
          {
              AllureLogger.LogStep("I Update Consist", () =>
              {

                SafeActions.Click(driver,
                    By.CssSelector("#m3eff89ef-pb"),
                    "I Update Consist");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(8000).Wait();
              });
          }




        // Available for Service Tab - View the Units that are Available for Service POM STEPS




        public void TakeScreenshotOfAvailableForServiceTab() =>
         AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-036-SC01", () =>
         {
           try
           {
                Task.Delay(8000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-036-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-036-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
         });


        // Add Unit to the Depot POM STEPS


          public void OpenRoadsBRDFMenu() =>
          AllureLogger.LogStep("Open Roads (BRDF) Menu", () =>
             SafeActions.Click(driver, By.Id("menu0_BRDF_MODULE_sub_changeapp_BRDFRD_a_tnode"),
                           "Open Roads (BRDF) Menu"));


         public void FilterTableRoads(string Road) =>
         AllureLogger.LogStep($"I filter table Road with '{Road}'", () =>
         {
             By filterFieldRoad = By.CssSelector("#m6a7dfd2f_tfrow_\\[C\\:3\\]_txt-tb");

             WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
             IWebElement RoadField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldRoad));

             RoadField.Click();
             RoadField.Clear();
             RoadField.SendKeys(Road);
             RoadField.SendKeys(Keys.Enter);
             Task.Delay(5000).Wait();
         });

           public void SelectNoRecordRoadsTableRecords(int recordNumber) =>
         AllureLogger.LogStep($"I Select No {recordNumber} From Roads Table Records", () =>
         {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"m6a7dfd2f_tdrow_[C:1]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Roads Table Records");
           Task.Delay(8000).Wait();
         });


        public void IClickButtonSelectExistingRailUnit()
        {
            AllureLogger.LogStep("Click button Select Existing Rail Unit", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

                By buttonLocator = By.CssSelector("#md3a36d81_bg_button_selectexistingrailunit-pb");

                var button = wait.Until(
                    SeleniumWaits.ElementExists(buttonLocator)
                );

                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", button);

                wait.Until(
                    SeleniumWaits.ElementToBeClickable(buttonLocator)
                );

                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToElement(button)
                       .Pause(TimeSpan.FromMilliseconds(500))
                       .Perform();

                try
                {
                    button.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();", button);
                }
            });
        }

        public void IClickFilterTableOption() =>
       AllureLogger.LogStep("click button Select Existing Rail Unit", () =>
          SafeActions.Click(driver, By.Id("m26e15322-lb2"),
                        "click button Select Existing Rail Unit"));


        public void FilterTableExistingRailUnit(string Status) =>
        AllureLogger.LogStep($"I filter table Status with '{Status}'", () =>
        {
            By filterFieldStatus = By.CssSelector("#m26e15322_tfrow_\\[C\\:3\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            IWebElement StatusField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldStatus));

            StatusField.Click();
            StatusField.Clear();
            StatusField.SendKeys(Status);
            StatusField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });

        public void SelectNoRecordRailUnitsTableRecords(int recordNumber) =>
        AllureLogger.LogStep($"I Select No {recordNumber} From Rail Units Table Records", () =>
        {
           int zeroBasedIndex = recordNumber - 1;

           string selector = $"m26e15322_tdrow_[C:0]_tbselrow-ti[R:{zeroBasedIndex}]_img";

           SafeActions.Click(
              driver,
              By.Id(selector),
              $"I Select No {recordNumber} Record From Rail Units Table Records");

           Task.Delay(8000).Wait();
        });


         public void IClickSelectButton() =>
       AllureLogger.LogStep("I click Select button", () =>
          SafeActions.Click(driver, By.CssSelector("#m6f406d98-pb"),
                        "I click Select button"));


        public void VerifyRailUnit() =>
       AllureLogger.LogStep("Verify Rail Unit", () =>
       {
           try
           {
               // Wait 5 seconds for the page or element to load
               Task.Delay(5000).Wait();

               // Find the Related Rail Unit element by CSS selector
               var relatedRailUnit = driver.FindElement(By.CssSelector("#md3a36d81_tdrow_\\[C\\:1\\]_txt-tb\\[R\\:0\\]"));

               // Get the 'value' attribute of the element
               string RailunitNumber = relatedRailUnit.GetAttribute("value");

               // Check if the rail unit number is null or empty
               if (string.IsNullOrEmpty(RailunitNumber))
               {
                   throw new Exception("Failure: Rail unit number is empty or null.");
               }

               // Log success with the rail unit number
               Console.WriteLine("Success: Rail unit number is " + RailunitNumber);
           }
           catch (NoSuchElementException ex)
           {
               Console.WriteLine("Error: Rail Unit element not found - " + ex.Message);
               throw;
           }
           catch (Exception ex)
           {
               Console.WriteLine("Error: " + ex.Message);
               throw;
           }
       });

         public void TakeScreenshotOfAddUnitToTheDepotTest() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-0074-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-0074-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-0074-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



        //  Depot View - Update Traincare Work Orders POM STEPS



        public void SelectViewTraincareWorkOrdersFromTheActionMenu()
        {
            AllureLogger.LogStep("Select View Train Care Work Orders from Action Menu", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
                wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

                // Find first visible Unit dynamically
                By unitLocator = By.XPath(
                    "//span[starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]"
                );

                var unitElement = wait.Until(
                    SeleniumWaits.ElementExists(unitLocator)
                );

                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", unitElement);

                wait.Until(
                    SeleniumWaits.ElementToBeClickable(unitLocator)
                );

                // Right-click the Unit
                var actions = new OpenQA.Selenium.Interactions.Actions(driver);
                actions.MoveToElement(unitElement)
                       .Pause(TimeSpan.FromMilliseconds(500))
                       .ContextClick(unitElement)
                       .Perform();

                // Wait for "View Train Care Work Orders" menu item
                By menuItemLocator = By.XPath(
                    "//td[normalize-space()='View Train Care Work Orders']"
                );

                var menuItem = wait.Until(
                    SeleniumWaits.ElementToBeClickable(menuItemLocator)
                );

                // Click menu item
                try
                {
                    menuItem.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].click();", menuItem);
                }

                Task.Delay(3000).Wait();
            });
        }

         public void CompleteNoCleaningTaskInTheTraincareWorkOrdersTable(int recordNumber) =>
        AllureLogger.LogStep($"I complete no.{recordNumber} cleaning task in the Traincare work orders table", () =>
        {
            int zeroBasedIndex = recordNumber - 1;
 
             var locator = By.XPath(
             $"//img[contains(@id,'_tdrow_[C:7]_hyperlink-lb[R:{zeroBasedIndex}]_image') and @alt='Complete Cleaning Task']");

              SafeActions.Click(
                 driver,
                 locator,
                 $"I complete no.{recordNumber} cleaning task in the Traincare work orders table");

                   Task.Delay(3000).Wait();
        });


        public void ClickDialogOKButtonOfViewTraincareWorkOrders()
        {
            AllureLogger.LogStep("I click dialog OK button of View Traincare work orders", () =>
            {
                // Click the OK dialog button
                SafeActions.Click(driver,
                    By.CssSelector("#mbc7bd441-pb"),
                    "I click OK dialog button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(5000).Wait();
            });
        }

        public void TakeScreenshotOfUpdateTraincareWorkOrdersTest() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-037-SC01", () =>
        {
            try
            {
                Task.Delay(8000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-037-SC01.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-037-SC01_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });


        public void TakeScreenshotOfCompletedCleaningTaskInTheTraincareWorkOrdersTable() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-037-SC02", () =>
        {
            try
            {
                Task.Delay(8000).Wait();
                var takescreenshot = new TakeScreenShotPOM(driver);
                string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-037-SC02.png";

                takescreenshot.TakeScreenshot(driver, successPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                // Attempt fallback screenshot on failure
                var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-037-SC02_Failure.png";
                var takescreenshot = new TakeScreenShotPOM(driver);

                takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

                // Optional: Rethrow if test should fail
                throw new Exception("Test failed while taking screenshot.", ex);
            }
        });




        // Depot View - Verify by engineer POM STEPS

        public void SelectAPinkBackgroundUnitOnTheAtLocationTab()
        {
            AllureLogger.LogStep("I select a pink background unit on the At Location Tab", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                var unit = wait.Until(
                    SeleniumWaits.ElementExists(
                        By.XPath("//span[contains(@class,'train-unitsincompo')]")));

                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});", unit);

                try
                {
                    unit.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", unit);
                }

                Task.Delay(3000).Wait();
            });
        }


        public void SelectActionAddUnitAttributesToPinkBackgroundUnit()
        {
            AllureLogger.LogStep("I select Action > Verify by Engineer for the pink background unit", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Locate the pink unit row
                var pinkUnit = wait.Until(
                    SeleniumWaits.ElementExists(
                        By.XPath("//span[contains(@class,'train-unitsincompo')]")));

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", pinkUnit);

                // Find the action menu associated with the same row
                var actionMenu = pinkUnit.FindElement(
                    By.XPath("./ancestor::tr//span[contains(@class,'action-menu')]"));

                wait.Until(d => actionMenu.Displayed && actionMenu.Enabled);

                try
                {
                    actionMenu.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", actionMenu);
                }

                // Select Verify by Engineer
                var verifyByEngineer = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Verify by Engineer']")));

                ((IJavaScriptExecutor)driver)
                    .ExecuteScript("arguments[0].scrollIntoView(true);", verifyByEngineer);

                try
                {
                    verifyByEngineer.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", verifyByEngineer);
                }

                Task.Delay(3000).Wait();
            });
        }

        public void TakeScreenshotOfVerifyByEngineer() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-038-SC01", () =>
       {
           try
           {
               Task.Delay(8000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-038-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-038-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Depot View - Managing Placeholders POM STEPS


        public void SelectManageConsists()
        {
            AllureLogger.LogStep("I select Manage Consist", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                wait.IgnoreExceptionTypes(
                    typeof(StaleElementReferenceException),
                    typeof(NoSuchElementException)
                );

                // 1. Locator for the Not Verified consist connector
                By connectorLocator = By.CssSelector(
                    "div.compo-unit-connector.tree-train-notverified-status-border"
                );

                // 2. Find the first visible/leftmost connector
                var connectorElement = wait.Until(d =>
                {
                    try
                    {
                        var connectors = d.FindElements(connectorLocator)
                            .Where(e =>
                            {
                                try
                                {
                                    return e.Displayed;
                                }
                                catch (StaleElementReferenceException)
                                {
                                    return false;
                                }
                            })
                            .OrderBy(e => e.Location.X)
                            .ToList();

                        return connectors.Count > 0 ? connectors[0] : null;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return null;
                    }
                });

                if (connectorElement == null)
                {
                    throw new NoSuchElementException(
                        "No visible Not Verified consist connector was found."
                    );
                }

                // 3. Scroll connector into view
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'center'});",
                    connectorElement
                );

                // 4. Re-find connector before right-click to avoid stale element
                connectorElement = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElements(connectorLocator)
                            .Where(e => e.Displayed)
                            .OrderBy(e => e.Location.X)
                            .FirstOrDefault();
                    }
                    catch (StaleElementReferenceException)
                    {
                        return null;
                    }
                });

                if (connectorElement == null)
                {
                    throw new NoSuchElementException(
                        "Not Verified consist connector became unavailable before right-click."
                    );
                }

                // 5. Right-click the connector
                try
                {
                    var actions = new OpenQA.Selenium.Interactions.Actions(driver);

                    actions
                        .MoveToElement(connectorElement)
                        .ContextClick(connectorElement)
                        .Perform();
                }
                catch (StaleElementReferenceException)
                {
                    // Re-find the connector if DOM refreshed
                    connectorElement = wait.Until(d =>
                    {
                        try
                        {
                            return d.FindElements(connectorLocator)
                                .Where(e => e.Displayed)
                                .OrderBy(e => e.Location.X)
                                .FirstOrDefault();
                        }
                        catch (StaleElementReferenceException)
                        {
                            return null;
                        }
                    });

                    if (connectorElement == null)
                    {
                        throw new NoSuchElementException(
                            "Unable to re-find the connector for right-click."
                        );
                    }

                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(connectorElement)
                        .ContextClick(connectorElement)
                        .Perform();
                }

                // 6. Locate Manage Consist from context menu
                By menuItemLocator = By.XPath(
                    "//td[contains(@class,'dijitMenuItemLabel') " +
                    "and normalize-space(.)='Manage Consist']"
                );

                // 7. Wait for visible Manage Consist option
                var menuItem = wait.Until(d =>
                {
                    try
                    {
                        return d.FindElements(menuItemLocator)
                            .FirstOrDefault(e => e.Displayed && e.Enabled);
                    }
                    catch (StaleElementReferenceException)
                    {
                        return null;
                    }
                });

                if (menuItem == null)
                {
                    throw new NoSuchElementException(
                        "Manage Consist menu option was not found."
                    );
                }

                // 8. Click Manage Consist
                try
                {
                    menuItem.Click();
                }
                catch (ElementClickInterceptedException)
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", menuItem);
                }
                catch (StaleElementReferenceException)
                {
                    // Re-find the menu option before clicking
                    menuItem = wait.Until(d =>
                    {
                        try
                        {
                            return d.FindElements(menuItemLocator)
                                .FirstOrDefault(e => e.Displayed && e.Enabled);
                        }
                        catch (StaleElementReferenceException)
                        {
                            return null;
                        }
                    });

                    if (menuItem == null)
                    {
                        throw new NoSuchElementException(
                            "Manage Consist menu option became unavailable before click."
                        );
                    }

                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", menuItem);
                }

                Task.Delay(3000).Wait();
            });
        }


        public void TakeScreenshotOfManagingPlaceholders() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-040-SC01", () =>
       {
           try
           {
               Task.Delay(8000).Wait();
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-040-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-040-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });



        // Reports - Departure history Report POM STEPS


        public void SelectDepotMenuRunReports()
        {
            AllureLogger.LogStep("I select Depot Menu -> Run Reports", () =>
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                    // Click Depot Menu
                    var depotMenuLocator = By.Id("depotMenuTrigger");

                    var depotMenu = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(depotMenuLocator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (depotMenu == null)
                    {
                        throw new Exception("Failure: Depot Menu trigger not found.");
                    }

                    try
                    {
                        depotMenu.Click();
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver)
                            .ExecuteScript("arguments[0].click();", depotMenu);
                    }

                    // Click Run Reports
                    var runReportsLocator = By.XPath(
                        "//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Run Reports']");

                    var runReports = wait.Until(drv =>
                    {
                        var elements = drv.FindElements(runReportsLocator);
                        return elements.FirstOrDefault(e => e.Displayed && e.Enabled);
                    });

                    if (runReports == null)
                    {
                        throw new Exception("Failure: Run Reports menu item not found.");
                    }

                    try
                    {
                        wait.Until(
                            SeleniumWaits.ElementToBeClickable(runReportsLocator));

                        runReports.Click();
                    }
                    catch
                    {
                        ((IJavaScriptExecutor)driver)
                            .ExecuteScript("arguments[0].click();", runReports);
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Failure: Depot Menu or Run Reports was not clickable within timeout.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error: " + ex.Message);
                    throw;
                }
            });
        }


        public void FilterTableReports(string Reports) =>
        AllureLogger.LogStep($"I filter Reports table records: {Reports}", () =>
        {
            By filterFieldReports = By.CssSelector("#mb097fa5b_tfrow_\\[C\\:0\\]_txt-tb");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
            IWebElement ReportsField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldReports));

            ReportsField.Click();
            ReportsField.Clear();
            ReportsField.SendKeys(Reports);
            ReportsField.SendKeys(Keys.Enter);
            Task.Delay(5000).Wait();
        });


         public void SelectNoRecordReportsTableRecords(int recordNumber) =>
        AllureLogger.LogStep($"I Select No {recordNumber} From Reports Table Records", () =>
        {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"mb097fa5b_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Reports Table Records");
           Task.Delay(5000).Wait();
        });


        public void SetStartDate()
        {
            AllureLogger.LogStep("I set Start Date", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Calculate date 3 months back from today
                DateTime targetDate = DateTime.Today.AddMonths(-3);

                // Format: dd/MM/yyyy 00:00:00
                string startDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var startDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(
                        By.CssSelector("input[constraints*=\"Start Date and Time:\"]"))
                );

                // Click into Start Date field
                startDateField.Click();

                // Clear existing value
                startDateField.SendKeys(Keys.Control + "a");
                startDateField.SendKeys(Keys.Delete);

                // Enter Start Date
                startDateField.SendKeys(startDateValue);

                // Trigger field validation
                startDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"Start Date Set To: {startDateValue}");

                Task.Delay(2000).Wait();
            });
        }

        public void SetEndDate()
        {
            AllureLogger.LogStep("I set End Date", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Today's date
                DateTime targetDate = DateTime.Today;

                // Format: 18/08/2026 00:00:00
                string endDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var endDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("input[constraints*=\"End Date and Time:\"]"))
                );

                // Click into field
                endDateField.Click();

                // Clear existing value
                endDateField.SendKeys(Keys.Control + "a");
                endDateField.SendKeys(Keys.Delete);

                // Enter today's date and time
                endDateField.SendKeys(endDateValue);

                // Trigger Maximo validation
                endDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"End Date Set To: {endDateValue}");

                Task.Delay(3000).Wait();
            });
        }

        public void SelectValueLookupOfChangedByField()
        {
            AllureLogger.LogStep("I select value lookup of changed By field", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("img[ev='mxrauditpeople'][title='Select Value']"),
                    "I select value lookup of changed By field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


          public void FilterTablePerson(string Person) =>
        AllureLogger.LogStep($"I filter Person table records: {Person}", () =>
        {
             By filterFieldPerson = By.CssSelector(
             "input.tablefilterfield.queryField[id*='[C:1]']");

             WebDriverWait wait = new WebDriverWait(
                 driver,
                 TimeSpan.FromSeconds(50));

              IWebElement PersonField = wait.Until(
              SeleniumWaits.ElementToBeClickable(filterFieldPerson));
             PersonField.Click();
             PersonField.SendKeys(Keys.Control + "a");
             PersonField.SendKeys(Keys.Delete);
             PersonField.SendKeys(Person);
             PersonField.SendKeys(Keys.Enter);
             Task.Delay(5000).Wait();
        });


        public void SelectNoRecordPersonTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Person Table Records", () =>
       {
            int zeroBasedIndex = recordNumber - 1;

            // Dynamic selector for row selection image
            string selector = $"lookup_page3_tdrow_[C:0]_tbselrow-ti[R:{zeroBasedIndex}]_img";

            SafeActions.Click(
               driver,
               By.Id(selector),
               $"I Select No {recordNumber} Record From Person Table Records");
            Task.Delay(5000).Wait();
       });


        public void ClickOKButton()
        {
            AllureLogger.LogStep("I click the OK button", () =>
            {
                SafeActions.Click(
                    driver,
                    By.XPath("//button[@type='button' and normalize-space()='OK']"),
                    "I click the OK button");

                Task.Delay(5000).Wait();
            });
        }

        public void TakeScreenshotOfDepartureHistoryReport() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-075-SC01", () =>
       {
          try
          {
              var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
              string parentWindow = driver.CurrentWindowHandle;
             // Wait for report window/tab to open
             wait.Until(d => d.WindowHandles.Count > 1);

             // Switch to report window
             foreach (string windowHandle in driver.WindowHandles)
             {
                if (windowHandle != parentWindow)
                {
                    driver.SwitchTo().Window(windowHandle);
                    break;
                }
             }
 
             // Maximise report window
             driver.Manage().Window.Maximize();

             // Wait for page/report to fully load
             wait.Until(d =>
                ((IJavaScriptExecutor)d)
                    .ExecuteScript("return document.readyState")
                    .ToString().Equals("complete"));

             // Additional wait for report rendering
             Task.Delay(5000).Wait();

             var takescreenshot = new TakeScreenShotPOM(driver);

             string successPath =
                @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-075-SC01.png";

             takescreenshot.TakeScreenshot(driver, successPath);

             Console.WriteLine($"Screenshot saved: {successPath}");

             // Optional: switch back to parent window
              driver.SwitchTo().Window(parentWindow);
             }
            catch (Exception ex)
            {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

              try
              {
                  var takescreenshot = new TakeScreenShotPOM(driver);

                 string failurePath =
                    @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-075-SC01_Failure.png";

                 takescreenshot.TakeScreenshot(driver, failurePath);
            }
              catch
              {
                 // Ignore screenshot failures
              }

              throw new Exception(
                "Test failed while taking screenshot of Departure History Report.",
                ex);
          }
       });




        // Reports - Arrivals History Reports POM STEPS

        

        public void SetArrivalsStartDate()
        {
            AllureLogger.LogStep("I set arrivals start date", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Calculate date 6 months back from today
                DateTime targetDate = DateTime.Today.AddMonths(-8);

                // Format: 15/01/2026 00:00:00
                string startDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var startDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("input[constraints*=\"label:'Start Date'\"]")));

                // Click into field
                startDateField.Click();

                // Clear existing value
                startDateField.SendKeys(Keys.Control + "a");
                startDateField.SendKeys(Keys.Delete);

                // Enter new value
                startDateField.SendKeys(startDateValue);

                // Trigger field validation
                startDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"Start Date Set To: {startDateValue}");

                Task.Delay(2000).Wait();
            });
        }

        public void SetArrivalsEndDate()
        {
            AllureLogger.LogStep("I set arrivals end date", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Today's date
                DateTime targetDate = DateTime.Today;

                // Format: 18/08/2026 00:00:00
                string endDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var endDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("input[constraints*=\"label:'End Date'\"]"))
                );

                // Click into field
                endDateField.Click();

                // Clear existing value
                endDateField.SendKeys(Keys.Control + "a");
                endDateField.SendKeys(Keys.Delete);

                // Enter today's date and time
                endDateField.SendKeys(endDateValue);

                // Trigger Maximo validation
                endDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"End Date Set To: {endDateValue}");

                Task.Delay(3000).Wait();
            });
        }


          public void TakeScreenshotOfArrivalsHistoryReport() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-076-SC01", () =>
        {
           try
           {
              var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
              string parentWindow = driver.CurrentWindowHandle;
              // Wait for report window/tab to open
              wait.Until(d => d.WindowHandles.Count > 1);

              // Switch to report window
              foreach (string windowHandle in driver.WindowHandles)
              {
                  if (windowHandle != parentWindow)
                  {
                      driver.SwitchTo().Window(windowHandle);
                      break;
                  }
              }

              // Maximise report window
              driver.Manage().Window.Maximize();

              // Wait for page/report to fully load
              wait.Until(d =>
                  ((IJavaScriptExecutor)d)
                      .ExecuteScript("return document.readyState")
                      .ToString().Equals("complete"));

              // Additional wait for report rendering
              Task.Delay(5000).Wait();

              var takescreenshot = new TakeScreenShotPOM(driver);

              string successPath =
                  @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-076-SC01.png";

              takescreenshot.TakeScreenshot(driver, successPath);

              Console.WriteLine($"Screenshot saved: {successPath}");

              // Optional: switch back to parent window
              driver.SwitchTo().Window(parentWindow);
             }
             catch (Exception ex)
             {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

                try
                {
                  var takescreenshot = new TakeScreenShotPOM(driver);

                  string failurePath =
                      @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-076-SC01_Failure.png";

                  takescreenshot.TakeScreenshot(driver, failurePath);
                }
                catch
                {
                  // Ignore screenshot failures
                }

                throw new Exception(
                 "Test failed while taking screenshot of Arrivals History Report.",
                 ex);
             }
        });
              

        // // Reports - Departure History Reports POM STEPS



        public void SelectStartDate()
        {
            AllureLogger.LogStep("I select start date", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Calculate date 6 months back from today
                DateTime targetDate = DateTime.Today.AddMonths(-8);

                // Format: 15/01/2026 00:00:00
                string startDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var startDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("input[constraints*=\"label:'Start Date'\"]")));

                // Click into field
                startDateField.Click();

                // Clear existing value
                startDateField.SendKeys(Keys.Control + "a");
                startDateField.SendKeys(Keys.Delete);

                // Enter new value
                startDateField.SendKeys(startDateValue);

                // Trigger field validation
                startDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"Start Date Set To: {startDateValue}");

                Task.Delay(2000).Wait();
            });
        }


        public void SelectEndDate()
        {
            AllureLogger.LogStep("I select end date", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Calculate date 6 months back from today
                DateTime targetDate = DateTime.Today.AddMonths(-8);

                // Format: 15/01/2026 00:00:00
                string startDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var startDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("input[constraints*=\"label:'End Date'\"]")));

                // Click into field
                startDateField.Click();

                // Clear existing value
                startDateField.SendKeys(Keys.Control + "a");
                startDateField.SendKeys(Keys.Delete);

                // Enter new value
                startDateField.SendKeys(startDateValue);

                // Trigger field validation
                startDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"Start Date Set To: {startDateValue}");

                Task.Delay(2000).Wait();
            });
        }
                       

        public void TakeScreenshotOfHistoricalDepartureHistoryReport() =>
        AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-077-SC01", () =>
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
                string parentWindow = driver.CurrentWindowHandle;
                // Wait for report window/tab to open
                wait.Until(d => d.WindowHandles.Count > 1);

                // Switch to report window
                foreach (string windowHandle in driver.WindowHandles)
                {
                    if (windowHandle != parentWindow)
                    {
                        driver.SwitchTo().Window(windowHandle);
                        break;
                    }
                }

                // Maximise report window
                driver.Manage().Window.Maximize();

                // Wait for page/report to fully load
                wait.Until(d =>
                    ((IJavaScriptExecutor)d)
                        .ExecuteScript("return document.readyState")
                        .ToString().Equals("complete"));

                // Additional wait for report rendering
                Task.Delay(5000).Wait();

                var takescreenshot = new TakeScreenShotPOM(driver);

                string successPath =
                    @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-077-SC01.png";

                takescreenshot.TakeScreenshot(driver, successPath);

                Console.WriteLine($"Screenshot saved: {successPath}");

                // Optional: switch back to parent window
                driver.SwitchTo().Window(parentWindow);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Screenshot failed: {ex.Message}");

                try
                {
                    var takescreenshot = new TakeScreenShotPOM(driver);

                    string failurePath =
                        @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-077-SC01_Failure.png";

                    takescreenshot.TakeScreenshot(driver, failurePath);
                }
                catch
                {
                    // Ignore screenshot failures
                }

                throw new Exception(
                 "Test failed while taking screenshot of Historical Departure History Report.",
                 ex);
            }
        });




        // Reports - Stopped Vehicles Report POM STEPS



        public void FilterTableOwnerGroup(string OwnerGroup) =>
       AllureLogger.LogStep($"I filter Owner Group table records: {OwnerGroup}", () =>
       {
           By filterFieldOwnerGroup = By.CssSelector("#mc60b6bbe-ta");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           IWebElement OwnerGroupField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldOwnerGroup));

           OwnerGroupField.Click();
           OwnerGroupField.Clear();
           OwnerGroupField.SendKeys(OwnerGroup);
           Task.Delay(5000).Wait();
       });


        public void FilterTableDepot(string Depot) =>
       AllureLogger.LogStep($"I filter Depot table records: {Depot}", () =>
       {
           By filterFieldDepot = By.CssSelector("#m202e291c-ta");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           IWebElement DepotField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldDepot));

           DepotField.Click();
           DepotField.Clear();
           DepotField.SendKeys(Depot);
           Task.Delay(5000).Wait();
       });


         public void FilterTableVehicleType(string VehicleType) =>
       AllureLogger.LogStep($"I filter Vehicle Type table records: {VehicleType}", () =>
       {
           By filterFieldVehicleType = By.CssSelector("#md47be9b3-ta");

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));
           IWebElement VehicleTypeField = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldVehicleType));

           VehicleTypeField.Click();
           VehicleTypeField.Clear();
           VehicleTypeField.SendKeys(VehicleType);
           Task.Delay(5000).Wait();
       });


        public void SetStopDateFrom()
        {
            AllureLogger.LogStep("I set Stop Date From", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Calculate date 6 months back from today
                DateTime targetDate = DateTime.Today.AddMonths(-8);

                // Format: 15/01/2026 00:00:00
                string startDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var startDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("#mf20876af-tb")));

                // Click into field
                startDateField.Click();

                // Clear existing value
                startDateField.SendKeys(Keys.Control + "a");
                startDateField.SendKeys(Keys.Delete);

                // Enter new value
                startDateField.SendKeys(startDateValue);

                // Trigger field validation
                startDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"Start Date Set To: {startDateValue}");

                Task.Delay(2000).Wait();
            });
        }


        public void SetStopDateTo()
        {
            AllureLogger.LogStep("I set Stop Date To", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

                // Calculate date 6 months back from today
                DateTime targetDate = DateTime.Today.AddMonths(-8);

                // Format: 15/01/2026 00:00:00
                string startDateValue = $"{targetDate:dd/MM/yyyy} 00:00:00";

                var startDateField = wait.Until(
                    SeleniumWaits.ElementToBeClickable(By.CssSelector("#m47740b9f-tb")));

                // Click into field
                startDateField.Click();

                // Clear existing value
                startDateField.SendKeys(Keys.Control + "a");
                startDateField.SendKeys(Keys.Delete);

                // Enter new value
                startDateField.SendKeys(startDateValue);

                // Trigger field validation
                startDateField.SendKeys(Keys.Tab);

                Console.WriteLine($"Start Date Set To: {startDateValue}");

                Task.Delay(2000).Wait();
            });
        }


        public void SelectSubmitReportButton()
        {
            AllureLogger.LogStep("I select Submit Report button", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

                var submitButton = wait.Until(driver =>
                {
                    return driver.FindElements(
                            By.XPath("//button[contains(@class,'pb') and normalize-space()='Submit']"))
                        .FirstOrDefault(e => e.Displayed && e.Enabled);
                });

                if (submitButton == null)
                {
                    throw new Exception("Submit button not found.");
                }

                try
                {
                    submitButton.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)driver)
                        .ExecuteScript("arguments[0].click();", submitButton);
                }

                Task.Delay(5000).Wait();
            });
        }


        public void TakeScreenshotOfStoppedVehiclesReport() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-078-SC01", () =>
       {
           try
           {
               var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
               string parentWindow = driver.CurrentWindowHandle;
               // Wait for report window/tab to open
               wait.Until(d => d.WindowHandles.Count > 1);

               // Switch to report window
               foreach (string windowHandle in driver.WindowHandles)
               {
                   if (windowHandle != parentWindow)
                   {
                       driver.SwitchTo().Window(windowHandle);
                       break;
                   }
               }

               // Maximise report window
               driver.Manage().Window.Maximize();

               // Wait for page/report to fully load
               wait.Until(d =>
                   ((IJavaScriptExecutor)d)
                       .ExecuteScript("return document.readyState")
                       .ToString().Equals("complete"));

               // Additional wait for report rendering
               Task.Delay(5000).Wait();

               var takescreenshot = new TakeScreenShotPOM(driver);

               string successPath =
                   @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-078-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);

               Console.WriteLine($"Screenshot saved: {successPath}");

               // Optional: switch back to parent window
               driver.SwitchTo().Window(parentWindow);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               try
               {
                   var takescreenshot = new TakeScreenShotPOM(driver);

                   string failurePath =
                       @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-078-SC01_Failure.png";

                   takescreenshot.TakeScreenshot(driver, failurePath);
               }
               catch
               {
                   // Ignore screenshot failures
               }

               throw new Exception(
                "Test failed while taking screenshot of Stopped Vehicles Report Report.",
                ex);
           }
       });



        // Depot View - Notes POM Definition


        public void GoToNotesTab()
        {
            AllureLogger.LogStep("I go to Notes tab", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#m56bf72ee-tab_anchor"),
                    "I go to Notes tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


        public void SelectAddNoteButton()
        {
            AllureLogger.LogStep("I select Add Note button", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#mbe089675_bg_button_addrow-pb"),
                    "I select Add Note button");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void OpenSelectValueLookupOfNoteTypeField()
        {
            AllureLogger.LogStep("I open Select Value lookup of Note Type field", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("#mbe089675_tdrow_\\[C\\:2\\]_txt-img\\[R\\:0\\]"),
                    "I open Select Value lookup of Note Type field");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void SelectNoRecordFromNoteTypeTableRecords(int recordNumber) =>
       AllureLogger.LogStep($"I Select No {recordNumber} From Note Type Table Records", () =>
       {
           // Assuming your selector needs to change row index [R:x] with recordNumber - 1 (zero-based)
           int zeroBasedIndex = recordNumber - 1;

           // Build dynamic Id selector by replacing the row index [R:x]
           string selector = $"lookup_page2_tdrow_[C:0]_ttxt-lb[R:{zeroBasedIndex}]";

           SafeActions.Click(driver, By.Id(selector),
               $"I Select No {recordNumber} Record From Note Type Table Records");
           Task.Delay(5000).Wait();
       });


           public void EnterTheFollowingDetails(string Subject, string Note) =>
       AllureLogger.LogStep(
             $"I enter the following details = '{Subject}', Note = '{Note}'",
           () =>
           {
               WebDriverWait wait = new(driver, TimeSpan.FromSeconds(60));

               By SubjectFilterLocator = By.CssSelector(
                 "#mbe089675_tdrow_\\[C\\:3\\]_txt-tb\\[R\\:0\\]");

               By NoteIframeLocator = By.CssSelector(
                 "iframe.dijitEditorIFrame");

               By NoteFilterLocator = By.XPath(
                 "//div[@id='dijitEditorBody' and @role='textbox']");

               // Enter Subject
               IWebElement SubjectField =
                 wait.Until(SeleniumWaits.ElementExists(SubjectFilterLocator));

               ((IJavaScriptExecutor)driver)
                 .ExecuteScript(
                     "arguments[0].scrollIntoView({block:'center'});",
                     SubjectField);

               SubjectField.SendKeys(Keys.Control + "a");
               SubjectField.SendKeys(Keys.Delete);
               SubjectField.SendKeys(Subject);

               // Wait for Notes iframe and switch into it
               wait.Until(d =>
               {
                   try
                   {
                     IWebElement iframe =
                         d.FindElement(NoteIframeLocator);

                     if (iframe.Displayed)
                     {
                         d.SwitchTo().Frame(iframe);
                         return true;
                     }

                     return false;
                   }
                   catch (NoSuchElementException)
                   {
                      return false;
                   }
                   catch (StaleElementReferenceException)
                   {
                      return false;
                   }
               });

               try
               {
                 // Locate Notes field inside iframe
                 IWebElement NoteField =
                     wait.Until(
                         SeleniumWaits.ElementExists(NoteFilterLocator));

                 wait.Until(d =>
                     NoteField.Displayed &&
                     NoteField.Enabled);

                 ((IJavaScriptExecutor)driver)
                     .ExecuteScript(
                         "arguments[0].scrollIntoView({block:'center'});",
                         NoteField);

                 NoteField.Click();

                 // Clear existing Notes
                 NoteField.SendKeys(Keys.Control + "a");
                 NoteField.SendKeys(Keys.Delete);

                 // Enter Notes
                 NoteField.SendKeys(Note);

                 // Validate Notes
                 wait.Until(d =>
                 {
                     try
                     {
                         IWebElement currentNoteField =
                             d.FindElement(NoteFilterLocator);

                         string noteValue =
                             currentNoteField.Text?.Trim() ?? string.Empty;

                         return noteValue.Equals(
                             Note.Trim(),
                             StringComparison.OrdinalIgnoreCase);
                     }
                     catch (StaleElementReferenceException)
                     {
                         return false;
                     }
                     catch (NoSuchElementException)
                     {
                         return false;
                     }
                 });
               }
               finally
               {
                 // Always switch back to the main Maximo page
                 driver.SwitchTo().DefaultContent();
               }
           });
 
        public void SaveTheNote()
        {
            AllureLogger.LogStep("I save the note", () =>
            {

                SafeActions.Click(driver,
                    By.XPath("//button[@ctype='pushbutton' and normalize-space()='Save']"),
                        "I save the note");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfTheSavedNote() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-079-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-079-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-079-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void ExpandTheNotesTab()
        {
            AllureLogger.LogStep("I expand the Notes tab", () =>
            {

                SafeActions.Click(driver,
                    By.CssSelector("img[alt='View Details'][source='img_row_unselect']"),
                        "I expand the Notes tab");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }

        public void UpdateTheFollowingDetails(string Note) =>
       AllureLogger.LogStep(
           $"I update Notes = '{Note}'",
           () =>
           {
               WebDriverWait wait = new(driver, TimeSpan.FromSeconds(60));
               By NoteIframeLocator = By.CssSelector(
                "iframe.dijitEditorIFrame");

               By NoteFilterLocator = By.XPath(
                "//div[@id='dijitEditorBody' and @role='textbox']");

                // Wait for Notes iframe and switch into it
               wait.Until(d =>
               {
                   try
                   {
                       IWebElement iframe =
                        d.FindElement(NoteIframeLocator);

                       if (iframe.Displayed)
                       {
                           d.SwitchTo().Frame(iframe);
                           return true;
                       }

                       return false;
                   }
                   catch (NoSuchElementException)
                   {
                       return false;
                   }
                   catch (StaleElementReferenceException)
                   {
                       return false;
                   }
               });
 
               try
               {
                   // Locate Notes field inside iframe
                   IWebElement NoteField =
                      wait.Until(
                        SeleniumWaits.ElementExists(NoteFilterLocator));

                   wait.Until(d =>
                       NoteField.Displayed &&
                       NoteField.Enabled);

                   ((IJavaScriptExecutor)driver)
                    .ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});",
                        NoteField);

                   NoteField.Click();

                   // Clear existing Notes
                   NoteField.SendKeys(Keys.Control + "a");
                   NoteField.SendKeys(Keys.Delete);

                   // Enter new Notes
                   NoteField.SendKeys(Note);

                   // Validate Notes were updated
                   wait.Until(d =>
                   {
                       try
                       {
                           IWebElement currentNoteField =
                            d.FindElement(NoteFilterLocator);

                           string noteValue =
                            currentNoteField.Text?.Trim()
                            ?? string.Empty;

                           return noteValue.Equals(
                               Note.Trim(),
                               StringComparison.OrdinalIgnoreCase);
                       }
                       catch (StaleElementReferenceException)
                       {
                           return false;
                       }
                       catch (NoSuchElementException)
                       {
                           return false;
                       }
                   });
               }
               finally
               {
                   // Always return to the main Maximo page
                   driver.SwitchTo().DefaultContent();
               }
           });


        public void TakeScreenshotOfUpdatedNote() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-079-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-079-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-079-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectDeleteNote()
        {
            AllureLogger.LogStep("I select Delete note", () =>
            {

                SafeActions.Click(driver,
                    By.Id("mbe089675_tdrow_[C:5]_hyperlink-lb[R:0]_image"),
                    "I select Delete note");

                // Wait for 2 seconds (or whatever delay you need)
                Task.Delay(3000).Wait();
            });
        }


         public void TakeScreenshotOfDeletedNote() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-079-SC03", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-079-SC03.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-079-SC03_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });




        // Enable Shunt Mode POM Definition



        public void TakeScreenshotOfShuntModeAttribute() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-080-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-080-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-080-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void TakeScreenshotOfDeletedShuntModeAttribute() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-080-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-080-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-080-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });





        // Departure Board POM Definitions



        public void SelectAllocateDepartureTimetable()
        {
            AllureLogger.LogStep("I select Allocate Departure Timetable", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Locate the element to right-click
                var element = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]")));

                // Perform right-click (context click)
                Actions actions = new Actions(driver);
                actions.ContextClick(element).Perform();

                // Wait for the context menu item and click "Allocate Departure Timetable"
                var allocateDepartureTimetableOption = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Allocate Departure Timetable']")));

                allocateDepartureTimetableOption.Click();

                // Optional wait if UI needs time to update
                Task.Delay(3000).Wait();
            });
        }


            public void VerifyAllocatedDepartureServiceInDepotViewTab() =>
       AllureLogger.LogStep("Verify unit has been allocated for departure", () =>
       {
           try
           {
               WebDriverWait wait = new WebDriverWait(
                   driver,
                   TimeSpan.FromSeconds(50));

               // Find a Rail Unit that has a departure service allocated.
               // No unit number is hardcoded.
               var allocatedUnit = wait.Until(d =>
               {
                   try
                   {
                       var elements = d.FindElements(By.XPath(
                           "//span[contains(@class,'dijitTreeLabel')]" +
                           "[.//span[contains(@class,'tree-train-status-reason')]]" +
                           "[.//span[contains(@class,'tree-train-ref-num')]]"));

                       return elements.FirstOrDefault(element =>
                           element.Displayed &&
                           !string.IsNullOrWhiteSpace(
                               element.FindElement(
                                   By.CssSelector("span.tree-train-status-reason"))
                                   .Text));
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

               if (allocatedUnit == null)
               {
                   throw new Exception(
                    "Failure: No unit has been allocated for departure.");
               }

               // Get dynamically allocated Unit Number
               string unitNumber = allocatedUnit
                .FindElement(By.CssSelector("span.tree-train-ref-num"))
                .Text.Trim();

               // Get dynamically allocated Departure Service
               string departureService = allocatedUnit
                .FindElement(By.CssSelector("span.tree-train-status-reason"))
                .Text.Trim();

               if (string.IsNullOrWhiteSpace(unitNumber))
               {
                   throw new Exception(
                    "Failure: Departure service exists but no unit number is allocated.");
               }

               if (string.IsNullOrWhiteSpace(departureService))
               {
                   throw new Exception(
                    $"Failure: Unit {unitNumber} does not have a departure service.");
               }

               Console.WriteLine(
                   $"Success: Unit {unitNumber} has been allocated " +
                   $"for departure service {departureService}.");
           }
           catch (WebDriverTimeoutException ex)
           {
               Console.WriteLine(
                   "Failure: No allocated departure unit was found " +
                   "in the Depot View within 30 seconds.");

               throw new Exception(
                "No unit has been allocated for departure.", ex);
           }
           catch (Exception ex)
           {
               Console.WriteLine("Failure: " + ex.Message);
               throw;
           }
       });


         public void TakeScreenshotOfAllocatedDepartureService() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-081-SC01", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-081-SC01.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-081-SC01_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


           public void TakeScreenshotOfEditServiceLine() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-081-SC02", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-081-SC02.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-081-SC02_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });


        public void SelectDepotDepartureBoardButton()
        {
            AllureLogger.LogStep("I select Depot departure board button", () =>
            {
                WebDriverWait wait = new WebDriverWait(
                    driver,
                    TimeSpan.FromSeconds(30));

                By departureButton = By.CssSelector(
                    "img[alt='Departures'][src*='btn_departures.png']");

                // Wait for button to be present and visible
                var element = wait.Until(d =>
                {
                    try
                    {
                        var el = d.FindElement(departureButton);
                        return el.Displayed ? el : null;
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

                // Scroll button into the centre of the screen
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({behavior:'instant', block:'center', inline:'center'});",
                    element);

                // Small pause to allow Maximo/Dojo UI to settle after scrolling
                Task.Delay(1000).Wait();

                // Click the Departures button
                SafeActions.Click(
                    driver,
                    departureButton,
                    "I select Depot departure board button");

                // Wait for the departure board to load
                Task.Delay(8000).Wait();
            });
        }


        public void TakeScreenshotOfDepotDepartureBoard()
        {
            AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-081-SC03", () =>
            {
                try
                {
                    string originalWindow = driver.CurrentWindowHandle;

                    WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(100));

                    // Wait for the report tab/window to open
                    wait.Until(drv => drv.WindowHandles.Count > 1);

                    // Switch to the most recently opened report window
                    string reportWindow = driver.WindowHandles.Last();

                    driver.SwitchTo().Window(reportWindow);

                    // Maximise the report window
                    driver.Manage().Window.Maximize();

                    // Wait for page load completion
                    wait.Until(drv =>
                        ((IJavaScriptExecutor)drv)
                            .ExecuteScript("return document.readyState")
                            .ToString()
                            .Equals("complete"));

                    // Ensure page content is displayed
                    wait.Until(drv => drv.FindElement(By.TagName("body")).Displayed);

                    // Take screenshot
                    var takeScreenshot = new TakeScreenShotPOM(driver);
                    string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-081-SC03.png";

                    takeScreenshot.TakeScreenshot(driver, successPath);

                    Console.WriteLine($"Screenshot saved: {successPath}");

                    // Return to the original window

                    driver.SwitchTo().Window(originalWindow);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Screenshot failed: {ex.Message}");

                    var takeScreenshot = new TakeScreenShotPOM(driver);
                    string failurePath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-081-SC03_Failure.png";

                    takeScreenshot.TakeScreenshot(driver, failurePath);
                    throw new Exception("Test failed while taking screenshot.", ex);
                }
            });
        }


         public void AddNotes(string Notes) =>
       AllureLogger.LogStep($"I Add Notes = '{Notes}'", () =>
       {

           WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
           By filterFieldNotes = By.CssSelector("#m5b81df87-ta");
           IWebElement NotesFilter = wait.Until(SeleniumWaits.ElementToBeClickable(filterFieldNotes));
           NotesFilter.Click();
           NotesFilter.Clear();
           NotesFilter.SendKeys(Notes);
           Task.Delay(2000).Wait();
                      
       });



        // Unassign and Remove comment Departure Board POM Definitions





        public void SelectUnassignTrain()
        {
            AllureLogger.LogStep("I select Unassign Train", () =>
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

                // Locate the element to right-click
                var element = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//span[contains(@class,'brdfYardAssetLabel') and starts-with(@id,'RAILUNIT_') and contains(@id,'_label')]")));

                // Perform right-click (context click)
                Actions actions = new Actions(driver);
                actions.ContextClick(element).Perform();

                // Wait for the context menu item and click "select Unassign Train"
                var UnassignTrain = wait.Until(SeleniumWaits.ElementToBeClickable(
                    By.XPath("//td[contains(@class,'dijitMenuItemLabel') and normalize-space()='Un-assign Train']")));

                UnassignTrain.Click();

                // Optional wait if UI needs time to update
                Task.Delay(3000).Wait();
            });
        }


          public void VerifyAllocatedDepartureServiceUnassigned() =>
       AllureLogger.LogStep("I verify Allocated Departure Service is Unassigned", () =>
       {
           try
           {
               WebDriverWait wait = new WebDriverWait(
                   driver,
                   TimeSpan.FromSeconds(50));

               // Wait until there are no units with a departure service allocation
               bool isUnassigned = wait.Until(d =>
               {
                   try
                   {
                       var allocatedUnits = d.FindElements(By.XPath(
                           "//span[contains(@class,'dijitTreeLabel')]" +
                           "[.//span[contains(@class,'tree-train-ref-num')]]" +
                           "[.//span[contains(@class,'tree-train-status-reason')" +
                           " and normalize-space() != '']]"));

                       // Success when no allocated departure units remain
                       return allocatedUnits.Count == 0;
                   }
                   catch (StaleElementReferenceException)
                   {
                       // Depot View may refresh after unassignment.
                       // Retry until the DOM has settled.
                       return false;
                   }
                   catch (NoSuchElementException)
                   {
                       // No allocation element found means the unit
                       // is no longer allocated.
                       return true;
                   }
               });

               if (!isUnassigned)
               {
                   throw new Exception(
                    "Failure: Unit is still allocated to a departure service.");
               }

               Console.WriteLine(
                   "Success: Unit has been unassigned and is no longer " +
                   "allocated to a departure service.");
           }
           catch (WebDriverTimeoutException ex)
           {
               // Get any allocation still remaining for better failure reporting
               var remainingAllocations = driver.FindElements(By.XPath(
                   "//span[contains(@class,'dijitTreeLabel')]" +
                   "[.//span[contains(@class,'tree-train-ref-num')]]" +
                   "[.//span[contains(@class,'tree-train-status-reason')" +
                   " and normalize-space() != '']]"));

               if (remainingAllocations.Count > 0)
               {
                   try
                   {
                       string unitNumber = remainingAllocations[0]
                        .FindElement(
                            By.CssSelector("span.tree-train-ref-num"))
                        .Text.Trim();

                       string departureService = remainingAllocations[0]
                        .FindElement(
                            By.CssSelector("span.tree-train-status-reason"))
                        .Text.Trim();

                       throw new Exception(
                           $"Failure: Unit {unitNumber} is still allocated " +
                           $"to departure service {departureService}.", ex);
                   }
                   catch (StaleElementReferenceException)
                   {
                       throw new Exception(
                           "Failure: Departure allocation still appears to exist, " +
                           "but the Depot View refreshed during verification.", ex);
                   }
               }

               throw new Exception(
                   "Failure: Unit was not confirmed as unassigned within 50 seconds.",
                   ex);
           }
           catch (Exception ex)
           {
               Console.WriteLine("Failure: " + ex.Message);
               throw;
           }
       });

         public void TakeScreenshotOfUnassignedAllocatedDepartureService() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-081-SC04", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-081-SC04.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-081-SC04_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

               
        public void RemoveNotes() =>
       AllureLogger.LogStep("I remove Notes", () =>
       {
           WebDriverWait wait = new WebDriverWait(
               driver,
               TimeSpan.FromSeconds(60));

           By notesField = By.CssSelector("#m5b81df87-ta");

           IWebElement notes = wait.Until(
               SeleniumWaits.ElementToBeClickable(notesField));

           // Click into Notes field
           notes.Click();

           // Select and remove all existing notes
           notes.SendKeys(Keys.Control + "a");
           notes.SendKeys(Keys.Delete);

           // Ensure the field is cleared
           notes.Clear();

           Task.Delay(1000).Wait();

           // Verify Notes has been removed
           string notesValue = notes.GetAttribute("value");

           if (!string.IsNullOrWhiteSpace(notesValue))
           {
               throw new Exception(
                   $"Failure: Notes were not removed. Current value: '{notesValue}'");
           }

           Console.WriteLine(
               "Success: Notes have been removed.");

           Task.Delay(3000).Wait();
       });


          public void TakeScreenshotOfRemovedNotes() =>
       AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-081-SC05", () =>
       {
           try
           {
               var takescreenshot = new TakeScreenShotPOM(driver);
               string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-081-SC05.png";

               takescreenshot.TakeScreenshot(driver, successPath);
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Screenshot failed: {ex.Message}");

               // Attempt fallback screenshot on failure
               var failureScreenshotPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-081-SC05_Failure.png";
               var takescreenshot = new TakeScreenShotPOM(driver);

               takescreenshot.TakeScreenshot(driver, failureScreenshotPath);

               // Optional: Rethrow if test should fail
               throw new Exception("Test failed while taking screenshot.", ex);
           }
       });

        public void TakeScreenshotOfUnassignAndRemoveCommentDepartureBoard()
        {
            AllureLogger.LogStep("Capture Screenshot for GTR-UAT-RTS-081-SC06", () =>
            {
                try
                {
                    string originalWindow = driver.CurrentWindowHandle;

                    WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(100));

                    // Wait for the report tab/window to open
                    wait.Until(drv => drv.WindowHandles.Count > 1);

                    // Switch to the most recently opened report window
                    string reportWindow = driver.WindowHandles.Last();

                    driver.SwitchTo().Window(reportWindow);

                    // Maximise the report window
                    driver.Manage().Window.Maximize();

                    // Wait for page load completion
                    wait.Until(drv =>
                        ((IJavaScriptExecutor)drv)
                            .ExecuteScript("return document.readyState")
                            .ToString()
                            .Equals("complete"));

                    // Ensure page content is displayed
                    wait.Until(drv => drv.FindElement(By.TagName("body")).Displayed);

                    // Take screenshot
                    var takeScreenshot = new TakeScreenShotPOM(driver);
                    string successPath = @"C:\Documents\GTR_AUTOMATED\Screenshots\GTR-UAT-RTS-081-SC06.png";

                    takeScreenshot.TakeScreenshot(driver, successPath);

                    Console.WriteLine($"Screenshot saved: {successPath}");

                    // Return to the original window

                    driver.SwitchTo().Window(originalWindow);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Screenshot failed: {ex.Message}");

                    var takeScreenshot = new TakeScreenShotPOM(driver);
                    string failurePath = @"C:\Documents\GTR_AUTOMATED\Screenshots\Failures\GTR-UAT-RTS-081-SC06_Failure.png";

                    takeScreenshot.TakeScreenshot(driver, failurePath);
                    throw new Exception("Test failed while taking screenshot.", ex);
                }
            });
        }

















    }



}