namespace Project_partC.Classes
{
    public class Matcha : Beverage
    {
        public Matcha(string name, decimal price, int volumeMl) : base(name, price, volumeMl) { }

        public override string Category => "Tea";
        protected override int[] AllowedVolumes => new[] { 250, 500 };
        protected override int BasePreparationTimeSec => 30;
        protected override string BaseIngredient => "Matcha";
        protected override int BaseIngredientAmount => 10;
        protected override int WaterMl => 0;
        protected override int MilkMl => 200;
        public override int GetPreparationTimeSec() => base.GetPreparationTimeSec() + 12;
    }
}
