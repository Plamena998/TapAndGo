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
}
