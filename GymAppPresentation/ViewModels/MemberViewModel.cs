namespace GymAppPresentation.ViewModels
{
    /// <summary>
    /// DataGridView'de üye bilgilerini görüntülemek için kullanılan ViewModel
    /// </summary>
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string UyeKodu { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefon { get; set; }
        public string KayitTarihi { get; set; } = string.Empty;
    }
}
