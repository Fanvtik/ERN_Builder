using ERN_Builder.Data;
using ERN_Builder.Mapping;
using ERN_Builder.Service;
using ERN_Builder.Service.Graph;
using ERN_Builder.View.Pages;
using ERN_Builder.View.Pages.Sign;
using ERN_Builder.ViewModel;
using ERN_Builder.ViewModel.Graphs;
using ERN_Builder.ViewModel.SignCategories;
using ERN_Builder.ViewModel.Signs;
using ERN_Builder.VM;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Windows;
using ERN_Builder.View.Pages.Graph;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Interface.Navigation;
using ERN_Builder.Interface.Dialog;
using ERN_Builder.Service.Dialog;
using ERN_Builder.Repository.Graph;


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
					services.AddSingleton<IImageRepository,ImageRepository>();
					
					services.AddAutoMapper(cfg =>
					{
						cfg.AddProfile<SignProfile>();
						cfg.AddProfile<GraphProfile>();
					});


					services.AddTransient<MainWindow>();
					services.AddTransient<MainViewModel>();

					services.AddTransient<GraphListPage>();
					services.AddTransient<GraphListViewModel>();

					services.AddTransient<GraphPage>();
					services.AddTransient<GraphViewModel>();
					services.AddTransient<AttachViewModel>();
					services.AddTransient<IAttachDialog, AttachDailogService>();

					services.AddTransient<IGraphRepository,GraphRepository>();

					services.AddTransient<SignPage>();
					services.AddTransient<SignViewModel>();

					services.AddTransient<SignEditPage>();
					services.AddTransient<SignEditViewModel>();

					services.AddTransient<ISignRepository,SignRepository>();

                    services.AddTransient<CategoryPage>();
					services.AddTransient<SignCategoriesViewModel>();

                    services.AddTransient<CategoryEditPage>();
                    services.AddTransient<CategoryEditViewModel>();

                    services.AddTransient<ISignCategoryRepository,SignCategoryRepository>();

                    services.AddTransient<GraphMementoService>();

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