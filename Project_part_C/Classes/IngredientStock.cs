namespace Project_partC.Classes
{
    public class IngredientStock
    {
        public Dictionary<string, int> IngredientsMap { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public bool CheckAndDeduct(Dictionary<string, int> required)
        {
            if (required == null)
                throw new ArgumentNullException(nameof(required), "Required ingredients cannot be null.");
            if (required.Count == 0)
                throw new ArgumentException("Required ingredients cannot be empty.");

            var needed = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in required)
            {
                if(string.IsNullOrWhiteSpace(item.Key))
                    throw new ArgumentException("Invalid ingredient name Cannot be empty.");
                if (item.Value <= 0)
                    throw new ArgumentException("Required ingredient amount must be positive.");
                needed[item.Key] = needed.GetValueOrDefault(item.Key) + item.Value;
            }

            foreach (var item in needed)
            {
                if (!IngredientsMap.ContainsKey(item.Key) || IngredientsMap[item.Key] < item.Value)
                    return false;
            }
            foreach (var item in needed)
            {
                IngredientsMap[item.Key] -= item.Value;
            }
            return true;
        }

        public void RefillStock(string item, int amount)
        {
            if(string.IsNullOrEmpty(item) || item.Trim().Length < 3)
                throw new ArgumentException("Item name cannot be null or empty and must have at least 3 characters.");
            if(amount <= 0 || amount > 100000)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be a non-negative value not exceeding 100,000.");
            if(IngredientsMap.ContainsKey(item))
            {
                IngredientsMap[item] += amount;
            }
            else
            {
                IngredientsMap[item] = amount;
            }
        }
    }
}
