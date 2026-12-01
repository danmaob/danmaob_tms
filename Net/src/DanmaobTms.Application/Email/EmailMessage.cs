using System;
using System.Net.Mail;

namespace DanmaobTms.Application.Email;

public sealed class EmailMessage
{
    public EmailMessage(string to, string subject, string body)
    {
        if (!MailAddress.TryCreate(to, out MailAddress? address) || address.Address != to)
        {
            throw new ArgumentException("The recipient must be a single email address.", nameof(to));
        }

        if (string.IsNullOrWhiteSpace(subject) || subject.Contains('\r') || subject.Contains('\n'))
        {
            throw new ArgumentException("The subject must be a single line of text.", nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("The body is required.", nameof(body));
        }

        To = to;
        Subject = subject;
        Body = body;
    }

    public string To { get; }

    public string Subject { get; }

    public string Body { get; }
}
