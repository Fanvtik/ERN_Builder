using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Service
{
	public class ImageService
	{
		readonly string _dir;
		public ImageService()
		{
			string appDirectory = Path.Combine(
			  Environment.GetFolderPath(
				  Environment.SpecialFolder.LocalApplicationData),
			  "ERN_Builder");
			_dir = Path.Combine(appDirectory, "Img", "Signs");
			Directory.CreateDirectory(_dir);
		}
		public string SaveImage(string sourcePath, int signId)
		{
			string extension = Path.GetExtension(sourcePath);

			string fileName = $"{signId}{extension}";
			string destinationPath = Path.Combine(
				_dir, fileName);

			File.Copy(sourcePath, destinationPath, true);

			return Path.Combine("Img", "Signs", fileName);
		}

		public string? GetImagePath(string? relativePath)
		{
			if (string.IsNullOrWhiteSpace(relativePath))
				return null;

			string appDirectory = Path.Combine(
				Environment.GetFolderPath(
					Environment.SpecialFolder.LocalApplicationData),
				"ERN_Builder");

			return Path.Combine(appDirectory, relativePath);
		}

		public void DeleteImage(string? relativePath)
		{
			if (string.IsNullOrWhiteSpace(relativePath))
				return;

			string? fullPath = GetImagePath(relativePath);

			if (fullPath != null && File.Exists(fullPath))
				File.Delete(fullPath);
		}
	}
}
