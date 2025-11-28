namespace Shared.Models.Response
{
    public class UserProfileResponse
    {
        public string? email { get; set; }
        public string? username { get; set; }
        public string? phone { get; set; }
        public bool is_verified { get; set; }
        public DateTime? created_at { get; set; }
        public string full_name { get; set; }
        public DateOnly dob { get; set; }
        public string cccd_number { get; set; }
        public string gplx_number { get; set; }
        public string address { get; set; }
        public string avatar { get; set; }
    }
}
