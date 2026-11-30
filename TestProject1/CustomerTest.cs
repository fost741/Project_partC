using Project_partC.Classes;
using System;

namespace TestProject1
{
    [TestClass]
    public sealed class CustomerTest
    {
        private Customer customer;

        [TestInitialize]
        public void TestInitialize()
        {
            customer = new Customer();
        }

        [TestMethod]
        [DataRow("CUST-01")]
        [DataRow("CUST-1001")]
        public void CustomerTest_CustomerId_Valid(string validId)
        {
            customer.CustomerId = validId;
            string customerId = customer.CustomerId;
            Assert.AreEqual(validId, customerId);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow("1")]
        [DataRow("CUST 01")]
        public void CustomerTest_CustomerId_NullOrEmpty_WrongType(string invalidId)
        {
            Assert.Throws<ArgumentException>(() => customer.CustomerId = invalidId);
        }

        [TestMethod]
        [DataRow("John Doe")]
        [DataRow("John")]
        public void CustomerTest_FullName_Valid(string validName)
        {
            customer.FullName = validName;
            string fullName = customer.FullName;
            Assert.AreEqual(validName, fullName);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow("J")]
        [DataRow("John123")]
        [DataRow("John123@")]
        public void CustomerTest_FullName_NullOrEmpty_WrongType(string invalidName)
        {
            Assert.Throws<ArgumentException>(() => customer.FullName = invalidName);
        }

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(0.01)]
        [DataRow(100.0)]
        public void CustomerTest_BonusBalance_Valid(double balance)
        {
            customer.BonusBalance = (decimal)balance;
            decimal bonusBalance = customer.BonusBalance;
            Assert.AreEqual((decimal)balance, bonusBalance);
        }

        [TestMethod]
        [DataRow(-0.01)]
        [DataRow(-100.0)]
        public void CustomerTest_BonusBalance_Negative(double invalidBalance)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => customer.BonusBalance = (decimal)invalidBalance);
        }

        [TestMethod]
        [DataRow(0.0, 5.0, 5.0)]
        [DataRow(5.0, 2.0, 7.0)]
        public void CustomerTest_AddBonuses_Valid(double initialBalance, double bonusesToAdd, double expectedBalance)
        {
            customer.BonusBalance = (decimal)initialBalance;
            customer.AddBonuses((decimal)bonusesToAdd);

            Assert.AreEqual((decimal)expectedBalance, customer.BonusBalance);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-0.01)]
        [DataRow(-5.0)]
        public void CustomerTest_AddBonuses_0_Negative(double invalidBonuses)
        {
            customer.BonusBalance = 5.0m;
            Assert.Throws<ArgumentOutOfRangeException>(() => customer.AddBonuses((decimal)invalidBonuses));
        }

        [TestMethod]
        [DataRow(10.0, 5.0, 5.0)]
        [DataRow(5.0, 5.0, 0.0)]
        public void CustomerTest_SpendBonuses_Valid(double initialBalance, double bonusesToSpend, double expectedBalance)
        {
            customer.BonusBalance = (decimal)initialBalance;
            customer.SpendBonuses((decimal)bonusesToSpend);
            Assert.AreEqual((decimal)expectedBalance, customer.BonusBalance);
        }

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-0.01)]
        [DataRow(-5.0)]
        public void CustomerTest_SpendBonuses_0_Negative(double invalidBonuses)
        {
            customer.BonusBalance = 5.0m;
            Assert.Throws<ArgumentOutOfRangeException>(() => customer.SpendBonuses((decimal)invalidBonuses));
        }

        [TestMethod]
        [DataRow(5.0, 5.01)]
        [DataRow(0.0, 5.0)]
        [DataRow(5.0, 10.0)]
        public void CustomerTest_SpendBonuses_InsufficientBalance(double initialBalance, double bonusesToSpend)
        {
            customer.BonusBalance = (decimal)initialBalance;
            Assert.Throws<InvalidOperationException>(() => customer.SpendBonuses((decimal)bonusesToSpend));
        }
    }
}
