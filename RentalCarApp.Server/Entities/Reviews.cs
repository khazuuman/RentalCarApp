using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class Reviews
    {
        [Key]
        public int Id { get; set; }

        public int car_id { get; set; }

        public int owner_id { get; set; }

        public int renter_id { get; set; }

        public int stars { get; set; }

        public string comment { get; set; } = string.Empty;

        public DateTime create_at { get; set; }

        public Users Renter { get; set; }
        public Users Owner { get; set; }
        public Cars Cars { get; set; }
    }
}
