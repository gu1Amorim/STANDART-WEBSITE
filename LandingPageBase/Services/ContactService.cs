using System.Net.Http.Json;
using LandingPageBase.Models;

namespace LandingPageBase.Services;

/// <summary>
/// Implementação de exemplo. Simula o envio com um pequeno atraso.
/// Descomente o bloco do HttpClient e ajuste o endpoint para integrar de verdade.
/// </summary>
public sealed class ContactService : IContactService
{
    private readonly HttpClient _http;

    public ContactService(HttpClient http) => _http = http;

    public async Task<ContactResult> SendAsync(ContactMessage message, CancellationToken ct = default)
    {
        // ---- SIMULAÇÃO (remova em produção) ----
        await Task.Delay(900, ct);

        // ---- INTEGRAÇÃO REAL (exemplo) ----
        // try
        // {
        //     var response = await _http.PostAsJsonAsync("api/contact", message, ct);
        //     if (response.IsSuccessStatusCode)
        //         return new ContactResult(true, "Mensagem enviada com sucesso!");
        //     return new ContactResult(false, "Não foi possível enviar agora. Tente novamente.");
        // }
        // catch
        // {
        //     return new ContactResult(false, "Erro de conexão. Verifique sua internet.");
        // }

        return new ContactResult(true, "Mensagem recebida! Entraremos em contato em breve.");
    }
}
