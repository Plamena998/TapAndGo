using System;
using System.Collections.Generic;
using System.Text;

namespace TapAndGo.Application.Common.Interfaces
{
    public interface IEmailSender
    {
        Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
    }
}
