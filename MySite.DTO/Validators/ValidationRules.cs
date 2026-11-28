using FluentValidation;

namespace MySite.DTO.Validators
{
    // Birden çok validator'da tekrar eden kurallar (URL kontrolü gibi).
    public static class ValidationRules
    {
        public static bool BeValidUrlOrEmpty(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return true;
            // "/img/a.png" gibi site içi yollar da kabul edilir.
            if (url.StartsWith('/')) return true;
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        public static IRuleBuilderOptions<T, string?> OptionalUrl<T>(this IRuleBuilder<T, string?> rule, string fieldName)
            => rule.MaximumLength(500).WithMessage($"{fieldName} en fazla 500 karakter olabilir.")
                   .Must(BeValidUrlOrEmpty).WithMessage($"{fieldName} geçerli bir adres olmalıdır (http/https).");
    }
}
