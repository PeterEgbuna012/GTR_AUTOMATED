Feature: GTR-UAT-ALM-008 - Update a Location's parent

Updating an existing Location parent

@allure.label.epic:ALM
@allure.label.feature:CreateaLocation
@allure.label.story:CreateaLocation
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-008
@allure.label.suite.scenario01.CreateaLocation
Scenario: 01) Create a Location
	Given I sign as <role>
	And I open application Locations (Tr)
	And I select create new record
	And I enter following Location details:
		| Location ID | Description | 
		| ALMLT | ALM LT 1.0 TEST | 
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
	And I take screenshot of Create a Location Scenario


	
		Examples:
      | role |
      | asset manager |




@allure.label.epic:ALM
@allure.label.feature:UpdateaLocation'sparent
@allure.label.story:UpdateaLocation'sparent
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-008
@allure.label.suite.scenario02.UpdateaLocation'sparent
 Scenario: 02) Update a Location's parent
      Given I sign as <role>
	  And I open application Locations (Tr)
	  And I filter Locations:
        | Location ID | Description | 
		| ALMLT | ALM LT 1.0 TEST | 
	  And I select no. 1 record from Locations table records
	  And I select action View/Modify Parents
	  And I choose Select Value from Detail Menu of New Parent field
	  And I filter table New Parent Location:
		| Location  |
		| 387102 |
	And I select no. 1 record from New Parent Location table records
	And I press dialog OK button of View/Modify Parents
	And I verify New Parent Location
	And I take screenshot of New Parent Location Test Scenario


	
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
@allure.label.suite.scenario03.DeleteLocation
 Scenario: 03) Delete Location 
      Given I sign as <role>
	  And I open application Locations (Tr)
	  And I filter Locations:
        | Location ID | Description | 
		|  ALMLT   | ALM LT 1.0 TEST | 
	  And I select no. 1 record from Locations table records
	  And I select action Delete Location
	  And I select dialog button Yes
	  And I verify Asset table has no records
	  And I take screenshot of Delete New Parent Location Test Scenario


		Examples:
      | role |
      | asset manager |