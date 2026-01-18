using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GymAppPresentation
{
    public static class ValidationHelper
    {
        // Email validasyonu
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        // Telefon validasyonu (Türkiye formatı)
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Sadece rakamları al
            var digits = Regex.Replace(phone, @"\D", "");
            
            // 10 veya 11 haneli olmalı
            return digits.Length >= 10 && digits.Length <= 11;
        }

        // Boş alan kontrolü
        public static bool IsNotEmpty(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        // Pozitif sayı kontrolü
        public static bool IsPositiveNumber(string text)
        {
            if (int.TryParse(text, out int number))
            {
                return number > 0;
            }
            return false;
        }

        // Hata mesajı gösterme
        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Başarı mesajı gösterme
        public static void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Onay mesajı gösterme
        public static bool ShowConfirmation(string message)
        {
            var result = MessageBox.Show(message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return result == DialogResult.Yes;
        }
    }
}
