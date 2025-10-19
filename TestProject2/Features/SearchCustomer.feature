Feature: Search Customer
  As a bank manager
  I want to search customers by name
  So that I can quickly find the needed users in the system

  Scenario: Search for existing customer
    Given I open the BankingProject app
    And I login as Bank Manager
    When I navigate to the "Customers" tab
    And I search for "Harry"
    Then I should see "Harry" in the search results

  Scenario: Search for non-existing customer
    Given I open the BankingProject app
    And I login as Bank Manager
    When I navigate to the "Customers" tab
    And I search for "Milka"
    Then I should see no results
