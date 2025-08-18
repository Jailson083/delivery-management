using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Requests
{
    public class CreateMotorcycleRequest
    {
        [Required(ErrorMessage = "Identifier is required")]
        public string Identifier { get; set; } = default!;

        [Required(ErrorMessage = "Year is required")]
        [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Model is required")]
        [MaxLength(100, ErrorMessage = "Model cannot exceed 100 characters")]
        public string Model { get; set; } = default!;

        [Required(ErrorMessage = "Plate is required")]
        [RegularExpression("^[A-Z0-9-]{5,10}$", ErrorMessage = "Plate must be alphanumeric and between 5 and 10 characters")]
        public string Plate { get; set; } = default!;
    }

    public class UpdateMotorcyclePlateRequest
    {
        [Required(ErrorMessage = "New plate is required")]
        [RegularExpression("^[A-Z0-9-]{5,10}$", ErrorMessage = "Plate must be alphanumeric and between 5 and 10 characters")]
        public string NewPlate { get; set; } = default!;
    }
}


