@navigation
Feature: Navigation Functionality
  As a user
  I want to navigate between pages in the app
  So that I can access different sections

  Background:
    Given I have logged in with valid credentials
    And I am on the products page

  @positive
  Scenario: Navigate from products to cart
    When I click the cart icon
    Then I see the cart page

  @positive
  Scenario: Navigate from cart back to products
    Given I am on the cart page
    When I click the continue shopping button
    Then I see the products page

  @positive
  Scenario: Filter products by name
    When I filter products by "Name (A to Z)"
    Then the products are sorted alphabetically

  @positive
  Scenario: Sort products by name reverse
    When I filter products by "Name (Z to A)"
    Then the products are sorted alphabetically in reverse

  @positive
  Scenario: Sort products by price
    When I filter products by "Price (low to high)"
    Then the products are sorted by price

  @positive
  Scenario: Sort products in reverse order
    When I filter products by "Price (high to low)"
    Then the products are sorted by price in descending order