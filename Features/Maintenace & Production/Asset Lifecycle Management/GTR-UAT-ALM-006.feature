Feature: GTR-UAT-ALM-006 - Search for Location

Retrieve an existing Location from Maximo using search functions

@allure.label.epic:ALM
@allure.label.feature:SearchforLocation
@allure.label.story:SearchforLocation
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTRUAT-ALM-006
@allure.label.suite.scenario.SearchforLocation
Scenario: Search for a Location
	Given I sign as <role>
	And I open application Locations (Tr)
	And I choose Classification from Detail Menu of Locations field
	And I take screenshot of Classification table records
	And I select no. 2 record from Classification Location table records
	And I verify Locations table has records
	And I take screenshot of Locations table records
	And I select no. 1 record from Locations table records
	And I take screenshot of Location details


	Examples:
      | role |
      | asset manager |

