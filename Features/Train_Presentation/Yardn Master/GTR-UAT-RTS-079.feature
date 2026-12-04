Feature: GTR-UAT-RTS-079 Depot View - Notes

As an engineer or POM there may be a need to create notes for a unit to let others know important information about what's going on or any issues, especially over a shift change.
@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:ViewNotes
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-079
@allure.label.suite.scenario01.ViewNotes
Scenario: 01) View Notes
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | BRIGHTON-YARD |
	And I select no.1 record Yard Asset table records
	And I select Unit on Roads
	And I select View Details
	And I go to Notes tab
	And I select Add Note button
	And I open select value lookup of Note Type field
	And I select no.1 record from Note Type table records 
	And I enter the following details:
       | Subject | Note |
       | Test Subject | Test Note |
	And I save the note
	And I take screenshot of the saved note


  Examples:   
	| role     |
	| fam user |



@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:UpdateNotes
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-079
@allure.label.suite.scenario02.UpdateNotes
Scenario: 02) Update Notes
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | BRIGHTON-YARD |
	And I select no.1 record Yard Asset table records
	And I select Unit on Roads
	And I select View Details
	And I go to Notes tab
	And I expand the Notes tab
	And I update the following details:
       | Note |
       | Update Note Test |
	And I save the note
	And I take screenshot of Updated note


	Examples:
	| role     |
	| fam user |



@allure.label.epic:YardMaster
@allure.label.feature:DepotView
@allure.label.story:DeleteNotes
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-079
@allure.label.suite.scenario03.DeleteNotes
Scenario: 03) Delete Notes
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | BRIGHTON-YARD |
	And I select no.1 record Yard Asset table records
	And I select Unit on Roads
	And I select View Details
	And I go to Notes tab
	And I expand the Notes tab
	And I select Delete note
	And I take screenshot of Deleted note



	Examples:
	| role     |
	| fam user |