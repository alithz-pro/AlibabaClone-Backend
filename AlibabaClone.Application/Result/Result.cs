using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Result
{
    public class Result<T>
    {
        #region [ - Ctor - ]
        public Result()
        {

        }
        #endregion

        #region [ - Fields - ]
        public ResultStatus Status { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }
        //public bool IsSuccess => Status == ResultStatus.Success;
        #endregion

        #region [ - Methods - ]

        #region [ - IsSuccess() - ]
        public bool IsSuccess => Status == ResultStatus.Success;
        #endregion

        #region [ - Success(T data) - ]
        public static Result<T> Success(T data)
        {
            return new Result<T>
            {
                Status = ResultStatus.Success,
                Data = data
            };
        }
        #endregion

        #region [ - NotFound(T data) - ]
        public static Result<T> NotFound(T data)
        {
            return new Result<T>
            {
                Status = ResultStatus.Success,
                Data = data
            };
        }
        #endregion

        #region [ - Error(T data, string errorMessage) - ]
        public static Result<T> Error(T data, string errorMessage) =>
            new() { Status = ResultStatus.Error, Data = data, ErrorMessage = errorMessage };

        public static Result<T> Error(string errorMessage) =>
            new() { Status = ResultStatus.Error, ErrorMessage = errorMessage };
        #endregion

        #region [ - Unauthorized(string? errorMessage) - ]
        public static Result<T> Unauthorized(string? errorMessage = null) =>
            new() { Status = ResultStatus.Unauthorized, ErrorMessage = errorMessage };
        #endregion

        #endregion
    }
}

public enum ResultStatus
{
    Success,
    NotFound,
    ValidationError,
    Conflict,
    Unauthorized,
    Forbidden,
    Error
}