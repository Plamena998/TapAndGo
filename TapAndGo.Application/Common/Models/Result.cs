using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace TapAndGo.Application.Common.Models
{
    public class Result
    {
        public bool Succeeded { get; set; }
        public IReadOnlyList<string> Errors { get; set; } = [];
        public static Result Success () => new() { Succeeded = true };
        public static Result Failure (IEnumerable<string> errors) => new() { Succeeded = false, Errors = errors.ToList()};

    }

    public class Result<T> : Result
    {
        public T? Value { get; init; }

        public static Result<T> Success(T value) =>
            new() { Succeeded = true, Value = value };

        public new static Result<T> Failure(IEnumerable<string> errors) =>
            new() { Succeeded = false, Errors = errors.ToList() };
    }
}
