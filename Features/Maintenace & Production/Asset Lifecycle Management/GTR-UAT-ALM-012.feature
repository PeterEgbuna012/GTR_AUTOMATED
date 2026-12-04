Feature: GTR-UAT-ALM-012 - Create a Characteristic Meter

Create a Meter in order to record pre-determined observational data

@allure.label.epic:ALM
@allure.label.feature:CreateaCharacteristicMeter
@allure.label.story:CreateaCharacteristicMeter
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-012
@allure.label.suite.scenario01.CreateaCharacteristicMeter
Scenario: 01) Create a Characteristic Meter
	Given I sign as <role>
	And I open application Meters
	And I select create new record
	And I enter following Meter details:
		| Meter | Description |
		| ALM5.0 | ALM METER TEST |
	And I open Select Value lookup of Meter Type field
	And I filter table Meter Type:
		| Meter Type  |
		| CHARACTERISTIC |
	And I select no. 1 record from Meter Type table records
	And I open Select Value lookup of Domain field
	And I filter table Domain:
		| Domain |
		| ABCTYPE |
	And I select no. 1 record from Domain table records
	And I save record
	And I take screenshot of Create a Characteristic Meter test Scenario



		Examples:
      | role |
      | asset manager |


@allure.label.epic:ALM
@allure.label.feature:DeleteCharacteristicMeter
@allure.label.story:DeleteCharacteristicMeter
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-012
@allure.label.suite.scenario02.DeleteCharacteristicMeter
 Scenario: 02) Delete Characteristic Meter 
      Given I sign as <role>
	  And I open application Meters
	  And I filter Meters:
        | Meter | Description |
		| ALM5.0 | ALM METER TEST |
	  And I select no. 1 record from Meters table records
	  And I select action Delete Meters
	  And I select dialog button Yes
	  And I verify Meters table has no records
	  And I take screenshot of Delete Characteristic Meter Test Scenario


		Examples:
      | role |
      | asset manager |
