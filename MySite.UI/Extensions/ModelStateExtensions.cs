using Microsoft.AspNetCore.Mvc.ModelBinding;
using MySite.Core.Utilities.Results;

namespace MySite.UI.Extensions
{
    public static class ModelStateExtensions
    {
        // Servisten dönen FluentValidation hatalarını formdaki ilgili alanların altına yazar.
        // (try-catch yok: hatalar exception değil, sonuç nesnesi olarak gelir.)
        public static void AddServiceResult(this ModelStateDictionary modelState, ServiceResult result)
        {
            if (result.Errors.Count > 0)
            {
                foreach (var error in result.Errors)
                    modelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            else
            {
                modelState.AddModelError(string.Empty, result.Message);
            }
        }
    }
}
