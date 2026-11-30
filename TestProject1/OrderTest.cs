using Project_partC.Classes;
using Project_partC.Enums;
using System;

namespace TestProject1
{
    [TestClass]
    public sealed class OrderTest
    {
        private Order order;

        [TestInitialize]
        public void TestInitialize()
        {
            order = new Order();
        }

        [TestMethod]
        public void OrderTest_OrderID_Valid()
        {
            order.OrderId = "ORD-001";
            string orderId = order.OrderId;
            Assert.AreEqual("ORD-001", orderId);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow("001 ")]
        public void OrderTest_OrderID_NullOrEmpty_WrongType(string invalidOrderId)
        {
            Assert.Throws<ArgumentException>(() => order.OrderId = invalidOrderId);
        }

        [TestMethod]
        [DataRow(10.50)]
        public void OrderTest_TotalPrice_Valid(double totalPrice)
        {
            order.TotalPrice = (decimal)totalPrice;
            Assert.AreEqual((decimal)totalPrice, order.TotalPrice);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow(-0.01)]
        [DataRow(-50.0)]
        public void OrderTest_TotalPrice_Null_NegativeValues(double? invalidPrice)
        {
            if (!invalidPrice.HasValue)
                return;

            Assert.Throws<ArgumentOutOfRangeException>(() => order.TotalPrice = (decimal)invalidPrice.Value);
        }

        [TestMethod]
        public void OrderTest_AddItem_ValidBeveragesTotalPrice()
        {
            Beverage latte = new Latte("Latte", 5.50m, 250);
            Beverage espresso = new Espresso("Espresso", 2.50m, 50);

            order.AddItem(latte);
            order.AddItem(espresso);

            Assert.AreEqual(2, order.Items.Count);
            Assert.AreEqual(8.00m, order.TotalPrice);
        }

        [TestMethod]
        public void OrderTest_AddItem_NullBeverage()
        {
            Assert.Throws<ArgumentNullException>(() => order.AddItem(null));
        }

        [TestMethod]
        public void OrderTest_AddItem_UninitializedOrZeroPriceBeverage()
        {
            Beverage invalidBeverage = new Americano("Tea", 0m, 250);
            Assert.Throws<InvalidOperationException>(() => order.AddItem(invalidBeverage));
        }

        [TestMethod]
        [DataRow(OrderStatus.Paid)]
        [DataRow(OrderStatus.Ready)]
        public void OrderTest_CompleteOrder_ValidStatusesWithItems(OrderStatus validInitialStatus)
        {
            Beverage latte = new Latte("Latte", 5.50m, 250);
            order.AddItem(latte);
            order.Status = validInitialStatus;

            order.CompleteOrder();

            Assert.AreEqual(OrderStatus.Completed, order.Status);
        }

        [TestMethod]
        public void OrderTest_CompleteOrder_EmptyItemsList()
        {
            order.Status = OrderStatus.Paid;
            Assert.Throws<InvalidOperationException>(() => order.CompleteOrder());
        }

        [TestMethod]
        [DataRow(OrderStatus.Waiting)]
        [DataRow(OrderStatus.Completed)]
        [DataRow(OrderStatus.Canceled)]
        public void OrderTest_CompleteOrder_InvalidOrderStatuses(OrderStatus invalidStatus)
        {
            Beverage latte = new Latte("Latte", 5.50m, 250);
            order.AddItem(latte);
            order.Status = invalidStatus;

            Assert.Throws<InvalidOperationException>(() => order.CompleteOrder());
        }
    }
}

