using System;
using Reqnroll;

namespace Monopoly.StepDefinitions
{
    [Binding]
    public class ChanceCardStepDefinitions
    {
        [Given("a Chance deck with multiple cards")]
        public void GivenAChanceDeckWithMultipleCards()
        {
            throw new PendingStepException();
        }

        [When("the player draws a card from the Chance deck")]
        public void WhenThePlayerDrawsACardFromTheChanceDeck()
        {
            throw new PendingStepException();
        }

        [Then("the player should receive one Chance card")]
        public void ThenThePlayerShouldReceiveOneChanceCard()
        {
            throw new PendingStepException();
        }

        [Then("the Chance deck should have one less card")]
        public void ThenTheChanceDeckShouldHaveOneLessCard()
        {
            throw new PendingStepException();
        }
    }
}
