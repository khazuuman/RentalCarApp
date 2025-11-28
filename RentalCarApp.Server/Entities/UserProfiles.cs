using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class UserProfiles
    {
        [Key]
        public int user_id { get; set; }
        [MaxLength(100)]
        public string full_name { get; set; }
        public DateOnly dob { get; set; }
        [RegularExpression(@"^[0-9]{12}$")]
        public string cccd_number { get; set; }
        [RegularExpression(@"^[0-9]{12}$")]
        public string gplx_number { get; set; }
        [FileExtensions(Extensions = "jpg,png,jpeg")]
        public string cccd_img { get; set; }
        [FileExtensions(Extensions = "jpg,png,jpeg")]
        public string gplx_img { get; set; }
        public string address { get; set; }
        [FileExtensions(Extensions = "jpg,png,jpeg")]
        public string avatar { get; set; }
        public Users Users { get; set; }
    }
}
