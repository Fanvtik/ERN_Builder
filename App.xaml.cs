using ERN_Builder.Data;
using ERN_Builder.Service;
using ERN_Builder.View.Pages;
using ERN_Builder.View.Pages.Graph;
using ERN_Builder.View.Pages.Sign;
using ERN_Builder.ViewModel;
using ERN_Builder.ViewModel.Graphs;
using ERN_Builder.ViewModel.Signs;
using ERN_Builder.VM;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Windows;


namespace ERN_Builder
{
	public partial class App : Application
	{
		private readonly IHost _host;

		public App()
		{
			_host = Host.CreateDefaultBuilder()
				.ConfigureServices((context, services) =>
				{
					string folder = Path.Combine(
						Environment.GetFolderPath(
							Environment.SpecialFolder.LocalApplicationData),
						"ERN_Builder");

					Directory.CreateDirectory(folder);

					string dbPath = Path.Combine(folder, "RNE.db");

					services.AddDbContextFactory<DBContext>(
						options => options.UseSqlite(
							$"Data Source={dbPath}"));
					services.AddTransient<DataSeeder>();

					services.AddSingleton<INavigationService, NavigationService>();

					services.AddTransient<MainWindow>();
					services.AddTransient<MainViewModel>();

					services.AddTransient<GraphPage>();
					services.AddTransient<GraphViewModel>();

					services.AddTransient<SignService>();

					services.AddTransient<SignPage>();
					services.AddTransient<SignViewModel>();

					services.AddTransient<SignEditPage>();
					services.AddTransient<SignEditViewModel>();

					services.AddTransient<SignCategoryService>();
                    /*	services.AddTransient<SignCategoryViewModel>();
                        services.AddTransient<SignCategoryWindow>();*/
                    services.AddTransient<SignCategoryService>();
                    services.AddTransient<CategoryPage>();

                    services.AddTransient<CategoryPage>();
                    services.AddTransient<CategoryEditPage>();

                    services.AddTransient<GraphPage>();
                    //services.AddTransient<GraphDetailPage>();
                })
				.Build();
		}

		protected override async void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);
			try
			{
				await _host.StartAsync();

				var seeder = _host.Services.GetRequiredService<DataSeeder>();
				await seeder.SeedAsync();

				var mainWindow = _host.Services
					.GetRequiredService<MainWindow>();
				mainWindow.Show();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.ToString(),
					"Ошибка запуска",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		protected override async void OnExit(
			ExitEventArgs e)
		{
			await _host.StopAsync();
			_host.Dispose();

			base.OnExit(e);
		}
	}
}