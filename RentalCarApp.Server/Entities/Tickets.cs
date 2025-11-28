using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class Tickets
    {
        [Key]
        public int Id { get; set; }

        public TicketType type { get; set; }

        public int form_user_id { get; set; }

        public int to_user_id { get; set; }

        public int car_id { get; set; }

        public int owner_id { get; set; }

        public TicketStatus status { get; set; }

        public string description { get; set; } = string.Empty;

        public string? admin_response { get; set; }

        public DateTime? response_at { get; set; }

        public DateTime created_at { get; set; }

        public Users FromUser { get; set; }

        public Users ToUser { get; set; }

        public Users Owner { get; set; }
        public Cars Cars { get; set; }
    }
}
