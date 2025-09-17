using Microsoft.VisualStudio.TestTools.UnitTesting;
using Monopoly;

namespace MonopolyTests
{
  [TestClass]
  public class DieTests
  {
    [TestMethod]
    public void Roll_SetsFaceValueBetween1And6()
    {
      var die = new Die();
      die.Roll();
      Assert.IsTrue(die.FaceValue >= 1 && die.FaceValue <= 6,
        $"FaceValue was {die.FaceValue}, expected between 1 and 6.");
    }

    [TestMethod]
    public void Roll_ChangesFaceValue()
    {
      var die = new Die();
      die.Roll();
      int firstValue = die.FaceValue;
      die.Roll();
      int secondValue = die.FaceValue;
      Assert.AreNotEqual(firstValue, secondValue,
        "Expected FaceValue to change after rolling again. (It might match rarely by chance.)");
    }

    [TestMethod]
    public void FaceValue_DefaultIsZeroBeforeRoll()
    {
      var die = new Die();
      Assert.AreEqual(0, die.FaceValue,
        "Expected default FaceValue to be 0 before rolling.");
    }
  }
}
