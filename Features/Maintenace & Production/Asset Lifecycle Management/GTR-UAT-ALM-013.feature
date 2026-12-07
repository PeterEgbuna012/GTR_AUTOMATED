Feature: GTR-UAT-ALM-013 - Create a Continuous Meter

Create a Meter in order to record data which periodically increases, such as mileage or usage hours.
A meter needs to be assigned to an asset to be recorded against. 

@allure.label.epic:ALM
@allure.label.feature:CreateaContinuousMeter
@allure.label.story:CreateaContinuousMeter
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-012
@allure.label.suite.scenario01.CreateaContinuousMeter
Scenario: 01) Create a Continuous Meter
	Given I sign as <role>
	And I open application Meters
	And I select create new record
	And I enter following Meter details:
		| Meter | Description |
		| ALM9.0 | ALM METER TEST |
	And I open Select Value lookup of Meter Type field
	And I filter table Meter Type:
		| Meter Type  |
		| CONTINUOUS |
	And I select no. 1 record from Meter Type table records
	And I open Select Value lookup of Reading Type field
	And I filter table Reading Type:
		| Reading Type |
		| DELTA |
	And I select no. 1 record from Reading Type table records
	And I open Select Value lookup of Unit of Measure field
	And I filter table Unit of Measure:
		| Unit of Measure |
		| EA |
	And I select no. 1 record from Unit of Measure table records
	And I save record
	And I take screenshot of Create a Continuous Meter test Scenario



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
 Scenario: 02) Delete Continuous Meter 
      Given I sign as <role>
	  And I open application Meters
	  And I filter Meters:
        | Meter | Description |
		| ALM9.0 | ALM METER TEST |
	  And I select no. 1 record from Meters table records
	  And I select action Delete Meters
	  And I select dialog button Yes
	  And I verify Meters table has no records
	  And I take screenshot of Delete Continuous Meter Test Scenario


		Examples:
      | role |
      | asset manager |



