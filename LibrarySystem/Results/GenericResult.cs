namespace LibrarySystem.Results
{
    public class GenericResult<T> : Result
    {
        public T Value { get; set; }

        public GenericResult(bool isSuccess, T value, string error, string? errorCode = null)
            : base(isSuccess, error, errorCode)
        {
            Value = value;
        }

        public static GenericResult<T> Success(T value)
            => new GenericResult<T>(true, value, string.Empty);

        public static new GenericResult<T> Failure(string? error = null, string? errorCode = Validation)
            => new GenericResult<T>(false, default!, error ?? string.Empty, errorCode);
    }
}
