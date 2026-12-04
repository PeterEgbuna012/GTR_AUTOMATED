Feature: GTR-UAT-ALM-001 - Create Asset from Asset Template

  As a user, A Part does not have a corresponding Asset created, the Asset will be created manually from an Asset Template. 

@allure.label.epic:ALM
@allure.label.feature:CreateAssetFromAssetTemplate
@allure.label.story:CreateAssetFromAssetTemplate
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-001
@allure.label.suite.scenario01.CreateAssetFromAssetTemplate
Scenario: 01) Create Asset from Asset Template
	Given I sign as <role>
	And I open application Assets Template
	And I select create new record
	And I enter following Asset data:
		| Asset Template | Description | Asset Description |
		| ALM01 | Asset  Auto Test  | Asset Auto Test |
	And I open Select Value lookup of Asset Type field
	And I filter table Asset Type:
		| Asset Type   |
		| FACILITIES |
	And I select no. 1 record from Asset Type table records
	And I choose Select Value from Detail Menu of Manufacturer field
	And I filter table Manufacturer:
		| Company |
		| M000004 |
	And I select no. 1 from Manufacturer table records
	And I choose Select Value from Detail Menu of Vendor field
	And I filter table Vendor:
		| Company |
		| 5551 |
	And I select no. 1 record from Vendor table records
	And I add following data:
		|  Purchase Price | Replacement Cost | Budgeted | Priority |
		|  100 | 20  | 50 | 2 |
    And I save record
	And I select action change status to ACTIVE
	And I select dialog button OK
	And I verify asset status ACTIVE
	And I take screenshot of Create Asset from Asset Template test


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
 Scenario: 02) Delete Asset Template
      Given I sign as <role>
	  And I open application Assets Template
	  And I filter table Assets Template:
        | Assets Template |
        | ALM01  |
	  And I select no. 1 record from Assets Template table records
	  And I select action Delete Asset Template
	  And I select dialog button Yes
	  And I verify Asset table has no records
	  And I take screenshot of Delete Asset Template test


		Examples:
      | role |
      | asset manager |

