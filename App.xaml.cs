using System;
using System.IO;
using System.Windows;
using ERN_Builder;
using ERN_Builder.Data;
using ERN_Builder.Services;
using ERN_Builder.View;
using ERN_Builder.ViewModel;
using ERN_Builder.VM;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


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

					services.AddDbContext<DBContext>(
						options => options.UseSqlite(
							$"Data Source={dbPath}"));

					services.AddTransient<MainWindow>();
					services.AddTransient<MainViewModel>();

					services.AddTransient<SignService>();
					services.AddTransient<SignViewModel>();
					services.AddTransient<SignWindow>();
				})
				.Build();
		}

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			try
			{
				_host.Start();
				var mainWindow = _host.Services
					.GetRequiredService<SignWindow>();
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