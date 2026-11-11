using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TapAndGo.Application.Auth
{
    public class RegisterRequest
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(255)]
        public string Email {  get; set; } = string.Empty;
        [Required]
        public string Password {  get; set; } = string.Empty;
    }
}
