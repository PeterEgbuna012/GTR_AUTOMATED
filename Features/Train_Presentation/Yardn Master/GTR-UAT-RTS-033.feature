Feature: GTR-UAT-RTS-033 Depot View Tab - Verifying a Unit After its Arrival

As an Engineer, I want to verify a unit after it has arrived at the depot so that the POMs know which units are ready to go back into service.
@allure.label.epic:YardMaster
@allure.label.feature:DepotViewTab
@allure.label.story:AddUnittotheDepot
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-033
@allure.label.suite.scenario01.AddUnittotheDepot
Scenario: 01) Add Unit to the Depot
	Given I sign as <role>
	And I open application Road (BRDF)
	And I filter table Roads:
       | Road | 
       | SELHURST-YARD |
	And I select no.2 record Roads table records
	And I click button Select Existing Rail Unit
	And I click Filter Table option
	And I filter table Existing Rail Unit:
       | Status | 
       | AFS |
	And I select no.1 record Rail Units table records
	And I click Select button
	And I verify Rail unit
	And I take Screenshot of Add Unit to the Depot Test


	Examples:
      | role |
      | fam user |





@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:VerifyingaUnitAfteritsArrival
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-033
@allure.label.suite.scenario02.VerifyingaUnitAfteritsArrival
Scenario: 02) Verifying a Unit After its Arrival
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | SELHURST-YARD |
	And I select no.1 record Yard Asset table records
	And I go to Depot View Tab
	And I select Unit on Roads
	And I click Verify by Engineer
	And I select Unit Attributes 
	And I select dialog button Continue
	And I verify the unit
	And I take screenshot of verified unit

	Examples:
      | role |
      | Panel Operations Manager |