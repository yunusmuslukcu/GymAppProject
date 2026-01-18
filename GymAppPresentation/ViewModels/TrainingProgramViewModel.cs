namespace GymAppPresentation.ViewModels
{
    /// <summary>
    /// DataGridView'de antrenman programı bilgilerini görüntülemek için kullanılan ViewModel
    /// </summary>
    public class TrainingProgramViewModel
    {
        public int Id { get; set; }
        public string ProgramAdi { get; set; } = string.Empty;
        public string Sure { get; set; } = string.Empty;
        public string Egzersiz { get; set; } = string.Empty;
    }
}
