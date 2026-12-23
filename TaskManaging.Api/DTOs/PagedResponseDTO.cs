namespace TaskManaging.Api.DTOs
{
    public class PagedResponseDTO<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; } 
        public int PageSize { get; set; }   
        public int CurrentPage { get; set; }
    }
}
