using System.Windows;
using CrazyUniverse.Core;
using CrazyUniverse.WPF.ViewModels;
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

            string connectionString =
                @"Server=(localdb)\MSSQLLocalDB;Database=CrazyUniverseDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            services.AddSingleton<JsonWorldStorage>();
            services.AddSingleton<XmlWorldStorage>();
            services.AddSingleton(new SqlWorldStorage(connectionString));

            string storageMode = "json";
            if (storageMode == "xml")
            {
                services.AddSingleton<IWorldStorage>(sp => sp.GetRequiredService<XmlWorldStorage>());
            }
            else if (storageMode == "sql")
            {
                services.AddSingleton<IWorldStorage>(sp => sp.GetRequiredService<SqlWorldStorage>());
            }
            else
            {
                services.AddSingleton<IWorldStorage>(sp => sp.GetRequiredService<JsonWorldStorage>());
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