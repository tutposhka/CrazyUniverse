using System.Windows;
using CrazyUniverse.Core;
using CrazyUniverse.WPF.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CrazyUniverse.WPF
{
    public partial class App : Application
    {
        private ServiceProvider? provider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ServiceCollection services = new ServiceCollection();

            string adoConnectionString =
                @"Server=(localdb)\MSSQLLocalDB;Database=CrazyUniverseDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            string efConnectionString =
                @"Server=(localdb)\MSSQLLocalDB;Database=CrazyUniverseEfDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            services.AddDbContextFactory<CrazyUniverseDbContext>(options =>
                options.UseSqlServer(efConnectionString));

            services.AddSingleton<JsonWorldStorage>();
            services.AddSingleton<XmlWorldStorage>();
            services.AddSingleton(new SqlWorldStorage(adoConnectionString));
            services.AddSingleton<EfWorldStorage>();

            string dbMode = "ef";
            if (dbMode == "sql")
            {
                services.AddSingleton<IWorldStorage>(sp => sp.GetRequiredService<SqlWorldStorage>());
            }
            else
            {
                services.AddSingleton<IWorldStorage>(sp => sp.GetRequiredService<EfWorldStorage>());
            }

            services.AddTransient<MainViewModel>();
            services.AddTransient<MainWindow>();

            provider = services.BuildServiceProvider();

            MainWindow = provider.GetRequiredService<MainWindow>();
            MainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            provider?.Dispose();
            base.OnExit(e);
        }
    }
}