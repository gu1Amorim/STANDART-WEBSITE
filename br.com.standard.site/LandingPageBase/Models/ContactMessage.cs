using System.ComponentModel.DataAnnotations;

namespace LandingPageBase.Models;

/// <summary>
/// Dados enviados pelo formulário de contato.
/// Validado pelo MudForm através das DataAnnotations.
/// </summary>
public class ContactMessage
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 80 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Telefone inválido.")]
    public string? Phone { get; set; }

    [StringLength(80)]
    public string? Company { get; set; }

    [Required(ErrorMessage = "Selecione o tipo de projeto.")]
    public string ProjectType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escreva uma mensagem.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "A mensagem deve ter no mínimo 10 caracteres.")]
    public string Body { get; set; } = string.Empty;
}
