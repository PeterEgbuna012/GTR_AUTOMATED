Feature: GTR-UAT-ALM-005 - Create a Location

Create a Location in Maximo system

@allure.label.epic:ALM
@allure.label.feature:CreateaLocation
@allure.label.story:CreateaLocation
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-005
@allure.label.suite.scenario01.CreateaLocation
Scenario: 01) Create a Location
	Given I sign as <role>
	And I open application Locations (Tr)
	And I select create new record
	And I enter following Location details:
		| Location ID | Description | 
		|  TAUTO   | ALM LT 1.0 TEST | 
	And I open Select Value lookup of Location Type field
	And I filter table Location Type:
		|  Type   |
		| FPOS |
	And I select no. 1 record from Location Type table records
	And I save record
	And I verify Location has status OPERATING
	And I select action Associate Systems with Location
	And I select add new row button of Associate Systems with Location
	And I open Select Value lookup of System field
	And I filter table System:
		| System |
		| RS |
	And I select no. 1 record from System table records
	And I choose Select Value from Detail Menu of Parent field
	And I filter table Parent:
		| Location |
		| 387 |
	And I select no. 1 record from Parent table records
	And I press Ok dialog button of Associate Systems with Location
	And I verify Location has associated System
	And I verify Location has associated Parent
	And I take screenshot of Create a Location Test Scenario


	
		Examples:
      | role |
      | asset manager |



@allure.label.epic:ALM
@allure.label.feature:DeleteLocation
@allure.label.story:DeleteLocation
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-005
@allure.label.suite.scenario02.DeleteLocation
 Scenario: 02) Delete Location 
      Given I sign as <role>
	  And I open application Locations (Tr)
	  And I filter Locations:
        | Location ID | Description | 
		|  TAUTO   | ALM LT 1.0 TEST | 
	  And I select no. 1 record from Locations table records
	  And I select action Delete Location
	  And I select dialog button Yes
	  And I verify Asset table has no records
	  And I take screenshot of Delete Locations Test Scenario


		Examples:
      | role |
      | asset manager |
