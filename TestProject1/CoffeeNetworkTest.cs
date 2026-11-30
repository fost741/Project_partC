using Project_partC.Classes;
using Project_partC.Enums;
using System;

namespace TestProject1
{
    [TestClass]
    public sealed class CoffeeNetworkTest
    {
        private CoffeeNetwork network;

        [TestInitialize]
        public void TestInitialize()
        {
            network = new CoffeeNetwork();
        }

        [TestMethod]
        [DataRow("CupCafe")]
        [DataRow("Coffee Place")]
        public void CoffeeNetworkTest_NetworkName_ValidStrings(string validNetworkName)
        {
            network.NetworkName = validNetworkName;
            string actualNetworkName = network.NetworkName;

            Assert.AreEqual(validNetworkName, actualNetworkName);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("AB")]
        [DataRow("123")]
        public void CoffeeNetworkTest_NetworkName_InvalidOrTooShortStrings(string invalidNetworkName)
        {
            Assert.Throws<ArgumentException>(() => network.NetworkName = invalidNetworkName);
        }

        [TestMethod]
        public void CoffeeNetworkTest_AddKiosk_ValidKiosks()
        {
            CoffeeKiosk kiosk1 = new CoffeeKiosk { KioskId = 1, Address = "Nauky Ave, 14" };
            CoffeeKiosk kiosk2 = new CoffeeKiosk { KioskId = 2, Address = "Sumska St, 25" };

            network.AddKiosk(kiosk1);
            network.AddKiosk(kiosk2);

            Assert.AreEqual(2, network.Kiosks.Count);
            Assert.AreSame(kiosk1, network.Kiosks[0]);
            Assert.AreSame(kiosk2, network.Kiosks[1]);
        }

        [TestMethod]
        public void CoffeeNetworkTest_AddKiosk_NullUninitializedOrDuplicateKiosk()
        {
            Assert.Throws<ArgumentNullException>(() => network.AddKiosk(null));

            CoffeeKiosk uninitializedKiosk = new CoffeeKiosk();
            Assert.Throws<InvalidOperationException>(() => network.AddKiosk(uninitializedKiosk));

            CoffeeKiosk firstKiosk = new CoffeeKiosk { KioskId = 1, Address = "Nauky Ave, 14" };
            CoffeeKiosk duplicateKiosk = new CoffeeKiosk { KioskId = 1, Address = "Pushkinska St, 10" };

            network.AddKiosk(firstKiosk);
            Assert.Throws<InvalidOperationException>(() => network.AddKiosk(duplicateKiosk));
        }

        [TestMethod]
        public void CoffeeNetworkTest_GetTotalRevenue_EmptyNetworkOrNoCompletedOrders()
        {
            decimal initialRevenue = network.GetTotalDailyRevenue();

            Assert.AreEqual(0m, initialRevenue);
        }

        [TestMethod]
        public void CoffeeNetworkTest_GetTotalRevenue_CompletedOrdersAcrossKiosks()
        {
            IngredientStock stock1 = new IngredientStock();
            stock1.RefillStock("CoffeeBeans", 500);
            stock1.RefillStock("Water", 1000);
            CoffeeKiosk kiosk1 = new CoffeeKiosk { KioskId = 1, Address = "Location 1", Stock = stock1 };
            kiosk1.TurnOn();

            IngredientStock stock2 = new IngredientStock();
            stock2.RefillStock("CoffeeBeans", 500);
            stock2.RefillStock("Milk", 1000);
            stock2.RefillStock("Water", 1000);
            CoffeeKiosk kiosk2 = new CoffeeKiosk { KioskId = 2, Address = "Location 2", Stock = stock2 };
            kiosk2.TurnOn();

            Beverage americano = new Americano("Americano", 3.0m, 250);
            Beverage cappuccino = new Cappuccino("Cappuccino", 4.0m, 250);

            Order order1 = new Order { OrderId = "ORD-1", Status = OrderStatus.Paid };
            order1.AddItem(americano);
            kiosk1.ProcessOrder(order1);

            Order order2 = new Order { OrderId = "ORD-2", Status = OrderStatus.Paid };
            order2.AddItem(cappuccino);
            order2.AddItem(americano);
            kiosk2.ProcessOrder(order2);

            network.AddKiosk(kiosk1);
            network.AddKiosk(kiosk2);

            decimal totalRevenue = network.GetTotalDailyRevenue();

            Assert.AreEqual(10.0m, totalRevenue);
        }
    }
}
