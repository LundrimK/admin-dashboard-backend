using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Shared.Results
{
    public class Result
    {
        protected Result(bool isSuccess, AppError error)
        {
            if (isSuccess && error != AppError.None || !isSuccess && error == AppError.None)
                throw new ArgumentException("Invalid error", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public AppError Error { get; }

        public static Result Success() => new(true, AppError.None);
        public static Result Failure(AppError error) => new(false, error);
        public static Result<T> Success<T>(T value) => new(value, true, AppError.None);
        public static Result<T> Failure<T>(AppError error) => new(default, false, error);
    }

    public class Result<T> : Result
    {
        private readonly T? _value;

        protected internal Result(T? value, bool isSuccess, AppError error) : base(isSuccess, error) => _value = value;

        public T Value => IsSuccess ? _value! : throw new InvalidOperationException("The value of a failure result can't be accessed.");

        public static implicit operator Result<T>(T? value) => Create(value);
        public static Result<T> Create(T? value) => value is not null ? Success(value) : Failure<T>(AppError.NullValue);
    }
}
