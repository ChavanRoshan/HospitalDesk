namespace HospitalDesk.API.DTOs
{
    public class PatientResponseDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
    }
}
