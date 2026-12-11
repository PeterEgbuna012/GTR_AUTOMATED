Feature: GTR-UAT-ALM-016 - Create a Characteristic CMP

Create Condition Monitoring Points in order to record changes and send alerts when conditions are met

@allure.label.epic:ALM
@allure.label.feature:CreateaCharacteristicCMP
@allure.label.story:CreateaCharacteristicCMP
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-016
@allure.label.suite.scenario01.CreateaCharacteristicCMP
Scenario: 01) Create a Characteristic CMP
	Given I sign as <role>
	And I open application Condition Monitoring
	And I select create new record
	And I enter following Measure Point details:
		| Point | Description |
		| TAALM | ALM Characteristic CMP METER TEST | 
    And I choose Select Value from Detail Menu of Condition Monitoring Asset field
	And I filter table Condition Monitoring Asset:
		| Asset  |
		| 1000000 |
	And I select no. 1 record from Condition Monitoring Asset table records
	And I choose Select Value from Detail Menu of Condition Monitoring Meter field
	And I filter table Condition Monitoring Meter Type:
		| Meter Type  |
		| CHARACTERISTIC |
	And I select no. 1 record from Condition Monitoring Meter Type table records
	And I select New Row under Characteristic Action Values section
	And I open Select Value lookup of Value field
	And I select no. 2 record from Value table records
	And I choose Select Value from Detail Menu of Characteristic Action Values Job Plan field
	And I select no. 1 record from Characteristic Action Values Job Plan table records
	And I open Details Menu lookup of Work Order Template field
	And I select no. 1 record from Characteristic Action Values Work Order Template table records
	And I save record
	And I verify Point values
	And I verify Meter Type
	And I verify Characteristic Action Values
	And I take screenshot of Create a Characteristic CMP test Scenario



		Examples:
      | role |
      | asset manager |






@allure.label.epic:ALM
@allure.label.feature:DeleteCharacteristicMeterCMP
@allure.label.story:DeleteCharacteristicMeterCMP
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-016
@allure.label.suite.scenario02.DeleteCharacteristicMeterCMP
 Scenario: 02) Delete Characteristic CMP 
      Given I sign as <role>
	  And I open application Condition Monitoring
	  And I filter Measure Point details:
		| Point | Description |
		| TAALM | ALM Characteristic CMP METER TEST | 
	  And I select no. 1 record from Measure Point table records
	  And I select action Delete Measure Point
	  And I select dialog button Yes
	  And I verify Measure Point table has no records
	  And I take screenshot of Delete Characteristic CMP Test Scenario


		Examples:
      | role |
      | asset manager |
