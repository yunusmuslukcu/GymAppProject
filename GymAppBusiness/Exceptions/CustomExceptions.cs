using System;

namespace GymAppBusiness.Exceptions
{
    /// <summary>
    /// Validasyon hatalarında fırlatılır
    /// </summary>
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    /// <summary>
    /// Kayıt bulunamadığında fırlatılır
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    /// <summary>
    /// Kimlik doğrulama hatalarında fırlatılır
    /// </summary>
    public class AuthException : Exception
    {
        public AuthException(string message) : base(message) { }
    }

    /// <summary>
    /// İş kuralı ihlallerinde fırlatılır
    /// </summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
