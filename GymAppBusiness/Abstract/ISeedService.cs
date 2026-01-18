namespace GymAppBusiness.Abstract
{
    /// <summary>
    /// Seed data servisi interface'i
    /// </summary>
    public interface ISeedService
    {
        /// <summary>
        /// Tüm seed işlemlerini çalıştırır
        /// </summary>
        void SeedAll();

        /// <summary>
        /// Egzersizleri seed eder
        /// </summary>
        void SeedExercises();

        /// <summary>
        /// Admin kullanıcısını seed eder
        /// </summary>
        void SeedAdminUser();

        /// <summary>
        /// Demo üyeleri seed eder
        /// </summary>
        void SeedMembers();
    }
}
