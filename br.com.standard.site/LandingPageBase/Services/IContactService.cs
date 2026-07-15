using LandingPageBase.Models;

namespace LandingPageBase.Services;

public record ContactResult(bool Success, string Message);

/// <summary>
/// Envio do formulário de contato. A implementação padrão apenas simula.
/// Substitua por um POST para sua API / serviço de e-mail (SendGrid, SMTP, etc.).
/// </summary>
public interface IContactService
{
    Task<ContactResult> SendAsync(ContactMessage message, CancellationToken ct = default);
}
