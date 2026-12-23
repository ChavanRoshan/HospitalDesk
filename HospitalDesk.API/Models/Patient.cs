namespace HospitalDesk.API.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string PatientName { get; set;}
        public int Age { get; set; }
        public string Gender { get; set; }
        public string MobileNumber { get; set; }
    }
}
