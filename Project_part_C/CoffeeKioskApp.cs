using Project_partC.Classes;
using Project_partC.Enums;
using Project_partC.Interfaces;
using System.Linq.Expressions;

namespace Project_partC
{
    internal class CoffeeKioskApp
    {
        private static Action<string> Notify = message => Console.WriteLine($"[Notification Event] {message}");

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string mainMenu = "\n------MENU------\n" +
                  "1. Add new Network\n" +
                  "2. Add new Kiosk to Network\n" +
                  "3. Act with Kiosk (Turn On / Refill Stock)\n" +
                  "4. Customer & Bonuses Menu\n" +
                  "5. Order & Payment Menu\n" +
                  "6. Process Order at Kiosk (Prepare / GetPrepTime / ProcessOrder)\n" +
                  "7. Beverages & Interfaces Menu\n" +
                  "8. Show Daily Revenue (Kiosk / Network)\n" +
                  "0. Exit\n" +
                  "Choose an option: ";

            string orderMenu = "\n---ORDER & PAYMENT---\n" +
                               "1. Add Beverage to Order\n" +
                               "2. Process Payment\n" +
                               "3. Refund Transaction\n" +
                               "4. Show Order Description\n" +
                               "0. Back\n" +
                               "Choose an option: ";

            string customerMenu = "\n---CUSTOMER & BONUSES---\n" +
                                  "1. Create Customer\n" +
                                  "2. Add Bonuses\n" +
                                  "3. Spend Bonuses\n" +
                                  "4. Show Customer Description\n" +
                                  "0. Back\n" +
                                  "Choose an option: ";

            string beverageMenu = "\n---BEVERAGES & INTERFACES---\n" +
                                  "1. Create Beverage\n" +
                                  "2. Prepare & Get Prep Time\n" +
                                  "3. Clone Beverage\n" +
                                  "4. Sort Beverages by Price\n" +
                                  "5. Show Beverage Description\n" +
                                  "6. Filter Beverages\n"+
                                  "0. Back\n" +
                                  "Choose an option: ";

            List<CoffeeNetwork> networks = new List<CoffeeNetwork>();
            List<Customer> customers = new List<Customer>();
            List<Beverage> beverages = DefaultBeverages();
            List<Order> orders = new List<Order>();

