Feature: 0.0.12 - New WO vs Close WO over time

The Maintainer Team Leader wants to run a New WO vs Close WO over time report.

@allure.label.epic:MaintenanceAndProduction
@allure.label.feature:NewWOvsCloseWOovertime
@allure.label.story:NewWOvsCloseWOovertime
@allure.label.severity:Minor
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRDWM-REG-0.0.12
Scenario: New WO vs Close WO over time
      Given I sign as <role>
	  And I open application Work Order Tracking (BRDA)
	  And I select action Run Reports
	  And I filter Report table:
		| Reports | 
		| New WO vs Close WO over time |
	  And I select no. 1 record from Reports table records
	  And I set report Start and End Date:
		| Start Date | End Date |
		| 01/01/2026 | 01/08/2026 |
		And I enter report details:
		| Work Type | Location |
		| =EM | =HORNSEY |
	  And I submit new WO vs close WO over time report
	  And I wait for page to load
	  And I take screenshot of New WO vs Close WO over time Report


	   Examples:
      | role |
      | maintainer team leader |
	
