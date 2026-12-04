Feature: GTR-UAT-ALM-010 - Asset Decommission

Decommission of an asset

@allure.label.epic:ALM
@allure.label.feature:CreateanAsset
@allure.label.story:CreateanAsset
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-010
@allure.label.suite.scenario01.CreateanAsset
Scenario: 01) Create an Asset
	Given I sign as <role>
	And I open application Assets
	And I select create new record
	And I choose Select Value from Detail Menu of Asset Location field
	And I filter table Asset Location:
		| Location   |
		| BSL |
	And I select no. 1 record from Asset Location table records
	And I enter following Asset details:
		| Description | Serial Number |
		| ALM 1.0 TEST | 12345 |
	And I save record
	And I select Change Status button
	And I select Active from dropdown menu option of New Status field
	And I set Memo field to test
	And I press dialog button OK of Change Status dialog
	And I verify asset has status ACTIVE
	And I take screenshot of Create an Asset Scenario



		Examples:
      | role |
      | asset manager |




@allure.label.epic:ALM
@allure.label.feature:AssetDecommission
@allure.label.story:AssetDecommission
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-010
@allure.label.suite.scenario02.AssetDecommission
 Scenario: 02) Asset Decommission 
      Given I sign as <role>
	  And I open application Assets
	  And I filter Assets:
        | Description |
        | ALM 1.0 TEST |
	  And I select no. 1 record from Assets table records
	  And I select action change status
      And I select Decommission from dropdown of Change Status
	  And I set Memo field to test
	  #And I set field Memo to test
	  And I press dialog Ok button
      And I verify Asset status has DECOMMISSIONED
	  And I take screenshot of Asset Decommission Test Scenario


	  	Examples:
      | role |
      | asset manager |





@allure.label.epic:ALM
@allure.label.feature:DeleteAsset
@allure.label.story:DeleteAsset
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-010
@allure.label.suite.scenario03.DeleteAsset
 Scenario: 03) Delete Asset 
      Given I sign as <role>
	  And I open application Assets
	  And I filter Assets:
        | Description |
        | ALM 1.0 TEST |
	  And I select no. 1 record from Assets table records
	  And I select action Delete Asset
	  And I select dialog button Yes
	  And I verify Asset table has no records
	  And I take screenshot of Delete Asset Decommission Test Scenario


		Examples:
      | role |
      | asset manager |
