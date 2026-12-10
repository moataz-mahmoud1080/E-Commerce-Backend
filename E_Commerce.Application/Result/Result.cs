using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Result
{
    public class Result
    {
        public Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }
        public bool IsSuccess { get; }
        public IReadOnlyList<Error> Errors { get; }
        public static Result Ok() => new(true, Array.Empty<Error>());
        public static Result Fail(Error error) => new(false, new[] { error });
        public static Result Fail(IReadOnlyList<Error> errors) => new(false, errors);

    }

    public class Result<T> : Result
    {
        private readonly T _value;
        public T data => IsSuccess?  _value : throw new InvalidOperationException("Cannot access the value of a failed result.");


        public Result(T value) : base(true , Array.Empty<Error>())
        {
            _value = value;
        }
        public static Result<T> Ok(T value) => new(value);


        public Result(Error error) : base(false, new[] { error })
        {
            _value=default!;
        }
        public static new Result<T> Fail(Error error) => new(error);
     
        
        public Result(IReadOnlyList<Error> errors) : base(false,errors)
        {
            _value = default!;
        }
        public static new Result<T> Fail(IReadOnlyList<Error> errors) => new(errors);
    }
}
