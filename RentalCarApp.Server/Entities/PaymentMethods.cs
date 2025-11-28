using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class PaymentMethods
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int user_id { get; set; }
        [Required]
        public PaymentMethodType type { get; set; }
        public string info { get; set; }
        public bool verified { get; set; }
        public DateTime created_at { get; set; }

        public Users Users { get; set; }
        public Payments Payments { get; set; }
    }
}
