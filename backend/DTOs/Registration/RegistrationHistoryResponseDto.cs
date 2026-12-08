namespace Claritycodex.DTOs.Registration
{
    public class RegistrationHistoryResponseDto
    {
        public int TotalRecords { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }

        public List<RegistrationHistoryDto> Records { get; set; } = new();
    }
}