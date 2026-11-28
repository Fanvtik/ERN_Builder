using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Interface.Repository
{
    public interface IImageRepository
    {
        public string SaveImage(string sourcePath);
        public string? GetImagePath(string? relativePath);
        public void DeleteImage(string? relativePath);
    }
}
