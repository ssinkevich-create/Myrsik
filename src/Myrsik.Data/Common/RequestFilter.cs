namespace Myrsik.Data.Common
{
    public class RequestFilter
    {
        /// <summary>
        /// Request sequence number sent by DataTable, same value must be returned in response
        /// </summary>       
        public string Draw { get; set; }

        /// <summary>
        /// Text used for filtering
        /// </summary>
        public string Search { get; set; }

        /// <summary>
        /// Number of records that should be shown in table
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Current page index
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Column name to sort
        /// </summary>
        public string SortBy { get; set; }

        /// <summary>
        /// Sort direction ("asc/desc")
        /// </summary>
        public string SortDir { get; set; }

        /// <summary>
        /// Comma separated list of additional fields
        /// </summary>
        public string Fields { get; set; }
    }
}
