using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppNotificationAPI.Common.DTOs.Responses
{
    public class ResponseBaseDTO<T>
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }

        //public List<string>? Errors { get; set; } // For validation errors

        public ResponseBaseDTO(
            T? data,
            bool isSuccess,
            string? message = null,
            string? error = null
        )
        {
            Data = data;
            IsSuccess = isSuccess;
            Message = message;
            Error = error;
        }

        public static ResponseBaseDTO<T> Success(T data, string? message = null) =>
            new(data, true, message);

        public static ResponseBaseDTO<T> Failure(string error, T? data = default) =>
            new(data, false, error: error);

        //public static ResponseBaseDTO<T> ValidationFailure(List<string> errors) =>
        //    new(default, false) { Errors = errors };
    }
}
