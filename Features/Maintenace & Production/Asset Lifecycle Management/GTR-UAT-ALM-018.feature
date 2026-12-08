Feature: GTR-UAT-ALM-018 - View and Manage Downtime against an Asset

View and Manage Downtime against an Asset

@allure.label.epic:ALM
@allure.label.feature:CreateanAsset
@allure.label.story:CreateanAsset
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-018
@allure.label.suite.scenario01.CreateanAsset
Scenario: 01) Create an Asset
	Given I sign as <role>
	And I open application Assets
	And I select create new record
	And I choose Select Value from Detail Menu of Asset Location field
	And I filter table Asset Location:
		| Location   |
		| 3RD-PARTY-SALES |
	And I select no. 1 record from Asset Location table records
	And I enter following Asset details:
		| Description | Serial Number |
		| ALM VIEW ASSET | 12345 |
	And I save record
	And I select Change Status button
	And I select Active from dropdown menu option of New Status field
	And I set Memo field to test
	And I press dialog button OK of Change Status dialog
	And I verify asset ID
	And I verify asset has status ACTIVE
	And I take screenshot of Create an Asset Test Scenario one



		Examples:
      | role |
      | asset manager |





@allure.label.epic:ALM
@allure.label.feature:ViewLocationDrillDownfromanAssetRecord
@allure.label.story:ViewLocationDrillDownfromanAssetRecord
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-018
@allure.label.suite.scenario.ViewLocationDrillDownfromanAssetRecord
@allure.label.suite.scenario02.ViewLocationDrillDownfromanAssetRecord
 Scenario: 02)  View Location Drill down from an Asset Record
      Given I sign as <role>
	  And I open application Assets
	  And I filter Assets:
        | Description |
        | ALM VIEW ASSET |
	  And I select no. 1 record from Assets table records
	  And I select action Report Downtime
	  And I press OK dialog button of Report Downtime
	  And I select action Manage Downtime History
	  And I select View Details of Manage Downtime History
      And I set Start Date to tomorrow's date
	  And I take screenshot of Manage Downtime History Test Scenario two
	  And I press OK dialog button of Manage Downtime History
	

		Examples:
      | role |
      | asset manager |




@allure.label.epic:ALM
@allure.label.feature:DeleteAsset
@allure.label.story:DeleteAsset
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-007
@allure.label.suite.scenario02.DeleteAsset
 Scenario: 03) Delete Asset 
      Given I sign as <role>
	  And I open application Assets
	  And I filter Assets:
        | Description |
        | ALM VIEW ASSET |
	  And I select no. 1 record from Assets table records
	  And I select action Delete Asset
	  And I select dialog button Yes
	  And I verify Asset table has no records
	  And I take screenshot of Manage Downtime History Test Scenario three


		Examples:
      | role |
      | asset manager |