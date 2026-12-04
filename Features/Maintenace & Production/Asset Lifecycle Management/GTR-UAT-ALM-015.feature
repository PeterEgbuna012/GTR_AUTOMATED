Feature: GTR-UAT-ALM-015 - Create a Gauge CMP

Create Condition Monitoring Points in order to record changes and send alerts when conditions are met

@allure.label.epic:ALM
@allure.label.feature:CreateaGaugeCMP
@allure.label.story:CreateaGaugeCMP
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-015
@allure.label.suite.scenario01.CreateaGaugeCMP
Scenario: 01) Create a Gauge CMP
	Given I sign as <role>
	And I open application Condition Monitoring
	And I select create new record
	And I enter following Condition Monitoring details:
		| Description |
		| ALM GAUGE CMP METER TEST |
    And I choose Select Value from Detail Menu of Condition Monitoring Asset field
	And I filter table Condition Monitoring Asset:
		| Asset  |
		| 1000000 |
	And I select no. 1 record from Condition Monitoring Asset table records
	And I choose Select Value from Detail Menu of Condition Monitoring Meter field
	And I filter table Condition Monitoring Meter Type:
		| Meter Type  |
		| GAUGE |
	And I select no. 1 record from Condition Monitoring Meter Type table records
	And I enter following Condition Monitoring data: 
	    | Upper Warning Limit | Upper Action Limit | Lower Warning Limit | Lower Action Limit |
		| 5 | 10 | 2 | 1 |
    And I choose Select Value from Detail Menu of Upper Limit PM field
	And I select no. 1 record from Upper Limit PM table records
	And I choose Select Value from Detail Menu of Lower Limit PM field
	And I select no. 1 record from Lower Limit PM table records
	And I save record
	And I verify Measure Point values
	And I take screenshot of Create a Gauge CMP test Scenario



		Examples:
      | role |
      | asset manager |



@allure.label.epic:ALM
@allure.label.feature:DeleteCharacteristicMeter
@allure.label.story:DeleteCharacteristicMeter
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-015
@allure.label.suite.scenario02.DeleteCharacteristicMeter
 Scenario: 02) Delete Gauge CMP 
      Given I sign as <role>
	  And I open application Condition Monitoring
	  And I filter Condition Monitoring:
        | Description |
		| ALM GAUGE CMP METER TEST |
	  And I select no. 1 record from Condition Monitoring table records
	  And I select action Delete Measure Point
	  And I select dialog button Yes
	  And I verify Measure Point table has no records
	  And I take screenshot of Delete Gauge CMP Meter Test Scenario


		Examples:
      | role |
      | asset manager |

