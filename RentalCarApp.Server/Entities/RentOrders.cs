using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class RentOrders
    {
        [Key]
        public int Id { get; set; }

        public int car_id { get; set; }

        public int renter_id { get; set; }

        public int owner_id { get; set; }

        public int contract_id { get; set; }

        public DateTime start_time { get; set; }

        public DateTime end_time { get; set; }

        public string pickup_location { get; set; } = string.Empty;

        public string dropoff_location { get; set; } = string.Empty;

        public RentOrderStatus status { get; set; }

        public string? extra_condition { get; set; }

        public DateTime created_at { get; set; }

        public Users Renter { get; set; }
        public Users Owner { get; set; }
        public Cars Cars { get; set; }
        public Payments Payments { get; set; }  
        public RentContracts Contracts { get; set; }
    }
}
