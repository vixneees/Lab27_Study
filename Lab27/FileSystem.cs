using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab27
{
    public class FileSystem
    {
        public List<DriveInfo> GetDrives()
        {
            return DriveInfo.GetDrives().Where(d => d.IsReady).ToList();
        }

        public List<string> GetDirectories(string path)
        {
            if (!Directory.Exists(path))
            {
                return new List<string>();
            }
            
            return Directory.GetDirectories(path).ToList();
        }

        public List<string> FilterDirectories(string path, string pattern)
        {
            if (!Directory.Exists(path))
            {
                return new List<string>();
            }
            
            return Directory.GetDirectories(path, pattern).ToList();
        }

        public List<FileInfo> GetFiles(string path)
        {
            if (!Directory.Exists(path))
            {
                return new List<FileInfo>();
            }

            return Directory.GetFiles(path).Select(f => new FileInfo(f)).ToList();
        }

        public List<FileInfo> FilterFiles(string path, string pattern)
        {
            if (!Directory.Exists(path))
            {
                return new List<FileInfo>();
            }

            return Directory.GetFiles(path, pattern).Select(f => new FileInfo(f)).ToList();
        }

        public DirectoryInfo GetDirectoryInfo(string path)
        {
            return new DirectoryInfo(path);
        }

        public DriveInfo GetDriveInfo(string name)
        {
            return new DriveInfo(name);
        }
    }
}
