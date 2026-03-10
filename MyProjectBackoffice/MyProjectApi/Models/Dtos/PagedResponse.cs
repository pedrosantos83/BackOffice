namespace MyProjectAPI.Models.Dtos
{
   
        public class PagedResponse<T>
        {
        public List<T> Items { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);

        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;

        public PagedResponse(List<T> items, int count, int pageNumber, int pageSize)
        {
            Items = items;
            TotalRecords = count;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
    }

    
}
