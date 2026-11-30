using Project_partC.Interfaces;

namespace Project_partC.Classes
{
    public abstract class Beverage :  IRecipePreparable, ICloneable, IComparable<Beverage>
    {
        private string name;
        private decimal price;
        private int volumeMl;        
        private Dictionary<string, int> recipe;

        protected Beverage(string name, decimal price, int volumeMl)
        {
            Name = name;
            Price = price;
            VolumeMl = volumeMl;
        }
       
        public string Name
        {
            get => name;
            set 
            { 
                if(string.IsNullOrEmpty(value) || value.Trim().Length < 3 || !value.Any(char.IsLetter))
                    throw new ArgumentException("Name must be at least 3 characters long and contain letters."); 
                name = value; 
            }
        }
        public decimal Price
        {
            get => price;
            set 
            { 
                if(value <= 0m || value > 200m)
                    throw new ArgumentOutOfRangeException(nameof(value), "Price must be a positive value not exceeding 200."); 
                price = value; 
            }
        }
        public int VolumeMl
        {
            get => volumeMl;
            set
            {
                if (!AllowedVolumes.Contains(value))
                    throw new ArgumentOutOfRangeException(nameof(value),
                        $"{GetType().Name} volume must be {string.Join(" or ", AllowedVolumes)} ml.");
                volumeMl = value;
                recipe = null; 
            }
        }

        public Dictionary<string, int> Recipe => recipe ??= BuildRecipe();

        public abstract string Category { get; }
        protected abstract int[] AllowedVolumes { get; }
        protected abstract int BasePreparationTimeSec { get; }
        protected abstract string BaseIngredient { get; } 
        protected abstract int BaseIngredientAmount { get; }
        protected abstract int WaterMl { get; }
        protected abstract int MilkMl { get; }

        private Dictionary<string, int> BuildRecipe()
        {
            var n = new Dictionary<string, int> { { BaseIngredient, BaseIngredientAmount * Portion} };
            if (WaterMl > 0) n["Water"] = WaterMl * Portion;
            if (MilkMl > 0) n["Milk"] = MilkMl * Portion;
            return n;
        }

        private int Portion => VolumeMl / AllowedVolumes[0];

        public void Prepare()
        {
            if(Recipe == null || Recipe.Count == 0)
                throw new InvalidOperationException("Recipe is not defined.");
            foreach (var item in Recipe)
            {
                if (string.IsNullOrWhiteSpace(item.Key)||item.Value <= 0)
                    throw new ArgumentException("Recipe contains invalid ingredient or quantity.");
            }
        }
        public virtual int GetPreparationTimeSec() => BasePreparationTimeSec + VolumeMl / 50 * 2;

        public object Clone()
        {
                var copy = (Beverage)MemberwiseClone();
                copy.recipe = null;
                return copy;
        }

        public int CompareTo(Beverage other)
        {
            if (other == null) return 1;
            return this.Price.CompareTo(other.Price);
        }

        public virtual string GetDescription()
        {
            return $"[{Category}] {GetType().Name}: {Name}, Price: {Price:C}, Volume: {VolumeMl}ml, " +
                   $"Preparation Time: {GetPreparationTimeSec()} sec";
        }
    }
}
