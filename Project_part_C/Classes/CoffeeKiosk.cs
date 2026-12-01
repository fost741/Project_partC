using Project_partC.Enums;
using Project_partC.Interfaces;


namespace Project_partC.Classes
{
    public class CoffeeKiosk 
    {
        private int kioskId;
        private string address;

        public event Action<CoffeeKiosk, Order> OrderCompleted; //events
        public event Action<CoffeeKiosk, string> KioskOutOfIngredients;

        public int KioskId
        {
            get => kioskId;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Invalid kiosk ID. It must be a positive integer.");
                kioskId = value;
            }
        }
        public string Address
        {
            get => address;
            set
            {
                if (string.IsNullOrEmpty(value) || value.Trim().Length < 5 || !value.Any(char.IsDigit) || !value.Any(char.IsLetter))
                    throw new ArgumentException("Invalid address. It must be at least 5 characters long and contain both letters and a number.");
                address = value;
            }
        }
        public IngredientStock Stock { get; set; }
        public List<Order> CompletedOrders { get; } = new List<Order>();
        public KioskStatus Status { get; set; } = KioskStatus.Offline;

        public void TurnOn()
        {
            if(Stock == null)
                throw new InvalidOperationException("Cannot turn on the kiosk without a initialized stock.");
            if(Status == KioskStatus.Manintenance)
                throw new InvalidOperationException("Cannot turn on the kiosk in maintenance mode.");
            if(Status == KioskStatus.Active)
                throw new InvalidOperationException("Kiosk is already active.");
            if (Stock.IngredientsMap.Count == 0 || Stock.IngredientsMap.Values.All(v => v <= 0))
                throw new InvalidOperationException("Cannot turn on the kiosk: stock is empty. Refill ingredients first.");
            Status = KioskStatus.Active;
        }

        public void ProcessOrder(Order order)
        {
            if (Status != KioskStatus.Active)
                throw new InvalidOperationException("Cannot process the order while kiosk is not active.");
            if (order == null)
                throw new ArgumentNullException(nameof(order), "Cannot process operation. Order is empty.");
            if (Stock == null)
                throw new InvalidOperationException("Kiosk stock is not initialized.");
            if (order.Items == null || order.Items.Count == 0)
                throw new InvalidOperationException("Order contains no items.");
            if (order.Status != OrderStatus.Paid)
                throw new InvalidOperationException("Cannot process order that is not paid.");

            foreach (IRecipePreparable item in order.Items)
                item.Prepare();

            var total = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var beverage in order.Items)
            {
                if (beverage.Recipe == null) continue;
                foreach (var ing in beverage.Recipe)
                    total[ing.Key] = total.GetValueOrDefault(ing.Key) + ing.Value;
            }
            if (total.Count > 0 && !Stock.CheckAndDeduct(total))
            {
                Status = KioskStatus.OutOfIngredients;
                KioskOutOfIngredients?.Invoke(this, order.OrderId);
                throw new InvalidOperationException("Not enough ingredients to process the order.");
            }
            order.CompleteOrder();
            CompletedOrders.Add(order);
            OrderCompleted?.Invoke(this, order);
        }
        public decimal GetDailyRevenue()
        {
            decimal revenue = 0m;
            foreach (var order in CompletedOrders)
            {
                if (order != null && order.Status == OrderStatus.Completed)
                {
                    revenue += order.TotalPrice;
                }
            }
            return revenue;
        }
        public string GetDescription()
        {
            return $"KioskID: #{KioskId}, Adress: {address}, Status: {Status}";
        }
    }
}
