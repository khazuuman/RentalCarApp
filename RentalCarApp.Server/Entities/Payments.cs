using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class Payments
    {
        [Key]
        public int Id { get; set; }

        public int rent_order_id { get; set; }

        public int method_id { get; set; }

        public decimal amount { get; set; }

        public DepositType deposit_type { get; set; }

        public PaymentStatus status { get; set; }

        public DateTime create_at { get; set; }
        public PaymentMethods PaymentMethods { get; set; }
        public RentOrders RentOrders { get; set; }
    }
}
