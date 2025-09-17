using Microsoft.VisualStudio.TestTools.UnitTesting;
using Monopoly;

namespace MonopolyTests
{
  [TestClass]
  public class LegacyCodeTests
  {
    [TestMethod]
    public void Seam_Boardwalk_NoHouses_WithMonopoly_DoublesBaseRent() {
      
      // Arrange and Act
      int rent = RentCalculator.CalculateRent("Boardwalk", 0, false, false, "DarkBlue");

      // Assert
      Assert.AreEqual(100, rent); // Base rent is 50, doubled to 100

    }

    [TestMethod]
    public void Seam_MortgagedProperty_AlwaysReturnsZeroRent()
    {

      // Arrange and Act
      int rent = RentCalculator.CalculateRent("Boardwalk", 3, false, true, "DarkBlue");

      // Assert
      Assert.AreEqual(0, rent); // No rent for mortgaged properties

    }

    [TestMethod]
    public void Sprout_Boardwalk_NoHouses_NoHotel_WithMonopoly_DoublesBaseRent()
    {
      // Arrange
      string propertyName = "Boardwalk";
      int houses = 0;
      bool hotel = false;
      bool isMortgaged = false;
      string colorGroupOwner = "DarkBlue"; // Monopoly

      // Act
      int rent = Monopoly.RentCalculator.CalculateRent(propertyName, houses, hotel, isMortgaged, colorGroupOwner);

      // Assert
      Assert.AreEqual(100, rent); // Base rent 50, doubled for monopoly
    }

  }
}
