Feature: Navigation Through Home Menu

Identifying the API demo's app menus that's work correctly

@TC_001
Scenario: Validating Views menu
	Given user launches the Test Multiple plugin App
	When user selects "Views" Menu
	And user selects "Animation" Menu
	And user selects "3D Transition" Menu
	And user selects "Lake Tahoe" Menu
	Then user should see the image of Lake Tahoe

Scenario: Validate error when invalid menu is selected
   Given user launches the Test Multiple plugin App
   When user selects "InvalidMenu" Menu
  

Scenario: Validating Text menu
	Given user launches the Test Multiple plugin App
	When user selects "Text" Menu
	And user selects "Linkify" Menu
    Then user should verify the text

Scenario: Validate error when invalid Text menu selected
	Given user launches the Test Multiple plugin App
	When user selects "InvalidMenu" Menu
	And user selects "Linkify" Menu
    Then user should verify the text

Scenario: Validating Preference menu
    Given user launches the Test Multiple plugin App
	When user selects "Preference" Menu
	And user selects "Preference dependencies" Menu
	And user selects "WiFi" checkbox Menu
	And user selects "WiFi settings" Menu
	And user should enters the wifi name "Surendra Wifi" in text field
	And User click on the "OK" button
	Then user should verify it will redirect to the previous page