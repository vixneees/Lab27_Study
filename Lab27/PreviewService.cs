using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Lab27
{
    public class PreviewService
    {
        public string ReadText(string path)
        {
            if (File.Exists(path) && Path.GetExtension(path).ToLower() == ".txt")
            {
                return File.ReadAllText(path);
            }

            return "Помилка файлу";
        }

        public Image LoadImage(string path)
        {
            string ext = Path.GetExtension(path).ToLower();

            if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
            {
                return Image.FromFile(path);
            }

            return null;
        }

        public string GetAttributes(string path)
        {
            if (Directory.Exists(path))
            {
                return File.GetAttributes(path).ToString();
            }

            if (File.Exists(path))
            {
                return File.GetAttributes(path).ToString();
            }

            return "Немає даних";
        }

        public long GetFileSize(string path)
        {
            if (File.Exists(path))
            {
                return new FileInfo(path).Length;
            }    
            
            return 0;
        }
    }
}
