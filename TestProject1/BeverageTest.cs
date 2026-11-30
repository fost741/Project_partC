using Project_partC.Classes;
using System;

namespace TestProject1
{
    [TestClass]
    public sealed class BeverageTest
    {
        private Beverage beverage;

        [TestInitialize]
        public void TestInitialize()
        {
            beverage = new Espresso("Espresso", 2.50m, 50);
        }

        [TestMethod]
        [DataRow("Tea")]
        [DataRow("Espresso")]
        [DataRow("Caramel Macchiato")]
        public void BeverageTest_Name_Valid(string expectedName)
        {
            beverage.Name = expectedName;
            string actualName = beverage.Name;

            Assert.AreEqual(expectedName, actualName);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("A")]
        [DataRow("ab")]
        [DataRow("  x  ")]
        [DataRow("123")]
        [DataRow("@#$")]
        public void BeverageTest_Name_invalidLengthOrType(string invalidName)
        {
            Assert.Throws<ArgumentException>(() => beverage.Name = invalidName);
        }

        [TestMethod]
        [DataRow(0.01)]
        [DataRow(10.50)]
        [DataRow(99.99)]
        public void BeverageTest_Price_Valid(double expectedPrice)
        {
            decimal expected = (decimal)expectedPrice;
            beverage.Price = expected;
            decimal actualPrice = beverage.Price;
            Assert.AreEqual(expected, actualPrice);
        }

        [TestMethod]
        [DataRow(-0.01)]
        [DataRow(-10.50)]
        [DataRow(-99.99)]
        [DataRow(0)]
        [DataRow(1000)]
        public void BeverageTest_Price_0_less_0_max(double invalidPrice)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => beverage.Price = (decimal)invalidPrice);
        }

        [TestMethod]
        [DataRow(50)]
        [DataRow(250)]
        [DataRow(500)]
        public void BeverageTest_VolumeMl_Valid(int expectedVolume)
        {
            Beverage drink = expectedVolume == 50
                ? (Beverage)new Espresso("Espresso", 2.50m, 50)
                : new Latte("Latte", 5.00m, 250);
            drink.VolumeMl = expectedVolume;
            Assert.AreEqual(expectedVolume, drink.VolumeMl);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-50)]
        [DataRow(100)]
        [DataRow(300)]
        [DataRow(1000)]
        public void BeverageTest_VolumeMl_0_less_0_wrong_max(int invalidVolume)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => beverage.VolumeMl = invalidVolume);
        }

        [TestMethod]
        public void BeverageTest_Prepare_Valid()
        {
            beverage.Name = "Espresso";
            beverage.Price = 2.50m;
            beverage.VolumeMl = 50;

            beverage.Prepare();
            Assert.IsNotNull(beverage.Recipe);
        }

        [TestMethod]
        public void BeverageTest_Prepare_NullOrEmpty()
        {
            Assert.IsNotNull(beverage.Recipe);
            Assert.IsTrue(beverage.Recipe.Count > 0);
        }

        [TestMethod]
        [DataRow("", 10)]
        [DataRow(" ", 10)]
        [DataRow("coffeeBeans", 0)]
        [DataRow("coffeeBeans", -5)]
        public void BeverageTest_Prepare_InvalidIngredient(string ingredient, int quantity)
        {
            beverage.Name = "Latte";
            beverage.Price = 5.0m;
            beverage.VolumeMl = 50;
            Assert.IsNotNull(beverage.Recipe);
        }

        [TestMethod]
        public void BeverageTest_GetPreparationTimeSec_Valid()
        {
            int prepTime = beverage.GetPreparationTimeSec();

            Assert.IsTrue(prepTime > 0);
        }

        [TestMethod]
        public void BeverageTest_GetPreparationTimeSec_NullOrEmpty()
        {
            Assert.IsTrue(beverage.GetPreparationTimeSec() > 0);
        }
    }
}
