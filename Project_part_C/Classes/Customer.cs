    namespace Project_partC.Classes
{
    public class Customer 
    {
        private static int nextCustomer = 1;
        private string id;
        private string fullName;
        private decimal bonuses;

        public Customer() => CustomerId = $"CUST-{nextCustomer++:D3}";
       
        public string CustomerId
        {
            get => id;
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length < 3 || value.Contains(" "))
                    throw new ArgumentException("Invalid customer ID (must have at least 3 characters and not contain spaces)");
                id = value;
            }
        }
        public string FullName
        {
            get => fullName;
            set 
            { 
                if (string.IsNullOrEmpty(value) || value.Length < 3)
                    throw new ArgumentException("Invalid full name");
                foreach (char c in value)
                {
                    if (char.IsDigit(c) ||char.IsPunctuation(c))
                    {
                        throw new ArgumentException("Invalid full name (must not contain digits or punctuation)");
                    }
                }
                fullName = value.Trim();
            }
        }
        public decimal BonusBalance
        {
            get => bonuses;
            set 
            { 
                if (value < 0m)
                    throw new ArgumentOutOfRangeException(nameof(value), "Invalid bonus balance (must be a non-negative value)");
                bonuses = value;
            }
        }

        public void AddBonuses(decimal amount)
        {
            if(amount <= 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to add must be a positive value.");
            bonuses += amount;
        }
        public void SpendBonuses(decimal amount)
        {
            if (amount <= 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to spend must be a positive value.");
            if (amount > bonuses)
                throw new InvalidOperationException("Amount to spend must not exceed the bonus balance.");
            bonuses -= amount;
        }
        public string GetDescription()
        {
            return $"CustomerId: {CustomerId}, FullName: {FullName}, BonusBalance: {BonusBalance}";
        }
    }
}
