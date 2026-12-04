using Microsoft.Extensions.DependencyInjection;
using SimpleClinic.BusinessLogic;
using System;
using System.Windows;

namespace SimpleClinic.WPF
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; }

        public new static App Current => (App)Application.Current;

        public App()
        {
            ServiceCollection services = new();
            ConfigureServices(services);
            Services = services.BuildServiceProvider();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddBusinessLogicServices();
            services.AddTransient<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow mainWindow = Services.GetRequiredService<MainWindow>();
            Console.WriteLine("hi");
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (Services is IDisposable disposable)
            {
                disposable.Dispose();
            }

            base.OnExit(e);
        }
    }
}