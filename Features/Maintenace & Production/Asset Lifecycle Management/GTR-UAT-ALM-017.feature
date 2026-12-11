Feature: GTR-UAT-ALM-017 - Enter Readings directly to a CMP

Enter measurement data directly into a CMP

@allure.label.epic:ALM
@allure.label.feature:CreateaCharacteristicCMP
@allure.label.story:CreateaCharacteristicCMP
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-017
@allure.label.suite.scenario01.CreateaCharacteristicCMP
Scenario: 01) Create a Characteristic CMP
	Given I sign as <role>
	And I open application Condition Monitoring
	And I select create new record
	And I enter following Measure Point details:
		| Point | Description |
		| TALMT | ALM Characteristic CMP METER TEST | 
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
	And I take screenshot of Create a Characteristic CMP test Scenario one



		Examples:
      | role |
      | asset manager |




@allure.label.epic:ALM
@allure.label.feature:EnterReadingsDirectlyToACMP
@allure.label.story:EnterReadingsDirectlyToACMP
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-017
@allure.label.suite.scenario02.EnterReadingsDirectlyToACMP
 Scenario: 02) Enter Readings directly to a CMP
      Given I sign as <role>
	  And I open application Condition Monitoring
	  And I filter Measure Point details:
		| Point | Description |
		| TALMT | ALM Characteristic CMP METER TEST | 
	  And I select no. 1 record from Measure Point table records
	  And I select New Row under Measurements section
      And I open Select Value lookup of Observation field
	  And I select no. 2 record from Observation table records
	  And I save record
	  And I verify Readings
	  And I verify Measurement Date
	  And I take screenshot of Enter Readings directly to a CMP test Scenario two



	  Examples:
      | role |
      | asset manager |





@allure.label.epic:ALM
@allure.label.feature:DeleteEnterReadingsdirectlytoaCMP
@allure.label.story:DeleteEnterReadingsdirectlytoaCMP
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-017
@allure.label.suite.scenario03.DeleteEnterReadingsdirectlytoaCMP
 Scenario: 03) Delete Enter Readings directly to a CMP 
      Given I sign as <role>
	  And I open application Condition Monitoring
	  And I filter Measure Point details:
		| Point | Description |
		| TALMT | ALM Characteristic CMP METER TEST | 
	  And I select no. 1 record from Measure Point table records
	  And I select action Delete Measure Point
	  And I select dialog button Yes
	  And I verify Measure Point table has no records
	  And I take screenshot of Enter Readings directly to a CMP test Scenario three


		Examples:
      | role |
      | asset manager |
