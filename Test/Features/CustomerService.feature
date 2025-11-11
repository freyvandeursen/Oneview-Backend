Feature: CustomerService

A short summary of the feature

@tag1
Scenario: Add a new customer
	Given I create a new customer with ID "CUST777"
	When I add the customer
	Then the customer should be retrievable by ID "CUST777"
