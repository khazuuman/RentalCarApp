using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class RentContracts
    {
        [Key]
        public int Id { get; set; }

        public string contract_file { get; set; }

        public int car_km_start { get; set; }

        public int car_km_end { get; set; }

        public decimal fuel_level_start { get; set; }

        public decimal fuel_level_end { get; set; }

        public DateTime signed_at { get; set; }

        public RentOrders Orders { get; set; }
    }
}
