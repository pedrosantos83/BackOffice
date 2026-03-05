namespace MyProjectAPI.Models.ViewModel
{
   
        public class QueryStringParameters
        {
            public int PageNumber { get; set; } = 1;
            private int _pageSize = 20;
            public int PageSize { get { return _pageSize; } set { _pageSize = value > 50 ? 50 : value; } }
            public string SortBy { get; set; } = "Nome"; 
        }
    
}
