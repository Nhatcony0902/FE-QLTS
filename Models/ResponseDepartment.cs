namespace AssetManagement_FrontEnd.Models
{
    public class ResponseDepartment<T>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPage { get; set; }
        public int TotalCount { get; set; }

        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }

        public List<T> Items { get; set; } = new();
    }
}