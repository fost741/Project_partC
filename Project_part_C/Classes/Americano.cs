using System;
using System.Collections.Generic;
using System.Text;

namespace Project_partC.Classes
{
    public class Americano : Beverage
    {
        public Americano(string name, decimal price, int volumeMl) : base(name, price, volumeMl) { }

        public override string Category => "Coffee";
        protected override int[] AllowedVolumes => new[] { 250, 500 };
        protected override int BasePreparationTimeSec => 35;
        protected override string BaseIngredient => "CoffeeBeans";
        protected override int BaseIngredientAmount => 18;
        protected override int WaterMl => 200;
        protected override int MilkMl => 0;
    }
}
