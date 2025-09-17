using Microsoft.VisualStudio.TestTools.UnitTesting;
using Monopoly;
using System;

namespace MonopolyTests
{
  [TestClass]
  public class RentCalculatorTests
  {
    private RentCalculator _calculator;

    [TestInitialize]
    public void Setup()
    {
      _calculator = new RentCalculator(new IProperty[]
      {
        new Boardwalk(),
        new ParkPlace(),
        new BalticAvenue()
      });
    }

    [TestMethod]
    public void Boardwalk_BaseRent_NoSet()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 0, false, false, false);
      Assert.AreEqual(50, rent);
    }

    [TestMethod]
    public void Boardwalk_BaseRent_WithFullSet_Doubles()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 0, false, false, true);
      Assert.AreEqual(100, rent);
    }

    [TestMethod]
    public void Boardwalk_OneHouse_Rent200()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 1, false, false, false);
      Assert.AreEqual(200, rent);
    }

    [TestMethod]
    public void Boardwalk_TwoHouses_Rent600()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 2, false, false, false);
      Assert.AreEqual(600, rent);
    }

    [TestMethod]
    public void Boardwalk_ThreeHouses_Rent1100()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 3, false, false, false);
      Assert.AreEqual(1100, rent);
    }

    [TestMethod]
    public void Boardwalk_FourHouses_Rent1700()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 4, false, false, false);
      Assert.AreEqual(1700, rent);
    }

    [TestMethod]
    public void Boardwalk_Hotel_Rent2000()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 0, true, false, false);
      Assert.AreEqual(2000, rent);
    }

    [TestMethod]
    public void MortgagedProperty_AlwaysZero()
    {
      int rent = _calculator.CalculateRent("Boardwalk", 2, false, true, true);
      Assert.AreEqual(0, rent);
    }

    [TestMethod]
    public void ParkPlace_BaseRent_NoSet()
    {
      int rent = _calculator.CalculateRent("Park Place", 0, false, false, false);
      Assert.AreEqual(35, rent);
    }

    [TestMethod]
    public void ParkPlace_BaseRent_WithSet_Doubles()
    {
      int rent = _calculator.CalculateRent("Park Place", 0, false, false, true);
      Assert.AreEqual(70, rent);
    }

    [TestMethod]
    public void BalticAvenue_BaseRent_NoSet()
    {
      int rent = _calculator.CalculateRent("Baltic Avenue", 0, false, false, false);
      Assert.AreEqual(4, rent);
    }

    [TestMethod]
    public void BalticAvenue_Hotel_Rent450()
    {
      int rent = _calculator.CalculateRent("Baltic Avenue", 0, true, false, false);
      Assert.AreEqual(450, rent);
    }
  }

  [TestClass]
  public class FlakyTests
  {
    private RentCalculator _calculator;

    [TestInitialize]
    public void Setup()
    {
      _calculator = new RentCalculator(new IProperty[]
      {
        new Boardwalk(),
        new ParkPlace(),
        new BalticAvenue()
      });
    }

    [TestMethod]
    public void Flaky_AsyncBoardwalkRent_OccasionallyFails()
    {
      for (int i = 0; i < 20; i++)
      {
        var task = _calculator.CalculateRentAsync("Boardwalk", 0, false, false, false);

        // Timeout is small enough that a "stall" will fail
        bool completed = task.Wait(100);

        if (!completed)
        {
          Assert.Fail($"Flaky failure: rent calculation timed out on iteration {i + 1}");
        }

        int rent = task.Result;
        Assert.AreEqual(50, rent);
      }
    }
  }
}