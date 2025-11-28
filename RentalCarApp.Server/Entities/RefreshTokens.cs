using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class RefreshTokens
    {
        [Key]
        public int Id { get; set; }
        public int user_id { get; set; }
        public string token { get; set; }
        public DateTime created_at { get; set; }
        public DateTime expires_at { get; set; }
        public bool is_revoked { get; set; }
        public string? replace_by_token { get; set; }
        public DateTime revoked_at { get; set; }

        public Users user { get; set; }

        public bool is_expired => DateTime.UtcNow >= expires_at;
        public bool is_active => !is_revoked || !is_expired;
    }
}
