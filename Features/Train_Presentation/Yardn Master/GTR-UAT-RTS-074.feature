Feature: GTR-UAT-RTS-074 Depot View - Managing Placeholders

As a POM i arrive trains into the depot. The arriving trains may be a consist that has been created in line with the information that is in TRENT. In certain situations TRENT may include 
@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:AddUnittotheDepot
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-074
@allure.label.suite.scenario01.AddUnittotheDepot
Scenario: 01) Add Unit to the Depot
	Given I sign as <role>
	And I open application Road (BRDF)
	And I filter table Roads:
       | Road | 
       | HORNSEY-YARD |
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
@allure.label.story:ManagingPlaceholders
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-074
@allure.label.suite.scenario02.ManagingPlaceholders
Scenario: Depot View - Managing Placeholders
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | HORNSEY-YARD |
	And I select no.1 record Yard Asset table records
	And I go to In Service / Arriving Tab
	And I select action Manage Consist
	And I filter table Consist:
       | Consist | Status |
       |         | INS    |
	And I select no.1 record Consist table records
	And I remove no.3 unarrived units
	And I Update Consist
	And I select action Arrive to Road
	And I select value lookup of Arrival Road field
	And I filter Arrival Road:
		| Arrival Road |  
		| HE-08-RD |
	And I select no.1 record from Arrival Road table
	#And I set Arrived
	#And I set Accepted
	#And I set Yard
	And I select dialog Arrive Service button
	And I go to Depot View Tab
	And I take screenshot of Depot View Tab
	And I select no.1 Road
	And I select Manage Consists
	#And I filter table Consist:
       #| Consist | Status |
       #|         | INS    |
	And I select no.1 record Consist table records
	And I remove no.1 unarrived units
	And I Update Consist
	#And I go to At Location Tab
	#And I select a pink background unit on the At Location Tab
	#And I select action addUnit Attributes to pink background unit
	#And I select Unit Attributes 
	#And I select dialog button Continue
	And I take screenshot of Managing Placeholders


	Examples:
      | role |
      | Panel Operations Manager |
