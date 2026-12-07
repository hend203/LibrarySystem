namespace LibrarySystem.Results
{
    // Result Pattern: بدل ما نرمي exceptions أو نرجّع true/false، بنرجّع نتيجة واضحة
    // ErrorCode بيحدد نوع الخطأ (NotFound / Conflict / Validation) عشان الـ Controller يختار StatusCode المناسب
    public class Result
    {
        public const string NotFound = "NotFound";
        public const string Conflict = "Conflict";
        public const string Validation = "Validation";

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string Error { get; }
        public string? ErrorCode { get; }

        public Result(bool isSuccess, string error, string? errorCode = null)
        {
            IsSuccess = isSuccess;
            Error = error;
            ErrorCode = errorCode;
        }

        public static Result Success() => new Result(true, string.Empty);

        public static Result Failure(string? error, string? errorCode = Validation)
            => new Result(false, error ?? string.Empty, errorCode);
    }
}
