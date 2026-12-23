
namespace HospitalDesk.API.DTOs
{
    public class DashboardResponseDto
    {
        public int TotalClaims { get; set; }

        public int ApprovedClaims { get; set; }

        public int InProcessClaims { get; set; }

        public int RejectedClaims { get; set; }
    }
}
