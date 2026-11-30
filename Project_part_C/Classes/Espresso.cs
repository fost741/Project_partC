namespace Project_partC.Classes
{
    public class Espresso : Beverage

    {
        public Espresso(string name, decimal price, int voluemMl) : base(name, price, voluemMl) { }

        public override string Category => "Coffee";
        protected override int[] AllowedVolumes => new[] { 50 };
        protected override int BasePreparationTimeSec => 30;
        protected override string BaseIngredient => "CoffeeBeans";
        protected override int BaseIngredientAmount => 18;
        protected override int WaterMl => 50;
        protected override int MilkMl => 0;
    }
}
