Feature: GTR-UAT-ALM-003 - Change Asset Status

An Asset requires its Status changing, for example when making active or decommissioning.

@allure.label.epic:ALM
@allure.label.feature:CreateanAsset
@allure.label.story:CreateanAsset
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-003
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
		| TAUTO ALM 1.0 | 12345 |
	And I save record
	And I select Change Status button
	And I select Active from dropdown menu option of New Status field
	And I set Memo field to test
	And I press dialog button OK of Change Status dialog
	And I verify asset has status ACTIVE
	And I take screenshot of Create an Asset test



		Examples:
      | role |
      | asset manager |





@allure.label.epic:ALM
@allure.label.feature:ChangeAssetStatus
@allure.label.story:ChangeAssetStatus
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-002
@allure.label.suite.scenario02.ChangeAssetStatus
 Scenario: 02) Change Asset Status
      Given I sign as <role>
	  And I open application Assets
	  And I filter asset table:
        | Asset Description | Status |
        | TAUTO ALM 1.0   | ACTIVE |
	  And I select no. 1 record from Assets table records
	  And I select Change Status button
	  And I select Inactive from dropdown menu option of New Status field
	  And I set Memo field to test
      And I press dialog button OK of Change Status dialog
      And I verify asset has status INACTIVE
	  And I take screenshot of Change Asset Status test



		Examples:
      | role |
      | asset manager |


