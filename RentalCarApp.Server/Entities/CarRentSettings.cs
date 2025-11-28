using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class CarRentSettings
    {
        [Key]
        public int car_id { get; set; }

        public decimal price_per_day { get; set; }

        public decimal price_per_hour { get; set; }

        public decimal price_per_month { get; set; }

        public decimal deposit { get; set; }

        public decimal extra_fee_km { get; set; }

        public decimal extra_fee_hour { get; set; }

        public string policy { get; set; } = string.Empty;

        public string maintenance_schedule { get; set; } = string.Empty;

        public Cars Cars { get; set; }
    }
}
