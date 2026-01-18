using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GymAppBusiness;
using GymAppBusiness.Abstract;
using GymAppDataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace GymAppPresentation
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            try 
            {
                ApplicationConfiguration.Initialize();

                // Configuration
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // DI Container
                var services = new ServiceCollection();
                var connectionString = config.GetConnectionString("DefaultConnection");
                
                if (string.IsNullOrEmpty(connectionString))
                {
                    MessageBox.Show("Connection string 'DefaultConnection' bulunamadi!", "Yapilandirma Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Tum servisleri kaydet
                services.AddGymAppServices(connectionString);

                // Forms
                services.AddTransient<LoginForm>();
                services.AddTransient<MainForm>();

                ServiceProvider = services.BuildServiceProvider();

                // Veritabani olustur/migrate et
                using (var scope = ServiceProvider.CreateScope())
                {
                    try
                    {
                        var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                        context.Database.Migrate();

                        // Seed data
                        var seedService = scope.ServiceProvider.GetRequiredService<ISeedService>();
                        seedService.SeedAll();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Veritabani baslatma hatasi:\n{ex.Message}\n\nDetay:\n{ex.InnerException?.Message}", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Login ekrani
                var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Login basarili - ana form'u ac
                    Application.Run(ServiceProvider.GetRequiredService<MainForm>());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beklenmeyen bir hata olustu:\n{ex.Message}\n\nStack:\n{ex.StackTrace}", "Uygulama Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}