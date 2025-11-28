using RentalCarApp.Server.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public UserRole role { get; set; }
        [EmailAddress]
        public string? email { get; set; }
        public string? username { get; set; }
        public string? password_hash { get; set; }
        [Phone]
        public string? phone { get; set; }
        public bool is_verified { get; set; }
        [Required]
        public UserStatus status { get; set; }
        public DateTime? created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; }

        public UserProfiles? UserProfiles { get; set; }
        public ICollection<Reviews>? RenterReviews { get; set; }
        public ICollection<Reviews>? OwnerReviews { get; set; }
        public ICollection<RentOrders>? RenterRentOrders { get; set; }
        public ICollection<RentOrders>? OwnerRentOrders { get; set; }
        public ICollection<PaymentMethods>? PaymentMethods { get; set; }
        public ICollection<Cars>? Cars { get; set; }
        public ICollection<Messages>? MessageFrom { get; set; }
        public ICollection<Messages>? MessageTo { get; set; }
        public ICollection<Tickets>? CreatedTickets { get; set; }
        public ICollection<Tickets>? ReceivedTickets { get; set; }
        public ICollection<Tickets>? OwnedTickets { get; set; }
        public ICollection<RefreshTokens>? RefreshTokens { get; set; }
    }
}
