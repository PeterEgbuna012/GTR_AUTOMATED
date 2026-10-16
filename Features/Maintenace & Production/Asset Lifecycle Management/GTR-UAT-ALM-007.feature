Feature: GTR-UAT-ALM-007 - View Location Drill down from an Asset Record

The Asset Manager needs to view the Location hierarchy from within an Asset record to understand where the Location is held.
Feature: GTR-UAT-ALM-004 - Create an Asset

Create an asset in the Maximo system

@allure.label.epic:ALM
@allure.label.feature:CreateanAsset
@allure.label.story:CreateanAsset
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-007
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
		| ALM ASSET TEST | 12345 |
	And I save record
	And I select Change Status button
	And I select Active from dropdown menu option of New Status field
	And I set Memo field to test
	And I press dialog button OK of Change Status dialog
	And I verify asset has status ACTIVE
	And I take screenshot of Create an Asset Test Scenario



		Examples:
      | role |
      | asset manager |





@allure.label.epic:ALM
@allure.label.feature:ViewLocationDrillDownfromanAssetRecord
@allure.label.story:ViewLocationDrillDownfromanAssetRecord
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-007
@allure.label.suite.scenario.ViewLocationDrillDownfromanAssetRecord
@allure.label.suite.scenario02.ViewLocationDrillDownfromanAssetRecord
 Scenario: 02)  View Location Drill down from an Asset Record
      Given I sign as <role>
	  And I open application Assets
	  And I filter Assets:
        | Description |
        | ALM ASSET TEST |
	  And I select no. 1 record from Assets table records
	  And I Open Drilldown from Detail Menu of Locations field
	  And I take screenshot of Asset Location Drilldown table records
	  And I press Show Path to Top button
      And I take screenshot of Asset Location Drilldown Path to Top table records
      And I press dialog Cancel button
	  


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
        | ALM ASSET TEST |
	  And I select no. 1 record from Assets table records
	  And I select action Delete Asset
	  And I select dialog button Yes
	  And I verify Asset table has no records
	  And I take screenshot of Delete Asset Test Scenario


		Examples:
      | role |
      | asset manager |
