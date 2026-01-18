namespace GymAppPresentation.ViewModels
{
    /// <summary>
    /// DataGridView'de egzersiz bilgilerini görüntülemek için kullanılan ViewModel
    /// </summary>
    public class ExerciseViewModel
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string KasGrubu { get; set; } = string.Empty;
        public string? Zorluk { get; set; }
        public string? Aciklama { get; set; }
    }
}
