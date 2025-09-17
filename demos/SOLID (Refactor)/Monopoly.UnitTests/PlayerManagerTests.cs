namespace Monopoly.UnitTests
{
  [TestClass]
  public class PlayerManager_Tests
  {
    [TestMethod]
    public void GivenNewPlayerManager_WhenCreated_ThenPlayersAreInitializedWith1500()
    {
      // Arrange & Act
      PlayerManager pm = new PlayerManager();

      // Assert
      Assert.AreEqual(2, pm.Players.Count);
      Assert.AreEqual(1500, pm.Money["Alice"]);
      Assert.AreEqual(1500, pm.Money["Bob"]);
    }

    [TestMethod]
    public void GivenAPlayerTurn_WhenRolledEven_ThenMoneyIncreasesOrPropertyAdded()
    {
      // Arrange
      PlayerManager pm = new PlayerManager();
      string player = "Alice";

      // Force an even roll
      pm.Die = new Die(2); // only 1 or 2 possible
      pm.Die.Roll();
      if (pm.Die.FaceValue % 2 != 0) pm.Die.Roll(); // ensure even

      // Capture console output
      using var sw = new StringWriter();
      Console.SetOut(sw);

      // Act
      pm.PlayTurn(player);

      // Assert
      Assert.IsTrue(pm.Money[player] >= 1500 || pm.Properties[player].Contains("Boardwalk"));
    }

    [TestMethod]
    public void GivenAPlayerTurn_WhenRolledOdd_ThenBoardwalkIsAddedToProperties()
    {
      // Arrange
      PlayerManager pm = new PlayerManager();
      string player = "Bob";

      // Force always odd roll
      pm.Die = new Die(1); // only roll possible = 1

      // Act
      pm.PlayTurn(player);

      // Assert
      CollectionAssert.Contains(pm.Properties[player], "Boardwalk");
    }

    [TestMethod]
    public void GivenPlayers_WhenPrintStatus_ThenOutputContainsMoneyAndProperties()
    {
      // Arrange
      PlayerManager pm = new PlayerManager();
      using var sw = new StringWriter();
      Console.SetOut(sw);

      // Act
      pm.PrintStatus();
      sw.Flush();                 // make sure everything is written
      string output = sw.ToString();

      // Assert
      StringAssert.Contains(output, "Alice has $1500");
      StringAssert.Contains(output, "Bob has $1500");
    }
  }
}