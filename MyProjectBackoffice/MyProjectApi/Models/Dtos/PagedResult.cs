
    public class PagedResult<T>
    {
        public List<T>? Items { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    }

    public class PaginationParams
    {

        public int PageNumber { get; set; } = 1;
        public int _PageSize { get; set; } = 10;
        public int PageSize
        {
            get => _PageSize;
            set => _PageSize = (value > 50) ? 50 : value;
        }
    }




