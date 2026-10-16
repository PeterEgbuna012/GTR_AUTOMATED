Feature: GTR-UAT-RTS-028 Move Request Tab - Update an Existing Move Request

As a Panel Operations Manager, Engineer, Shunter, I want to make an amendment to a Move Request I previously created
@allure.label.epic:YardMaster
@allure.label.feature:AvailableforServiceTab
@allure.label.story:AddaNewServiceLine
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-028
@allure.label.suite.scenario01.AddaNewServiceLine
Scenario: 01) Available for Service Tab - Add a New Service Line
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset |
       | THREE-BRIDGES-YARD  |
	And I select no.1 record Service Management table records
	And I go to Available for Service Tab
	And I go to Departures sub tab
	And I select Add a New Service Line
	And I select value lookup of Destination
	And I filter table Destination:
	   | Destination |
	   | THREE-BRIDGES-YARD |
	And I select no.1 record Destination table records
	And I select value lookup of Direction field
	And I filter Direction: 
	   | Direction |
	   | S |
	And I select no.1 record Direction table records
	And I enter Departure and Arrival Time: 
		| Departure Time | Arrival Time |
		| 18:20:00       | 18:45:00     |
	And I enter Service Line Details:
		| Diagram ID | Notes | Duty Number |
		| SU311      | Test  | 1234        |
	And I select OK dialog button of Add a New Service Line
	And I take screenshot of New Service Line
	And I go to Available for Service sub tab
	And I select action Allocate Departure Timetable
	And I click on Yes dialog button of system message
	And I select no.1 record of Allocate Departure Timetable table records
	And I select Allocate Departure Service
	And I take screenshot of Allocate Departure Service
	And I go to Departures sub tab
	And I select action Depart Train
	And I set Off Berth Time to today's Time
	And I select value lookup of Delay Code
	And I filter Delay Code: 
	   | Delay Code |
	   | ES |
	And I select no.1 record from Delay Code table records
	And I enter Delay Reason: 
	   | Delay Reason |
	   | TESTING      |
	And I click OK dialog button of Depart Train
	And I take screenshot of departed train
	And I go to Recently Departed sub Tab
	And I take screenshot of Recently Departed sub Tab


   Examples:   
	| role |
	| Panel Operations Manager |




@allure.label.epic:YardMaster
@allure.label.feature:InService/ArrivingTab
@allure.label.story:ArrivingaTrainthatisinService
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-028
@allure.label.suite.scenario02.ArrivingaTrainthatisinService
Scenario: 02) In Service / Arriving Tab - Arriving a Train that is in Service
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | THREE-BRIDGES-YARD |
	And I select no.1 record Yard Asset table records
	And I go to In Service / Arriving Tab
	And I select action Arrive to Road
	And I select value lookup of Arrival Road field
	And I filter Arrival Road:
		| Arrival Road |  
		| TB-DN-01 |
	And I select no.1 record from Arrival Road table
	#And I set Arrived
	#And I set Accepted
	#And I set Yard
	And I select dialog Arrive Service button
	And I take screenshot of Arrive Service Test
	And I go to Depot View Tab
	And I take screenshot of Depot View Tab


	Examples:
      | role |
      | Panel Operations Manager |



@allure.label.epic:YardMaster
@allure.label.feature:InService/ArrivingTab
@allure.label.story:CreateaMoveRequest
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-028
@allure.label.suite.scenario03.CreateaMoveRequest
Scenario: 03) Create a Move Request
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | THREE-BRIDGES-YARD |
	And I select no.1 record Yard Asset table records
	And I select Unit on Roads
	And I Select Create Move Request
	And I select value lookup of Road field
	And I filter Road:
		| Road |  
		| TB-DN-02 |
	And I select no.1 record from Road table
	And I set Move By Date
	And I click ok dailog button of Create Move Request
	And I take screenshot of Create Move Request
	And I go to At Location Tab
	And I click select action menu Create Move Request
	#And I select action Manage Move Request
	And I select value lookup of Road field
	And I filter Road:
		| Road |  
		| TB-DN-03 |
	And I select no.1 record from Road table
	And I modify Move By Date
	And I click ok dailog button of Move Request Details
	And I take screenshot of Create a Move Request Test Scenario


	Examples:
      | role |
      | Panel Operations Manager |




@allure.label.epic:YardMaster
@allure.label.feature:MoveRequestTab
@allure.label.story:UpdateanExistingMoveRequest
@allure.label.severity:critical
@allure.label.layer:e2e
@allure.label.owner:Peter
@allure.label.suite:GTR-UAT-RTS-028
@allure.label.suite.scenario04.UpdateanExistingMoveRequest
Scenario: 04) Move Request Tab - Update an Existing Move Request
	Given I sign as <role>
	And I open application Depot Management (BRDF)
	And I filter table Yard Asset:
       | Yard Asset | 
       | THREE-BRIDGES-YARD |
	And I select no.1 record Yard Asset table records
	And I go to Move Request Tab
	And I select action Manage Move Request
	And I modify Move By Date field
	And I Open select value lookup of Destination
	And I filter Destination:
		| Destination |  
		| TB-06-RD  |
	And I select no.1 record from Destination table records
	And I click ok dailog button of Move Request
	And I take screenshot of Update Move Request Details Test Scenario


	Examples:
      | role |
      | Panel Operations Manager |
		
