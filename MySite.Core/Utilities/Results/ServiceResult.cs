using FluentValidation.Results;

namespace MySite.Core.Utilities.Results
{
    public record ServiceError(string PropertyName, string ErrorMessage);

    // Servislerin dönüş tipi. Hata durumunda exception fırlatmak (try-catch) yerine
    // sonucu ve doğrulama hatalarını bu nesne ile UI'ya bildiririz.
    public class ServiceResult
    {
        public bool IsSuccess { get; protected init; }
        public string Message { get; protected init; } = string.Empty;
        public IReadOnlyList<ServiceError> Errors { get; protected init; } = Array.Empty<ServiceError>();

        public static ServiceResult Success(string message = "İşlem başarılı.")
            => new() { IsSuccess = true, Message = message };

        public static ServiceResult Fail(string message)
            => new() { IsSuccess = false, Message = message };

        // FluentValidation sonucunu servis sonucuna çevirir.
        public static ServiceResult Invalid(ValidationResult validation)
            => new()
            {
                IsSuccess = false,
                Message = "Lütfen formdaki hataları düzeltiniz.",
                Errors = validation.Errors.Select(e => new ServiceError(e.PropertyName, e.ErrorMessage)).ToList()
            };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; private init; }

        public static ServiceResult<T> Success(T data, string message = "İşlem başarılı.")
            => new() { IsSuccess = true, Data = data, Message = message };

        public static new ServiceResult<T> Fail(string message)
            => new() { IsSuccess = false, Message = message };

        public static new ServiceResult<T> Invalid(ValidationResult validation)
            => new()
            {
                IsSuccess = false,
                Message = "Lütfen formdaki hataları düzeltiniz.",
                Errors = validation.Errors.Select(e => new ServiceError(e.PropertyName, e.ErrorMessage)).ToList()
            };
    }
}
