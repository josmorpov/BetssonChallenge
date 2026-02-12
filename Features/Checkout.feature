@checkout
Feature: Checkout Functionality
  As a user
  I want to add products to cart and checkout
  So that I can complete a purchase

  Background:
    Given I have logged in with valid credentials
    And I am on the products page

  @positive
  Scenario: Add single product to cart
    When I add the first available product to the cart
    Then the cart contains 1 item
    When I navigate to the cart page
    Then the first product is in the cart

  @positive
  Scenario: Add multiple products to cart
    When I add the first available product to the cart
    And I add the second available product to the cart
    Then the cart contains 2 items
    When I navigate to the cart page
    Then the first product is in the cart
    And the second product is in the cart

  @positive
  Scenario: Remove product from cart
    When I add the first available product to the cart
    And I navigate to the cart page
    And I remove the first product from the cart
    Then the cart is empty

  @positive
  Scenario: Remove specific product from multiple items in cart
    When I add the first available product to the cart
    And I add the second available product to the cart
    And I navigate to the cart page
    And I remove the first product from the cart
    Then the cart contains 1 item
    When I navigate to the cart page
    Then the second product is in the cart

  @positive
  Scenario: Complete checkout with valid information
    When I add the first available product to the cart
    And I navigate to the cart page
    And I proceed to checkout
    And I enter checkout information with valid data
    And I click continue to checkout overview
    And I complete the purchase
    Then I see the order confirmation page

  @negative
  Scenario: Cancel checkout from overview page
    When I add the first available product to the cart
    And I navigate to the cart page
    And I proceed to checkout
    And I enter checkout information with valid data
    And I click continue to checkout overview
    And I cancel the checkout
    Then I see the products page
    And the cart contains 1 item

  @negative
  Scenario: Attempt checkout with missing first name
    When I add the first available product to the cart
    And I navigate to the cart page
    And I proceed to checkout
    And I enter checkout information with empty first name
    And I try to continue
    Then I see first name required error message

  @negative
  Scenario: Attempt checkout with missing last name
    When I add the first available product to the cart
    And I navigate to the cart page
    And I proceed to checkout
    And I enter checkout information with empty last name
    And I try to continue
    Then I see last name required error message

  @negative
  Scenario: Attempt checkout with missing zip code
    When I add the first available product to the cart
    And I navigate to the cart page
    And I proceed to checkout
    And I enter checkout information with empty zip code
    And I try to continue
    Then I see postal code required error message

  @positive
  Scenario: Add multiple products and complete checkout
    When I add the first available product to the cart
    And I add the second available product to the cart
    And I navigate to the cart page
    And I proceed to checkout
    And I enter checkout information with valid data
    And I click continue to checkout overview
    And I complete the purchase
    Then I see the order confirmation page
