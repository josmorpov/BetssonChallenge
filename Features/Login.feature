@login
Feature: Login Functionality
  As a user
  I want to login to the Swag Labs application
  So that I can access the app features

  Background:
    Given the app is open

  @positive
  Scenario: Successful login with valid credentials
    When I enter valid standard user credentials
    And I click the login button
    Then I see the products page

  @negative
  Scenario: Failed login with invalid username
    When I enter invalid username with valid password
    And I click the login button
    Then I see an error message containing "Username and password do not match any user in this service."

  @negative
  Scenario: Failed login with invalid password
    When I enter valid username with invalid password
    And I click the login button
    Then I see an error message containing "Username and password do not match any user in this service."

  @negative
  Scenario: Failed login with locked out user
    When I enter locked out user credentials
    And I click the login button
    Then I see an error message containing "Sorry, this user has been locked out."

  @negative
  Scenario: Failed login with empty username
    When I enter empty username with valid password
    And I click the login button
    Then I see an error message containing "Username is required"

  @negative
  Scenario: Failed login with empty password
    When I enter valid username with empty password
    And I click the login button
    Then I see an error message containing "Password is required"

  @negative
  Scenario: Failed login with empty credentials
    When I enter empty username and empty password
    And I click the login button
    Then I see an error message containing "Username is required"
