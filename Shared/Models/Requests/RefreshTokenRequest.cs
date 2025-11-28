using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Request
{
    public class RefreshTokenRequest
    {
        [Required]
        public string token {  get; set; }
    }
}
