using RentalCarApp.Server.Models.Enums;
using RentalCarApp.Server.Models.ValidationAttributes;
using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Entities
{
    public class Cars
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int owner_id { get; set; }
        [Required]
        [RegularExpression(@"^.{11}$")]
        public string license_plate { get; set; } = string.Empty;
        [Required]
        public string brand { get; set; } = string.Empty;
        [Required]
        public string model { get; set; } = string.Empty;
        [Required]
        [YearOfManufacture(1884)]
        public int year { get; set; }
        [Required]
        public int seats { get; set; }
        public string gear_type { get; set; } = string.Empty;
        public string fuel_type { get; set; } = string.Empty;
        public string? description { get; set; }
        public List<string> img { get; set; } = new();
        public string? registration_img { get; set; }
        [Required]
        public CarStatus status { get; set; } = CarStatus.Pending;
        public DateTime create_at { get; set; } = DateTime.Now;
        public Users Owner { get; set; }
        public ICollection<CarAvailabilities> Availabilities { get; set; }
        public CarRentSettings CarRentSettings { get; set; }
        public ICollection<Reviews> Reviews { get; set; }
        public ICollection<Tickets> Tickets { get; set; }
        public ICollection<RentOrders> RentOrders { get; set; }

    }
}
