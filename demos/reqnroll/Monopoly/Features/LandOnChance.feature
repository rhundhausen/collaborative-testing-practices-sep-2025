Feature: Chance Card
  In order to simulate drawing a random Chance card
  As a player I want to be able to pull a card from the Chance deck

  Scenario: Player draws a Chance card
    Given a Chance deck with multiple cards
    When the player draws a card from the Chance deck
    Then the player should receive one Chance card
    And the Chance deck should have one less card