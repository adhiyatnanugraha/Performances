namespace BergeBulk.Shared.Helpers.Responses
{
    public class ApiResponse<T> : IApiResponse<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
        public bool IsSuccess { get; set; }

        public ApiResponse(T data, string message = "", bool isSuccess = true)
        {
            Data = data;
            Message = message;
            IsSuccess = isSuccess;
        }

        public static ApiResponse<T> Success(T data, string message = "")
            => new(data, message, true);
        public static ApiResponse<T> Fail(T data, string message = "")
          => new(data, message, false);

    }

    public class ApiResponseWithPagination<T> : IApiResponseWithPagination<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
        public bool IsSuccess { get; set; }
        public IMeta Meta { get; set; }


        // initial meta
        public class PaginationMeta : IMeta
        {
            public int Index_start { get; set; } = 0;
            public int Index_end { get; set; } = 0;
            public int Current_page { get; set; } = 0;
            public int Last_page { get; set; } = 0;
            public int Per_page { get; set; } = 0;
            public int Total_page { get; set; } = 0;
            public int Total_Items { get; set; } = 0;
        }

        public ApiResponseWithPagination(T data, string message = "", bool isSuccess = true, IMeta meta = null)
        {
            Data = data;
            Message = message;
            IsSuccess = isSuccess;
            Meta = meta ?? new PaginationMeta();
        }

        public static ApiResponseWithPagination<T> Success(T data, string message = "Success fetching data", IMeta meta = null)
            => new(data, message, true, meta);
        public static ApiResponseWithPagination<T> Fail(T data, string message = "", IMeta meta = null)
           => new(data, message, false, meta);

    }


}