            while (true)
            {
                int choice = Menu(mainMenu, 0, 8);

                try
                {
                    switch (choice)
                    {
                        case 1:
                            CoffeeNetwork newNetwork = CreateNew("Network", () =>
                            {
                                Console.Write("Network name (>=5 characters): ");
                                string name = Console.ReadLine()?.Trim() ?? "";
                                if (name.Length < 5)
                                    throw new ArgumentException("Network name must have at least 5 characters.");
                                foreach (CoffeeNetwork exist in networks)
                                    if (string.Equals(exist.NetworkName, name, StringComparison.OrdinalIgnoreCase))
                                        throw new ArgumentException($"A network named '{name}' already exists.");
                                return new CoffeeNetwork { NetworkName = name };
                            });
                            networks.Add(newNetwork);
                            Console.WriteLine($"Added network: {newNetwork.NetworkName}");
                            break;
                        case 2:
                            if (networks.Count == 0)
                            {
                                Console.WriteLine("No networks available. Create a network first (option 1).");
                                break;
                            }
                            CoffeeNetwork targetNetwork = SelectItem("Network", networks, n => $"{n.NetworkName} (kiosks: {n.Kiosks.Count})");
                            CoffeeKiosk kiosk = CreateNew("Kiosk info", () =>
                            {
                                int id = Menu("Kiosk ID (>0): ", 1, int.MaxValue);

                                string address = ReadString(
                                    "Address (>=5 characters, must contain a digit): ",
                                    a => a.Length >= 5 && a.Any(char.IsDigit) && a.Any(char.IsLetter),
                                    "Address must be at least 5 characters long and contain both letters and a number (e.g. 'Nauky Ave 5').");

                                CoffeeKiosk newKiosk = new CoffeeKiosk
                                {
                                    KioskId = id,
                                    Address = address,
                                    Stock = new IngredientStock()
                                };

                                newKiosk.OrderCompleted += (k, o) => Notify($"Kiosk #{k.KioskId} completed order '{o.OrderId}' with total {o.TotalPrice:C}. Status: {o.Status}");
                                newKiosk.KioskOutOfIngredients += (k, orderId) => Notify($"Kiosk #{k.KioskId} is out of ingredients for order '{orderId}'.");

                                targetNetwork.AddKiosk(newKiosk);
                                return newKiosk;
                            });

                            Console.WriteLine($"Added kiosk to {targetNetwork.NetworkName} network: {kiosk.GetDescription()}");
                            break;
                        case 3:
                            RunKioskActions(networks);
                            break;
                        case 4:
                            RunCustomerMenu(customerMenu, customers);
                            break;
                        case 5:
                            RunOrderMenu(orderMenu, beverages, orders, customers);
                            break;
                        case 6:
                            Console.WriteLine(ProcessOrderAtKiosk(networks, orders));
                            break;

                        case 7:
                            RunBeverageMenu(beverageMenu, beverages);
                            break;

                        case 8:
                            decimal totalNetworkRevenue = 0m;
                            foreach (CoffeeNetwork netItem in networks)
                            {
                                if (netItem != null)
                                {
                                    decimal netRevenue = netItem.GetTotalDailyRevenue();
                                    totalNetworkRevenue += netRevenue;
                                    Console.WriteLine($"Network '{netItem.NetworkName}' Daily Revenue: {netRevenue:C}");

                                    foreach (CoffeeKiosk kItem in netItem.Kiosks)
                                    {
                                        if (kItem != null)
                                        {
                                            Console.WriteLine($"  - {kItem.GetDescription()} | Revenue: {kItem.GetDailyRevenue():C}");
                                        }
                                    }
                                }
                            }
                            Console.WriteLine($"Total Revenue Across All Networks: {totalNetworkRevenue:C}");
                            break;
                        case 0: return;
                        default: Console.WriteLine("Invalid option."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }

        static int Menu(string message, int min, int max)
        {
            int a;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out a) && a >= min && a <= max) return a;
                Console.WriteLine($"Invalid input. Enter number from {min} to {max} ");
            }
        }

        static List<Beverage> DefaultBeverages()
        {
            return new List<Beverage>
            {
                new Espresso("Espresso", 2.50m, 50),
                new Americano("Americano", 4.00m, 250),
                new Cappuccino("Cappuccino", 4.50m, 250),
                new Latte("Latte", 5.00m, 250),
                new Matcha("Matcha", 5.50m, 250)
            };
        }

