Feature: GTR-UAT-ALM-002 - Asset Update

An Asset record requires an update/amendment in Maximo

@allure.label.epic:ALM
@allure.label.feature:CreateanAsset
@allure.label.story:CreateanAsset
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-002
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
	#And I choose Select Value from Detail Menu of Rotating Item field
	#And I filter table Rotating Item:
		#| Item   |
		#| 015/011600 |
	#And I select no. 1 record from Rotating Item table records
	And I enter following Asset details:
		| Description | Serial Number |
		| TEST ALM 1.0 | 12345 |
	#And I open Select Value lookup of Calendar field
	#And I select no. 1 record from Calendar table records
	#And I open Select Value lookup of Asset Shift field
	#And I select no. 1 record from Shift table records
	#And I add following asset data:
		#|  Purchase Price | Replacement Cost | Budgeted | Inventory |
		#|  10 | 1  | 5 | 2 |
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
@allure.label.feature:DeleteAssetTemplate
@allure.label.story:DeleteAssetTemplate
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-002
@allure.label.suite.scenario02.DeleteAssetTemplate
 Scenario: 02) Asset Update
      Given I sign as <role>
	  And I open application Assets
	  And I filter asset table:
        | Asset Description | Status |
        | TEST ALM 1.0   | ACTIVE |
	  And I select no. 1 record from Assets table records
	  And I enter following Asset details:
		| Description | Serial Number |
		| TEST ALM 1.0 UPDATED | 002211 |
	  And I go to Tab Specifications
	  And I choose Select Value from Detail Menu of Classification field
	  And I select Classification 
	  And I go to Tab Meters
	  And I select button New Row
	  And I choose Select Value from Detail Menu of Meter field
	  And I filter table Meter:
		| Meter   |
		| HA17 |
      And I select no. 1 record from Meter table records
	  And I go to Tab Service Address
	  And I choose Select Value from Detail Menu of Service Address field
	   And I filter table Service Address:
		| Service Address  |
		| ABER |
      And I select no. 1 record from Service Address table records
	  And I save record
	  And I go to Tab Asset
	  And I verify asset has status ACTIVE
	  And I take screenshot of Asset Update test
	  

		Examples:
      | role |
      | asset manager |
