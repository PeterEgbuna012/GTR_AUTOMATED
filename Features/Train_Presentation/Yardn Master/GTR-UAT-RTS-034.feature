Feature: GTR-UAT-RTS-034 Depot View Tab - Add Block to a Unit

As a FAM user, I want to add a block to a unit, so that no action can be taken on that unit until the block is removed. 
@allure.label.epic:YardMaster
@allure.label.feature:DepotViewTab
@allure.label.story:AddUnittotheDepot
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-034
@allure.label.suite.scenario01.AddUnittotheDepot
Scenario: 01) Add Unit to the Depot
	Given I sign as <role>
	And I open application Road (BRDF)
	And I filter table Roads:
       | Road | 
       | BATTERSEA-STWRT-YARD |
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
@allure.label.story:AddBlocktoaUnit
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-034
@allure.label.suite.scenario02.AddBlocktoaUnit
Scenario: 02) Depot View Tab - Add Block to a Unit
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | BATTERSEA-STWRT-YARD |
	And I select no.1 record Yard Asset table records
	And I go to Depot View Tab
	And I select Unit on Roads
	And I Add a block to a unit
	And I verify the unit is blocked
	And I take screenshot of blocked unit
	And I remove block from a unit
	And I verify the unit is unblocked
	And I take screenshot of unblocked unit


	Examples:
      | role |
      | Panel Operations Manager |

