using System.ComponentModel.DataAnnotations;

namespace HospitalDesk.API.DTOs
{
    public class PatientCreateDto
    {
        [Required(ErrorMessage ="Patient name is required")]
        [StringLength(100,MinimumLength =2)]
        public string PatientName { get; set; } = string.Empty;
        [Range(1,120,ErrorMessage ="age must be between 1 to 120")]
        public int Age { get; set; }
        [Required(ErrorMessage ="gender is required")]
        public string Gender { get; set; } = string.Empty;
        [Required(ErrorMessage ="mobilenumber is required")]
        [RegularExpression(@"^[0-9]{10}$",ErrorMessage = "Mobile number must contain 10 digits")]

        public string MobileNumber { get; set; } = string.Empty;
    }
}
