namespace Project_partC.Classes
{
    public class Latte : Beverage
    {
        public Latte(string name, decimal price, int volumeMl) : base(name, price, volumeMl) { }

        public override string Category => "Coffee";
        protected override int[] AllowedVolumes => new[] { 250, 500 };
        protected override int BasePreparationTimeSec => 50;
        protected override string BaseIngredient => "CoffeeBeans";
        protected override int BaseIngredientAmount => 18;
        protected override int WaterMl => 0;
        protected override int MilkMl => 200;

        public override int GetPreparationTimeSec() => base.GetPreparationTimeSec() + 15;
    }
}
