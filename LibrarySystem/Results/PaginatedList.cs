namespace LibrarySystem.Results
{
    // Pagination: الصفحة الحالية + عدد الصفحات + إجمالي العناصر + البيانات
    public class PaginatedList<T>
    {
        // Attributes
        private const int _maxPageSize = 20;
        private int _pageSize = 10;

        // Properties
        public int PageNumber { get; set; } = 1;
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > _maxPageSize) ? _maxPageSize : (value < 1 ? 1 : value);
        }

        public IEnumerable<T>? Data { get; set; }
    }
}
