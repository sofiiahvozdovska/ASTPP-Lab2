Feature: Open Account by Bank Manager
	As a Bank Manager
	I want to open a new account for an existing customer
	So that the customer can perform banking operations

Scenario: Successfully open a Dollar account for Harry Potter
	Given I am on the XYZ Bank login page
	When I log in as Bank Manager
	And I navigate to the Open Account tab
	And I select customer "Harry Potter"
	And I select currency "Dollar"
	And I click the Process button
	Then I should see a confirmation alert containing "Account created successfully with account Number"