using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TapAndGo.Application.Auth
{
    public class ConfirmEmailRequest
    {
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public string Token { get; set; }  = string.Empty;
    }
}
