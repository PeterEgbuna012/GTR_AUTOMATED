Feature: GTR-UAT-ALM-014 - Create a Gauge Meter

Create a Meter in order to record variable data, such a temperature.
A meter needs to be assigned to an asset to be recorded against. 

@allure.label.epic:ALM
@allure.label.feature:CreateaGaugeMeter
@allure.label.story:CreateaGaugeMeter
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-014
@allure.label.suite.scenario01.CreateaGaugeMeter
Scenario: 01) Create a Gauge Meter
	Given I sign as <role>
	And I open application Meters
	And I select create new record
	And I enter following Meter details:
		| Meter | Description |
		| ALM6.9 | ALM METER TEST |
	And I open Select Value lookup of Meter Type field
	And I filter table Meter Type:
		| Meter Type  |
		| GAUGE |
	And I select no. 1 record from Meter Type table records
	And I save record
	And I take screenshot of Create a Gauge Meter test Scenario



		Examples:
      | role |
      | asset manager |





@allure.label.epic:ALM
@allure.label.feature:DeleteCharacteristicMeter
@allure.label.story:DeleteCharacteristicMeter
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-014
@allure.label.suite.scenario02.DeleteCharacteristicMeter
 Scenario: 02) Delete Gauge Meter 
      Given I sign as <role>
	  And I open application Meters
	  And I filter Meters:
        | Meter | Description |
		| ALM6.9 | ALM METER TEST |
	  And I select no. 1 record from Meters table records
	  And I select action Delete Meters
	  And I select dialog button Yes
	  And I verify Meters table has no records
	  And I take screenshot of Delete Gauge Meter Test Scenario


		Examples:
      | role |
      | asset manager |
