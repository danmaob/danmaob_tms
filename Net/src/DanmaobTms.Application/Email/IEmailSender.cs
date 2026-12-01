using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Email;

public interface IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
