namespace BergeBulk.Shared.Helpers.Responses
{
    public interface IApiResponse<T>
    {
        T Data { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public interface IApiResponseWithPagination<T> : IApiResponse<T>
    {
        IMeta Meta { get; set; }
    }

    public interface IMeta
    {
        public int Index_start { get; set; }
        public int Index_end { get; set; }
        public int Current_page { get; set; }
        public int Last_page { get; set; }
        public int Per_page { get; set; }
        public int Total_page { get; set; }
        public int Total_Items { get; set; }
    }
}
