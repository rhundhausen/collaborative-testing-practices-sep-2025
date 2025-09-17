using Microsoft.VisualStudio.TestTools.UnitTesting;
using Monopoly;

namespace Monopoly.UnitTests
{
  [TestClass]
  public class DieTests
  {
    [TestMethod]
    public void Die_Roll_Produces_Value_Between_1_and_6()
    {
      // Arrange
      var d = new Die();

      // Act
      d.Roll();
      int result = d.FaceValue;

      // Assert
      Assert.IsTrue(result >= 1 && result <= 6);
    }

    [TestMethod]
    public void Die_Default_Starts_With_Valid_Value()
    {
      // Arrange + Act
      var d = new Die();

      // Assert
      Assert.IsTrue(d.FaceValue >= 1 && d.FaceValue <= 6);
    }
  }
}
