using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class Messages
    {
        [Key]
        public int Id { get; set; }

        public int from_user_id { get; set; }

        public int to_user_id { get; set; }

        public string content { get; set; } = string.Empty;

        public DateTime sent_at { get; set; }

        public MessageType type { get; set; }

        public Users FromUser { get; set; }
        public Users ToUser { get; set; }
    }
}
