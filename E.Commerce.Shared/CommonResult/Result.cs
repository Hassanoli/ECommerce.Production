using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.CommonResult
{
    public class Result
    {
        #region Fields
        private readonly List<Error> _errors = new List<Error>();
        #endregion

        #region Properties
        public bool IsSuccess => _errors.Count == 0;
        public bool IsFailure => !IsSuccess;
        public List<Error> Errors => _errors;
        #endregion

        #region Constructors
        protected Result() { }

        protected Result(Error error)
        {
            _errors.Add(error);
        }

        protected Result(IReadOnlyList<Error> errors)
        {
            _errors.AddRange(errors);
        }
        #endregion

        #region Factory Methods
        public static Result Ok() => new Result();
        public static Result Fail(Error error) => new Result(error);
        public static Result Fail(List<Error> errors) => new Result(errors);
        #endregion
    }

    public class Result<TValue> : Result
    {
        #region Fields
        private readonly TValue _value;
        #endregion

        #region Properties
        public TValue Value => IsSuccess
            ? _value
            : throw new InvalidOperationException("Cannot access the value of a failed result.");
        #endregion

        #region Constructors
        private Result(TValue value) : base()
        {
            _value = value; // ✅ Fixed assignment
        }

        private Result(Error error) : base(error)
        {
            _value = default!;
        }

        private Result(List<Error> errors) : base(errors)
        {
            _value = default!;
        }
        #endregion

        #region Factory Methods
        public static Result<TValue> Ok(TValue value) => new(value);
        public static new Result<TValue> Fail(Error error) => new(error);
        public static new Result<TValue> Fail(List<Error> errors) => new(errors); // ✅ fixed parameter name

        public static implicit operator Result<TValue>(TValue value) => Ok(value);
        public static implicit operator Result<TValue>(Error error) => Fail(error);
        public static implicit operator Result<TValue>(List<Error> errors) => Fail(errors);
        #endregion
    }
}
