namespace GymAppPresentation.ViewModels
{
    /// <summary>
    /// DataGridView'de program-egzersiz ilişki bilgilerini görüntülemek için kullanılan ViewModel
    /// </summary>
    public class TrainingProgramExerciseViewModel
    {
        public int Id { get; set; }
        public string Program { get; set; } = string.Empty;
        public string Egzersiz { get; set; } = string.Empty;
        public string KasGrubu { get; set; } = string.Empty;
        public int Set { get; set; }
        public int Tekrar { get; set; }
    }
}
