namespace HospitalDesk.API.DTOs
{
    public class PagedResponseDto<T>
    {
        public List<T> Data { get; set; } = new();

        public int pageIndex { get; set; }
        public int pageLength { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }

        public bool HasPreviousPage => pageIndex > 1;
        public bool HasNextPage => pageIndex < TotalPages;
    }
}
