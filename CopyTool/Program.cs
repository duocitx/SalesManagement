using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CopyTool
{
    class Program
    {
        static void Main(string[] args)
        {
            string moduleFolder = args[0];
            string copyTo = args[1];

            string moduleFolderPath = Path.Combine(Environment.CurrentDirectory, moduleFolder);
            DirectoryInfo directoryInfo = new DirectoryInfo(moduleFolderPath);

            if (directoryInfo.Exists == false)
            {
                Console.WriteLine("Modules directory does not exist or could not be found: "
                + directoryInfo.FullName);
                return;
            }

            string dest = Path.Combine(copyTo, moduleFolder);

            if (Directory.Exists(dest))
            {
                Directory.Delete(dest, true);
            }
            var bin = new DirectoryInfo(Path.Combine(copyTo, "bin"));
            var excludes1 = bin.GetFiles("*.dll", SearchOption.AllDirectories).Select(f => f.Name);
            var excludes2 = bin.GetFiles("*.pdb", SearchOption.AllDirectories).Select(f => f.Name);
            var excludes = excludes1.Concat(excludes2);
            var directories = directoryInfo.GetDirectories("*", SearchOption.TopDirectoryOnly);
            foreach (var directory in directories)
            {
                Console.WriteLine("Copying " + directory.FullName);
                Copy(directory, dest, excludes);
            }

            Console.WriteLine("All OK");

            Console.ReadKey();
        }

        private static void Copy(DirectoryInfo directory, string toFolder, IEnumerable<string> excludes)
        {
            FileInfo fileInfo = new FileInfo(Path.Combine(directory.FullName, "module.dsoft"));
            if (fileInfo.Exists)
            {
                if (!Directory.Exists(Path.Combine(toFolder, directory.Name)))
                {
                    Directory.CreateDirectory(Path.Combine(toFolder, directory.Name));
                }
                fileInfo.CopyTo(Path.Combine(toFolder, directory.Name, fileInfo.Name));
                FileInfo webConfig = new FileInfo(Path.Combine(directory.FullName, "web.config"));
                if (webConfig.Exists)
                {
                    webConfig.CopyTo(Path.Combine(toFolder, directory.Name, webConfig.Name));
                }
                DirectoryInfo bin = new DirectoryInfo(Path.Combine(directory.FullName, "bin"));
                DirectoryCopy(bin, Path.Combine(toFolder, directory.Name, "bin"), true, excludes);
                DirectoryInfo views = new DirectoryInfo(Path.Combine(directory.FullName, "Views"));
                DirectoryCopy(views, Path.Combine(toFolder, directory.Name, "Views"), true, excludes);
            }
            else
            {
                var directories = directory.GetDirectories("*", SearchOption.TopDirectoryOnly);
                foreach (var directoryItem in directories)
                {
                    Copy(directoryItem, Path.Combine(toFolder, directory.Name), excludes);
                }
            }
        }

        private static void DirectoryCopy(DirectoryInfo source, string destDirName, bool copySubDirs, IEnumerable<string> excludes)
        {
            if (source.Exists == false)
            {
                return;
            }
            if (!Directory.Exists(destDirName))
            {
                Directory.CreateDirectory(destDirName);
            }
            var files = source.GetFiles().Where(f => excludes.Contains(f.Name) == false);
            foreach (FileInfo file in files)
            {
                string temppath = Path.Combine(destDirName, file.Name);
                Console.WriteLine("Copy " + file.FullName + " to " + temppath);
                file.CopyTo(temppath, true);
            }
            if (copySubDirs)
            {
                var directories = source.GetDirectories();
                foreach (DirectoryInfo subdir in directories)
                {
                    string temppath = Path.Combine(destDirName, subdir.Name);
                    DirectoryCopy(subdir, temppath, copySubDirs, excludes);
                }
            }
        }
    }
}
