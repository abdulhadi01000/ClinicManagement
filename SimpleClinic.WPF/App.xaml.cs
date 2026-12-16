using SimpleClinic.BusinessLogic;
using SimpleClinic.WPF.ViewModels;
using SimpleClinic.WPF.ViewModels.Doctor;
using SimpleClinic.WPF.ViewModels.Patient;
using SimpleClinic.WPF.ViewModels.Person;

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

            // Main
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();

            // Patient
            services.AddTransient<PersonSelectorViewModel>();
            services.AddTransient<PatientListViewModel>();
            services.AddTransient<PatientEditorViewModel>();

            // Doctor
            services.AddTransient<DoctorListViewModel>();
            services.AddTransient<DoctorEditorViewModel>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = Services.GetRequiredService<MainViewModel>();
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