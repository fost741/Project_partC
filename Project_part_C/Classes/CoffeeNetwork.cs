using Project_partC.Enums;
using System.Collections.Generic;

namespace Project_partC.Classes
{
    public class CoffeeNetwork
    {
        private string name;

        public string NetworkName
        {
            get => name;
            set
            {
                if (string.IsNullOrEmpty(value) || value.Trim().Length < 5)
                    throw new ArgumentException("Network name must have at least 5 characters.");
                name = value;
            }
        }
        public List<CoffeeKiosk> Kiosks { get; set; } = new List<CoffeeKiosk>();

        public void AddKiosk(CoffeeKiosk kiosk)
        {
            if (kiosk == null)
                throw new ArgumentNullException(nameof(kiosk));
            if (kiosk.KioskId <= 0 || string.IsNullOrEmpty(kiosk.Address))
                throw new InvalidOperationException("Cannot add uninitialized kiosk without ID or address.");

            foreach (var k in Kiosks)
            {
                if (k.KioskId == kiosk.KioskId)
                    throw new InvalidOperationException("A kiosk with this ID already exists.");
            }
            Kiosks.Add(kiosk);
        }
        public decimal GetTotalDailyRevenue()
        {
            decimal totalRevenue = 0m;
            foreach(var kiosk in Kiosks)
            {
                if (kiosk != null)
                    totalRevenue += kiosk.GetDailyRevenue();

            }
            return totalRevenue;
        }
    }
}
