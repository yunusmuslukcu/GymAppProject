namespace GymAppPresentation.ViewModels
{
    /// <summary>
    /// DataGridView'de üye-program atama bilgilerini görüntülemek için kullanılan ViewModel
    /// </summary>
    public class MemberTrainingViewModel
    {
        public int Id { get; set; }
        public string Uye { get; set; } = string.Empty;
        public string Program { get; set; } = string.Empty;
        public string Egzersiz { get; set; } = string.Empty;
        public string Baslangic { get; set; } = string.Empty;
        public string Bitis { get; set; } = string.Empty;
    }
}
