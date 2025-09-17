namespace Monopoly.UnitTests
{
  [TestClass]
  public class Die_Tests
  {
    [TestMethod]
    public void GivenANewDie_WhenCreated_ThenFaceValueIsBetween1And6()
    {
      // Arrange & Act
      Die d = new Die();

      // Assert
      Assert.IsTrue(d.FaceValue >= 1 && d.FaceValue <= 6);
    }

    [TestMethod]
    public void GivenADie_WhenRolled_ThenFaceValueIsBetween1And6()
    {
      // Arrange
      Die d = new Die();

      // Act
      d.Roll();
      int result = d.FaceValue;

      // Assert
      Assert.IsTrue(result >= 1 && result <= 6);
    }

    [TestMethod]
    public void GivenADieWithCustomSides_WhenRolled_ThenFaceValueRespectsBounds()
    {
      // Arrange
      Die d = new Die(20);

      // Act
      d.Roll();

      // Assert
      Assert.IsTrue(d.FaceValue >= 1 && d.FaceValue <= 20);
    }

    [TestMethod]
    public void GivenTwoDice_WhenRolledTogether_ThenSumIsBetween2And12()
    {
      // Arrange
      Die d1 = new Die();
      Die d2 = new Die();

      // Act
      int total = Die.RollMultiple(d1, d2);

      // Assert
      Assert.IsTrue(total >= 2 && total <= 12);
    }

    [TestMethod]
    public void GivenADie_WhenConvertedToString_ThenFaceValueIsEnclosedInBrackets()
    {
      // Arrange
      Die d = new Die();
      d.Roll();

      // Act
      string s = d.ToString();

      // Assert
      Assert.IsTrue(s.StartsWith("[") && s.EndsWith("]"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void GivenInvalidNumberOfSides_WhenDieIsCreated_ThenExceptionIsThrown()
    {
      // Act
      Die d = new Die(1);
    }

    [TestMethod]
    public void GivenADie_WhenRolledMultipleTimes_ThenValuesShouldEventuallyDiffer()
    {
      // Arrange
      Die d = new Die();
      d.Roll();
      int first = d.FaceValue;

      // Act
      bool foundDifferent = false;
      for (int i = 0; i < 10 && !foundDifferent; i++)
      {
        d.Roll();
        if (d.FaceValue != first)
        {
          foundDifferent = true;
        }
      }

      // Assert
      Assert.IsTrue(foundDifferent);
    }
  }
}