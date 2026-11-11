using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Application.Common.Interfaces;

namespace TapAndGo.Infrastructure.Email
{
    public class LoggingEmailSender : IEmailSender
    {
        private readonly ILogger<LoggingEmailSender> _logger;
        public LoggingEmailSender(ILogger<LoggingEmailSender> logger) => _logger = logger;
        public Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
        {
            _logger.LogInformation("Email to {TO}\n{Subject}\n{Body}", to, subject, htmlBody);
           return Task.CompletedTask;
        }
    }
}
