Feature: GTR-UAT-RTS-080 Depot View - Enable Shunt Mode

A short summary of the feature

@allure.label.epic:YardMaster
@allure.label.feature:DepotViewTab
@allure.label.story:EnableShuntMode
@allure.label.severity:Trivial
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-080
Scenario: Enable Shunt Mode
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset |
       | LITTLEHAMPTON-YARD |
	And I select no.1 record Yard Asset table records
	And I select no.1 Road
	And I Add Road Attribute
	And I select New Row button under Fleet Availability Attributes
	And I select Value lookup of Attribute field
	And I filter Attributes:
       | Attributes |
       | SHUNT  |
	And I select no.1 record Attribute table records
	And I click OK dialog button of Attribute dropdown list
	And I take screenshot of Shunt Mode Attribute
	And I select Blocked road
	And I Delete Road Attribute
	And I click OK dialog button of Attribute dropdown list
	And I take screenshot of Deleted Shunt Mode Attribute


	Examples:
      | role |
      | Panel Operations Manager |
