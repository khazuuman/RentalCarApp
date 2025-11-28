using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class CarAvailabilities
    {
        [Key]
        public int car_id { get; set; }
        [Required]
        public DateTime start_time { get; set; }

        public DateTime end_time { get; set; }
        [Required]
        public CarAvailableStatus status { get; set; }
        public Cars Cars { get; set; }
    }
}