        static string ReadString(string prompt, Func<string, bool> isValid, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.Length == 0)
                    Console.WriteLine("Input cannot be empty. Please try again.");
                else if (!isValid(input))
                    Console.WriteLine($"{errorMessage} Please try again.");
                else return input;
            }
        }

        static decimal ReadDecimal(string text, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.Length == 0)
                    Console.WriteLine("Input cannot be empty. Please try again.");
                else if (!decimal.TryParse(input.Replace(',', '.'), System.Globalization.NumberStyles.Number,
                             System.Globalization.CultureInfo.InvariantCulture, out decimal d))
                    Console.WriteLine($"'{input}' is not a valid number. Please try again.");
                else if (d < min || d > max)
                    Console.WriteLine($"{d} is out of range. Enter a value from {min} to {max}. Please try again.");
                else return d;
            }
        }

        static T CreateNew<T>(string title, Func<T> toCreate)
        {

            while (true)
            {
                try
                {
                    return toCreate();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message} Please try again.");

                }
            }
        }

        static T AddItem<T>(List<T> list, Func<T> itemCreate)
        {
            T item = itemCreate();
            list.Add(item);
            return item;
        }

        static T SelectItem<T>(string item, List<T> list, Func<T, string> displayText)
        {
            if (list == null || list.Count == 0)
                throw new InvalidOperationException($"No {item} available. Create one first");
            Console.WriteLine($"\nAvailable {item}\n");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"#{i + 1}. {displayText(list[i])}");
            }
            int choice = Menu("Choose number: ", 1, list.Count);
            return list[choice - 1];
        }

        static void RunBeverageMenu(string beverageMenu, List<Beverage> beverages)
        {
            bool stay = true;
            while (stay)
            {
                int choice = Menu(beverageMenu, 0, 6);
                try
                {
                    switch (choice)
                    {
                        case 1:
                            var created = CreateBeverage(beverages);
                            Console.WriteLine($"Added beverage: {created.GetDescription()}");
                            break;

                        case 2:
                            var bevPrep = SelectItem("Beverage", beverages, b => b.GetDescription());
                            IRecipePreparable preparable = bevPrep;
                            preparable.Prepare();
                            Console.WriteLine($"Prepared '{bevPrep.Name}' in {preparable.GetPreparationTimeSec()}s.");
                            break;

                        case 3:
                            var bevClone = SelectItem("Beverage", beverages, b => b.GetDescription());
                            var cloned = (Beverage)bevClone.Clone();
                            beverages.Add(cloned);
                            Console.WriteLine($"Cloned '{bevClone.Name}' -> '{cloned.GetDescription()}'");
                            break;

                        case 4:
                            beverages.Sort();
                            Console.WriteLine("Beverages sorted by price:");
                            foreach (var b in beverages)
                                Console.WriteLine($"  - {b.GetDescription()}");
                            break;

                        case 5:
                            var bevDesc = SelectItem("Beverage", beverages, b => b.GetDescription());
                            Console.WriteLine(bevDesc.GetDescription());
                            break;
                        case 6:
                            decimal filterPrice = ReadDecimal("Enter price to filter beverages: ", 0.01m, 10000m);
                            Predicate<Beverage> inMatch = b => b!= null && b.Price <= filterPrice;
                            FilterBeverage(beverages, inMatch);
                            break;

                        case 0:
                            stay = false;
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: + {ex.Message}"); }
            }
        }

        static void FilterBeverage(List<Beverage> beverages, Predicate<Beverage> predicate)
        {
            var match = beverages.FindAll(predicate);
            if(match.Count == 0)
            {
                Console.WriteLine("No beverages found matching the criteria.");
                return;
            }
            foreach (var b in match)
                Console.WriteLine($"  - {b.GetDescription()}");
        }

        static Beverage CreateBeverage(List<Beverage> beverages)
        {
            return AddItem(beverages, () => CreateNew("Beverage", () =>
            {
                string name = ReadString("Beverage name (>=3 characters): ", v => v.Length >= 3 && v.Any(char.IsLetter),
                    "Beverage name must have at least 3 characters and contain letters.");
                decimal price = ReadDecimal("Price (>0, max 200): ", 0.01m, 200m);

                int type = Menu("Type (1-Espresso, 2-Americano, 3-Cappuccino, 4-Latte, 5-Matcha): ", 1, 5);
                                
                Console.Write("Volume Ml (Espresso: 50; other drinks: 250 or 500): ");
                if (!int.TryParse(Console.ReadLine()?.Trim(), out int volume))
                    throw new ArgumentException("Volume must be a number.");

                Beverage created = type switch
                {
                    1 => new Espresso(name, price, volume),
                    2 => new Americano(name, price, volume),
                    3 => new Cappuccino(name, price, volume),
                    4 => new Latte(name, price, volume),
                    5 => new Matcha(name, price, volume),
                    _ => throw new ArgumentException("Unknown beverage type.")
                };
                return created;
            }));
        }

        static void RunKioskActions(List<CoffeeNetwork> list)
        {
            CoffeeNetwork net = SelectItem("Network", list, n => n.NetworkName);
            CoffeeKiosk kiosk = SelectItem("Kiosk", net.Kiosks, k => k.GetDescription());

            string kioskActionsMenu = "\n---KIOSK ACTIONS---\n" +
                                      "1. Turn On Kiosk\n" +
                                      "2. Refill Ingredient Stock\n" +
                                      "3. Check Stock & Deduct Recipe\n" +
                                      "4. Show Kiosk Description\n" +
                                      "0. Back\n" +
                                      "Choose an option: ";
            bool stay = true;
            while (stay)
            {
                int choice = Menu(kioskActionsMenu, 0, 4);
                try
                {
                    switch (choice)
                    {
                        case 1:
                            kiosk.TurnOn();
                            Console.WriteLine($"Kiosk #{kiosk.KioskId} status: {kiosk.Status}");
                            break;
                        case 2:
                            if (kiosk.Stock == null) kiosk.Stock = new IngredientStock();
                            string refillName = ReadString("Ingredient to refill (>=3 characters): ", v => v.Length >= 3,
                                "Ingredient name must have at least 3 characters.");
                            int refillQty = Menu("Amount to add (1-100000): ", 1, 100000);
                            kiosk.Stock.RefillStock(refillName, refillQty);
                            Console.WriteLine($"Refilled '{refillName}'. Current stock: {kiosk.Stock.IngredientsMap[refillName]}");
                            break;
                        case 3:
                            if (kiosk.Stock == null)
                                throw new InvalidOperationException("Kiosk stock is not initialized.");
                            string checkName = ReadString("Ingredient name to check: ", v => v.Length > 0, "Ingredient name is required.");
                            int reqQty = Menu("Required amount (>0): ", 1, 100000);
                            bool deducted = kiosk.Stock.CheckAndDeduct(new Dictionary<string, int> { { checkName, reqQty } });
                            Console.WriteLine(deducted ? "Stock checked and deducted." : "Insufficient stock.");
                            break;
                        case 4:
                            Console.WriteLine(kiosk.GetDescription());
                            if (kiosk.Stock == null || kiosk.Stock.IngredientsMap.Count == 0)
                                Console.WriteLine("  Stock is empty.");
                            else
                                foreach (var st in kiosk.Stock.IngredientsMap)
                                    Console.WriteLine($"  {st.Key}: {st.Value}");
                            break;

                        case 0:
                            stay = false; break;
                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }

        static void RunCustomerMenu(string customerMenu, List<Customer> customers)
        {
            bool stay = true;
            while (stay)
            {
                int choice = Menu(customerMenu, 0, 4);
                try
                {
                    switch (choice)
                    {
                        case 1:
                            var customer = AddItem(customers, () => CreateNew("Customer", () =>
                            {
                                string fullName = ReadString("Customer Full name (>=3 characters, no digits/punctuation): ",
                                    v => v.Length >= 3 && !v.Any(c => char.IsDigit(c) || char.IsPunctuation(c)),
                                    "Full name must have at least 3 characters and contain no digits or punctuation.");
                                decimal bonuses = ReadDecimal("Initial bonus balance (>=0): ", 0m, 1000000m);
                                return new Customer { FullName = fullName, BonusBalance = bonuses };
                            }));
                            Console.WriteLine($"Added new customer [{customer.CustomerId}]: {customer.GetDescription()}");
                            break;

                        case 2:
                            var cAdd = SelectItem("Customer", customers, c => c.GetDescription());
                            decimal addAmt = ReadDecimal("Bonuses to add (>0): ", 0.01m, 1000000m);
                            cAdd.AddBonuses(addAmt);
                            Console.WriteLine($"Updated customer: {cAdd.GetDescription()}");
                            break;

                        case 3:
                            var cSpend = SelectItem("Customer", customers, c => c.GetDescription());

                            if (cSpend.BonusBalance <= 0m)
                            {
                                Console.WriteLine("This customer has no bonuses to spend.");
                                break;
                            }
                            decimal spendAmt = ReadDecimal($"Bonuses to spend (>0, balance {cSpend.BonusBalance}): ", 0.01m, cSpend.BonusBalance > 0 ? cSpend.BonusBalance : 0.01m);
                            cSpend.SpendBonuses(spendAmt);
                            Console.WriteLine($"Updated customer: {cSpend.GetDescription()}");
                            break;

                        case 4:
                            var cShow = SelectItem("Customer", customers, c => c.GetDescription());
                            Console.WriteLine(cShow.GetDescription());
                            break;

                        case 0:
                            stay = false;
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }

        static void RunOrderMenu(string orderMenu, List<Beverage> beverages, List<Order> orders, List<Customer> customers)
        {
            Order currentOrder = new Order();
            orders.Add(currentOrder);
            Console.WriteLine($"Created new order: {currentOrder.OrderId}");

            OrderPaymentHandler onPaid = (order, paymentType, amount) => Notify($"[Event] Order '{order.OrderId}' paid via {paymentType} '{amount:C}'. Status: {order.Status}");
            Action<Order, string> onRefunded = (order, transactionId) => Notify($"[Event] Order '{order.OrderId}' refunded (transaction: {transactionId}). Status: {order.Status}");

            currentOrder.OrderPaid += onPaid;
            currentOrder.OrderRefunded += onRefunded;

            Customer bonusPayer = null;

            bool stay = true;
            while (stay)
            {
                int choice = Menu(orderMenu, 0, 4);
                try
                {
                    switch (choice)
                    {
                        case 1:
                            var selected = SelectItem("Beverage", beverages, b => b.GetDescription());
                            var copy = (Beverage)selected.Clone();
                            currentOrder.AddItem(copy);
                            Console.WriteLine($"Added {copy.Name}. Total: {currentOrder.TotalPrice:C}");
                            break;

                        case 2:
                            int payChoice = Menu("Payment type (1 - Cash, 2 - Card, 3 - Bonuses): ", 1, 3);
                            PaymentType paymentType = payChoice switch
                            {
                                1 => PaymentType.Cash,
                                2 => PaymentType.Card,
                                3 => PaymentType.Bonuses,
                                _ => throw new ArgumentException("Invalid payment type.")
                            };

                            if (currentOrder.TotalPrice <= 0)
                            {
                                Console.WriteLine("Order total must be greater than 0.");
                                break;
                            }

                            Customer payer = null;
                            decimal paidAmount;
                            if (paymentType == PaymentType.Bonuses)
                            {
                                payer = SelectItem("Customer", customers, c => c.GetDescription());
                                if (payer.BonusBalance < currentOrder.TotalPrice)
                                {
                                    Console.WriteLine($"Not enough bonuses ({payer.BonusBalance}) to pay {currentOrder.TotalPrice}.");
                                    break;
                                }
                                paidAmount = currentOrder.TotalPrice;
                            }
                            else
                            {
                                paidAmount = ReadDecimal($"Enter payment amount (>= {currentOrder.TotalPrice}): ", currentOrder.TotalPrice, 1000000m);
                            }

                            IPaymentProcessor processor = currentOrder;
                            processor.ProcessPayment(paymentType, paidAmount);
                            if (payer != null)
                            {
                                payer.SpendBonuses(currentOrder.TotalPrice);
                                bonusPayer = payer;
                            }
                            Console.WriteLine($"Order {currentOrder.OrderId} paid via {paymentType}.");
                            Console.WriteLine($"Transaction ID: {currentOrder.LastTransactionId}");
                            if (currentOrder.PaidAmount > currentOrder.TotalPrice)
                                Console.WriteLine($"Change: {currentOrder.PaidAmount - currentOrder.TotalPrice:C}");
                            break;

                        case 3:
                            Console.Write("Enter transaction ID: ");
                            IPaymentProcessor refunder = currentOrder;
                            refunder.Refund(Console.ReadLine()?.Trim() ?? "");
                            if (bonusPayer != null)
                            {
                                bonusPayer.AddBonuses(currentOrder.TotalPrice);
                                Console.WriteLine($"Bonuses returned to {bonusPayer.CustomerId}.");
                                bonusPayer = null;
                            }
                            Console.WriteLine($"Refunded order '{currentOrder.OrderId}'. Status: {currentOrder.Status}");
                            break;

                        case 4:
                            Console.WriteLine(currentOrder.GetDescription());
                            break;

                        case 0:
                            currentOrder.OrderPaid -= onPaid;
                            currentOrder.OrderRefunded -= onRefunded;
                            if (currentOrder.Items.Count == 0)
                                orders.Remove(currentOrder);
                            stay = false;
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
        }

            static string ProcessOrderAtKiosk(List<CoffeeNetwork> networks, List<Order> orders)
        {
            var net = SelectItem("Network", networks, n => n.NetworkName);
            var kiosk = SelectItem("Kiosk", net.Kiosks, k => k.GetDescription());
            var order = SelectItem("Order", orders, o => o.GetDescription());

            if (order.Status != OrderStatus.Paid)
                return $"Order '{order.OrderId}' cannot be processed (current status: {order.Status}).";

            int totalPrepSec = 0;
            foreach (var item in order.Items)
            {
                IRecipePreparable preparable = item;
                preparable.Prepare();
                totalPrepSec += preparable.GetPreparationTimeSec();
            }

            kiosk.ProcessOrder(order);
            return $"Processed order '{order.OrderId}' ({totalPrepSec}s prep). Status: {order.Status}";
        }
    }
}