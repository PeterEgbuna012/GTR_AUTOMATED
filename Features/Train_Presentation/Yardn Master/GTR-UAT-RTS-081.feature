Feature: GTR-UAT-RTS-081 Departure Board

	
The Departure Board provides drivers with a clear, real-time view of upcoming train departures and associated operational information while they are in the Drivers’ Room.
@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:AddUnittotheDepot
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-081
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
@allure.label.story:Verifybyengineer
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-081
@allure.label.suite.scenario02.Verifybyengineer
Scenario: 02) Depot View - Verify by engineer
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | SELHURST-YARD |
	And I select no.1 record Yard Asset table records
	And I go to Depot View Tab
	And I take screenshot of Depot View Tab
	And I go to At Location Tab
	And I select a pink background unit on the At Location Tab
	And I select action addUnit Attributes to pink background unit
	And I select Unit Attributes 
	And I select dialog button Continue
	And I take screenshot of Verify by engineer


	Examples:
      | role |
      | Panel Operations Manager |







@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:DepartureBoard
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-081
@allure.label.suite.scenario03.DepartureBoard
Scenario: 03) Depot View - Departure Board
	Given I sign as <role> 
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | SELHURST-YARD |
	And I select no.1 record Yard Asset table records
	And I go to Depot View Tab
	And I select Unit on Roads
	And I select Allocate Departure Timetable
	And I select yes dialog button of System Message
	And I select no.1 record of Allocate Departure Timetable table records
	And I select Allocate Departure Service
	And I verify Allocated Departure Service in Depot View Tab
	And I take screenshot of Allocated Departure Service
	And I go to Available for Service Tab
	And I go to Departures sub tab
	And I select action Edit Service Line
	And I Add Notes: 
	   | Notes |
	   | TESTING |
	And I click OK dialog button of Edit Service Line
	And I take screenshot of Edit Service Line
	And I select Depot Menu Option
	And I select Return to Depot Selector
	And I filter table Yard Asset:
       | Yard Asset | 
       | SELHURST-YARD |
	And I select Depot departure board button
	And I take screenshot of Depot Departure Board



	Examples:
	  | role |
	| fam user |



@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:DepartureBoard
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-081
@allure.label.suite.scenario03.DepartureBoard
Scenario: 04) Depot View - Unassign and Remove comment Departure Board
	Given I sign as <role> 
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | SELHURST-YARD |
	And I select no.1 record Yard Asset table records
	And I go to Depot View Tab
	And I select Unit on Roads
	And I select Unassign Train
	And I verify Allocated Departure Service Unassigned
	And I take screenshot of Unassigned Allocated Departure Service
	And I go to Available for Service Tab
	And I go to Departures sub tab
	And I select action Edit Service Line
	And I remove Notes
	And I click OK dialog button of Edit Service Line
	And I take screenshot of removed Notes
	And I select Depot Menu Option
	And I select Return to Depot Selector
	And I filter table Yard Asset:
       | Yard Asset | 
       | SELHURST-YARD |
	And I select Depot departure board button
	And I take screenshot of Unassign and Remove comment Departure Board



	
	Examples:
	  | role |
	| fam user |