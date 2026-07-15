using System.ComponentModel.DataAnnotations;

namespace LandingPageBase.Services;

/// <summary>
/// Adaptador que liga as DataAnnotations de um model à validação por campo do MudForm.
/// Uso: &lt;MudForm Validation="_validator.ValidateValue" ... /&gt;
/// </summary>
public class ModelValidator<T>
{
    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = new List<ValidationResult>();
        var context = new ValidationContext(model) { MemberName = propertyName };
        var value = model.GetType().GetProperty(propertyName)?.GetValue(model);

        Validator.TryValidateProperty(value, context, result);

        await Task.CompletedTask;
        return result.Select(r => r.ErrorMessage ?? string.Empty);
    };
}
