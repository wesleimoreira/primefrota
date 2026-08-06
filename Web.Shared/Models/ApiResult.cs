namespace Web.Shared.Models {

    public record ApiResult(bool Success, string? Error) {
        public static ApiResult Ok()           => new(true, null);
        public static ApiResult Fail(string e) => new(false, e);
    }

    public record ApiResult<T>(bool Success, T? Data, string? Error) {
        public static ApiResult<T> Ok(T data)    => new(true, data, null);
        public static ApiResult<T> Fail(string e) => new(false, default, e);
    }
}
