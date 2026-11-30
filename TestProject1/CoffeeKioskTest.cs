using Project_partC.Classes;
using Project_partC.Enums;
using System;

namespace TestProject1
{
    [TestClass]
    public sealed class CoffeeKioskTest
    {
        private CoffeeKiosk kiosk;
        private IngredientStock stock;
        private Order order;

        [TestInitialize]
        public void TestInitialize()
        {
            kiosk = new CoffeeKiosk();
            stock = new IngredientStock();
            order = new Order();
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(105)]
        [DataRow(9999)]
        public void CoffeeKioskTest_KioskId_ValidPositiveIds(int validId)
        {
            kiosk.KioskId = validId;
            int actualId = kiosk.KioskId;

            Assert.AreEqual(validId, actualId);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(-100)]
        public void CoffeeKioskTest_KioskId_ZeroOrNegativeIds(int invalidId)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => kiosk.KioskId = invalidId);
        }

        [TestMethod]
        [DataRow("Sumska 1")]
        [DataRow("Nauky Ave, 14, Kharkiv")]
        public void CoffeeKioskTest_Address_ValidStrings(string validAddress)
        {
            kiosk.Address = validAddress;
            string actualAddress = kiosk.Address;

            Assert.AreEqual(validAddress, actualAddress);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("     ")]
        [DataRow("St 1")]
        [DataRow("12345")]
        public void CoffeeKioskTest_Address_InvalidOrTooShortStrings(string invalidAddress)
        {
            Assert.Throws<ArgumentException>(() => kiosk.Address = invalidAddress);
        }

        [TestMethod]
        public void CoffeeKioskTest_TurnOn_ValidConfiguration()
        {
            stock.RefillStock("CoffeeBeans", 200);
            kiosk.KioskId = 1;
            kiosk.Address = "Sumska St, 25";
            kiosk.Stock = stock;
            kiosk.Status = KioskStatus.Offline;

            kiosk.TurnOn();

            Assert.AreEqual(KioskStatus.Active, kiosk.Status);
        }

        [TestMethod]
        public void CoffeeKioskTest_TurnOn_NullStockEmptyStockOrMaintenanceStatus()
        {
            kiosk.Address = "Sumska St, 25";
            kiosk.Stock = null;
            Assert.Throws<InvalidOperationException>(() => kiosk.TurnOn());

            kiosk.Stock = stock;
            kiosk.Status = KioskStatus.Manintenance;
            Assert.Throws<InvalidOperationException>(() => kiosk.TurnOn());
        }

        [TestMethod]
        public void CoffeeKioskTest_ProcessOrder_ValidPaidOrderDeductsStockAndCompletesOrder()
        {
            stock.RefillStock("CoffeeBeans", 100);
            stock.RefillStock("Water", 500);
            kiosk.KioskId = 1;
            kiosk.Address = "Sumska St, 25";
            kiosk.Stock = stock;
            kiosk.Status = KioskStatus.Active;

            Beverage espresso = new Espresso("Espresso", 2.50m, 50);
            order.OrderId = "ORD-101";
            order.AddItem(espresso);
            order.Status = OrderStatus.Paid;

            kiosk.ProcessOrder(order);

            Assert.AreEqual(OrderStatus.Completed, order.Status);
            Assert.AreEqual(82, kiosk.Stock.IngredientsMap["CoffeeBeans"]);
            Assert.AreEqual(450, kiosk.Stock.IngredientsMap["Water"]);
        }

        [TestMethod]
        public void CoffeeKioskTest_ProcessOrder_InsufficientIngredientsSetsOutOfIngredients()
        {
            stock.RefillStock("CoffeeBeans", 10);
            kiosk.KioskId = 1;
            kiosk.Address = "Sumska St, 25";
            kiosk.Stock = stock;
            kiosk.Status = KioskStatus.Active;

            Beverage espresso = new Espresso("Espresso", 2.50m, 50);
            order.OrderId = "ORD-102";
            order.AddItem(espresso);
            order.Status = OrderStatus.Paid;

            Assert.Throws<InvalidOperationException>(() => kiosk.ProcessOrder(order));

            Assert.AreEqual(KioskStatus.OutOfIngredients, kiosk.Status);
            Assert.AreNotEqual(OrderStatus.Completed, order.Status);
        }

        [TestMethod]
        public void CoffeeKioskTest_ProcessOrder_NullOrEmptyOrder()
        {
            stock.RefillStock("CoffeeBeans", 100);
            kiosk.Stock = stock;
            kiosk.Status = KioskStatus.Active;

            Assert.Throws<ArgumentNullException>(() => kiosk.ProcessOrder(null));
            Assert.Throws<InvalidOperationException>(() => kiosk.ProcessOrder(order));
        }

        [TestMethod]
        [DataRow(OrderStatus.Waiting)]
        [DataRow(OrderStatus.Completed)]
        [DataRow(OrderStatus.Canceled)]
        public void CoffeeKioskTest_ProcessOrder_UnpaidOrClosedOrderStatuses(OrderStatus invalidOrderStatus)
        {
            stock.RefillStock("CoffeeBeans", 100);
            kiosk.Stock = stock;
            kiosk.Status = KioskStatus.Active;

            Beverage espresso = new Espresso("Espresso", 2.50m, 50);
            order.OrderId = "ORD-103";
            order.AddItem(espresso);
            order.Status = invalidOrderStatus;

            Assert.Throws<InvalidOperationException>(() => kiosk.ProcessOrder(order));
        }

        [TestMethod]
        [DataRow(KioskStatus.Offline)]
        [DataRow(KioskStatus.Manintenance)]
        [DataRow(KioskStatus.OutOfIngredients)]
        public void CoffeeKioskTest_ProcessOrder_InactiveKioskStatuses(KioskStatus inactiveStatus)
        {
            stock.RefillStock("CoffeeBeans", 100);
            kiosk.Stock = stock;
            kiosk.Status = inactiveStatus;

            Beverage espresso = new Espresso("Espresso", 2.50m, 50);
            order.OrderId = "ORD-104";
            order.AddItem(espresso);
            order.Status = OrderStatus.Paid;

            Assert.Throws<InvalidOperationException>(() => kiosk.ProcessOrder(order));
        }
    }
}
