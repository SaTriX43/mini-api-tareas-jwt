namespace Mini_API_de_Tareas_con_JWT.Shared
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string Error { get; }
        public string? ErrorCode { get; }

        // Constructor privado para controlar cómo se crea
        protected Result(bool isSuccess, string error, string? errorCode = null)
        {
            IsSuccess = isSuccess;
            Error = error;
            ErrorCode = errorCode;
        }

        // ===== MÉTODOS ESTÁTICOS =====

        public static Result Success()
        {
            return new Result(true, string.Empty);
        }

        public static Result Failure(string error, string? errorCode = null)
        {
            return new Result(false, error, errorCode);
        }
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        // Constructor privado
        private Result(T? value, bool isSuccess, string error, string? errorCode = null)
            : base(isSuccess, error, errorCode)
        {
            Value = value;
        }

        // ===== MÉTODOS ESTÁTICOS =====

        public static Result<T> Success(T value)
        {
            return new Result<T>(value, true, string.Empty);
        }

        public static new Result<T> Failure(string error, string? errorCode = null)
        {
            return new Result<T>(default, false, error, errorCode);
        }
    }
}
