using System.ComponentModel.DataAnnotations;

namespace RentalCarApp.Server.Models.ValidationAttributes
{
    public class YearOfManufactureAttribute : ValidationAttribute
    {
        private readonly int _minYear;

        public YearOfManufactureAttribute(int minYear)
        {
            _minYear = minYear;
            ErrorMessage = $"Năm phải lớn hơn {_minYear} và nhỏ hơn hoặc bằng năm hiện tại.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            string strValue = value.ToString();

            if (strValue.Length != 4)
                return new ValidationResult(ErrorMessage);

            if (!int.TryParse(strValue, out int year))
                return new ValidationResult(ErrorMessage);

            int currentYear = DateTime.Now.Year;

            if (year <= _minYear || year > currentYear)
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}
