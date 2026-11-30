using Project_partC.Classes;
using System;
using System.Collections.Generic;

namespace TestProject1
{
    [TestClass]
    public sealed class IngredientStockTest
    {
        private IngredientStock stock;

        [TestInitialize]
        public void TestInitialize()
        {
            stock = new IngredientStock();
        }

        [TestMethod]
        [DataRow("Tea", 100, 50, 150)]
        [DataRow("CoffeeBeans", 500, 250, 750)]
        public void IngredientStockTest_RefillStock_Valid(string item, int firstAdd, int secondAdd, int expectedTotal)
        {
            stock.RefillStock(item, firstAdd);
            stock.RefillStock(item, secondAdd);

            Assert.AreEqual(expectedTotal, stock.IngredientsMap[item]);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow("A")]
        [DataRow("ab")]
        public void IngredientStockTest_RefillStock_InvalidItemNames(string invalidItem)
        {
            Assert.Throws<ArgumentException>(() => stock.RefillStock(invalidItem, 100));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(-500)]
        [DataRow(100001)]
        public void IngredientStockTest_RefillStock_ZeroNegativeOrExceed(int invalidAmount)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => stock.RefillStock("Milk", invalidAmount));
        }

        [TestMethod]
        [DataRow(100, 20, 80)]
        [DataRow(18, 18, 0)]
        public void IngredientStockTest_CheckAndDeduct_ValidAndBoundaryAmounts(int initialStock, int requiredAmount, int expectedRemaining)
        {
            stock.RefillStock("CoffeeBeans", initialStock);
            Dictionary<string, int> required = new Dictionary<string, int>
            {
                { "CoffeeBeans", requiredAmount }
            };

            bool result = stock.CheckAndDeduct(required);

            Assert.IsTrue(result);
            Assert.AreEqual(expectedRemaining, stock.IngredientsMap["CoffeeBeans"]);
        }

        [TestMethod]
        public void IngredientStockTest_CheckAndDeduct_InsufficientSingleOrMultiIngredient()
        {
            stock.RefillStock("CoffeeBeans", 50);
            stock.RefillStock("Milk", 100);
            Dictionary<string, int> required = new Dictionary<string, int>
            {
                { "CoffeeBeans", 20 },
                { "Milk", 101 }
            };

            bool result = stock.CheckAndDeduct(required);

            Assert.IsFalse(result);
            Assert.AreEqual(50, stock.IngredientsMap["CoffeeBeans"]);
            Assert.AreEqual(100, stock.IngredientsMap["Milk"]);
        }

        [TestMethod]
        public void IngredientStockTest_CheckAndDeduct_MissingIngredientKey()
        {
            stock.RefillStock("CoffeeBeans", 50);
            Dictionary<string, int> required = new Dictionary<string, int>
            {
                { "VanillaSyrup", 15 }
            };

            bool result = stock.CheckAndDeduct(required);

            Assert.IsFalse(result);
            Assert.AreEqual(50, stock.IngredientsMap["CoffeeBeans"]);
        }

        [TestMethod]
        public void IngredientStockTest_CheckAndDeduct_NullOrEmptyDictionary()
        {
            Assert.Throws<ArgumentNullException>(() => stock.CheckAndDeduct(null));
            Assert.Throws<ArgumentException>(() => stock.CheckAndDeduct(new Dictionary<string, int>()));
        }

        [TestMethod]
        [DataRow("", 10)]
        [DataRow("   ", 10)]
        [DataRow("CoffeeBeans", 0)]
        [DataRow("CoffeeBeans", -10)]
        public void IngredientStockTest_CheckAndDeduct_InvalidKeyOrNegativeQuantity(string key, int qty)
        {
            stock.RefillStock("CoffeeBeans", 50);
            Dictionary<string, int> required = new Dictionary<string, int>
            {
                { key, qty }
            };

            Assert.Throws<ArgumentException>(() => stock.CheckAndDeduct(required));
            Assert.AreEqual(50, stock.IngredientsMap["CoffeeBeans"]);
        }
    }
}
