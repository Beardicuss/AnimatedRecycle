using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Drawing;
using System.Drawing.Imaging;

namespace RecycleGoblin
{
    public class RecycleWatcher
    {
        [DllImport("shell32.dll")]
        private static extern void SHChangeNotify(int eventId, int flags, IntPtr item1, IntPtr item2);

        private readonly string emptyIcon;
        private readonly string fullIcon;
        private readonly List<string> framePaths = new List<string>();
        private bool previousEmpty = true;
        private readonly string tempIconFolder;

        public RecycleWatcher(string emptyIconPath, string fullIconPath)
        {
            // Create temp folder for converted icons
            tempIconFolder = Path.Combine(Path.GetTempPath(), "RecycleGoblin");
            Directory.CreateDirectory(tempIconFolder);

            emptyIcon = ConvertToIco(emptyIconPath, "empty.ico");
            fullIcon = ConvertToIco(fullIconPath, "full.ico");
        }

        public RecycleWatcher(string emptyIconPath, string fullIconPath, string framesFolderPath)
            : this(emptyIconPath, fullIconPath)
        {
            if (Directory.Exists(framesFolderPath))
            {
                var files = Directory.GetFiles(framesFolderPath, "*.png");
                Array.Sort(files); // Ensure correct order
                
                for (int i = 0; i < files.Length; i++)
                {
                    string icoPath = ConvertToIco(files[i], $"frame_{i:D3}.ico");
                    framePaths.Add(icoPath);
                }
            }
        }

        private string ConvertToIco(string pngPath, string icoFileName)
        {
            string icoPath = Path.Combine(tempIconFolder, icoFileName);

            // If already converted, return existing path
            if (File.Exists(icoPath))
                return icoPath;

            try
            {
                using (var bitmap = new Bitmap(pngPath))
                {
                    using (var fs = new FileStream(icoPath, FileMode.Create))
                    {
                        // Create ICO file format
                        var icon = Icon.FromHandle(bitmap.GetHicon());
                        icon.Save(fs);
                        icon.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                // If conversion fails, return the original PNG path
                Console.WriteLine($"Failed to convert {pngPath} to ICO: {ex.Message}");
                return pngPath;
            }

            return icoPath;
        }

        public async void Refresh()
        {
            bool isEmpty = IsRecycleBinEmpty();
            if (previousEmpty && !isEmpty && framePaths.Count > 0)
            {
                await PlayEatAnimation();
            }
            SetRecycleBinIcon(isEmpty ? emptyIcon : fullIcon);
            previousEmpty = isEmpty;
        }

        private bool IsRecycleBinEmpty()
        {
            try
            {
                var recycler = new DirectoryInfo(@"C:\$Recycle.Bin");
                
                // Check if directory exists
                if (!recycler.Exists)
                    return true;

                // Get subdirectories (each user has their own SID folder)
                var subdirs = recycler.GetDirectories();
                
                foreach (var subdir in subdirs)
                {
                    try
                    {
                        // Check if this subdirectory has any files
                        var files = subdir.GetFiles("*", SearchOption.AllDirectories);
                        if (files.Length > 0)
                            return false;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Skip directories we don't have permission to access
                        continue;
                    }
                    catch (Exception)
                    {
                        // Skip any other errors (path too long, etc.)
                        continue;
                    }
                }
                
                return true;
            }
            catch (Exception)
            {
                // If we can't access the recycle bin at all, assume it's empty
                return true;
            }
        }

        private void SetRecycleBinIcon(string iconPath)
        {
            Registry.SetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\CLSID\{645FF040-5081-101B-9F08-00AA002F954E}\DefaultIcon",
                "",
                iconPath);

            SHChangeNotify(0x8000000, 0, IntPtr.Zero, IntPtr.Zero);
        }

        private async Task PlayEatAnimation(int delayMs = 50)
        {
            foreach (var frame in framePaths)
            {
                SetRecycleBinIcon(frame);
                await Task.Delay(delayMs);
            }
        }

        public async Task TriggerAnimation()
        {
            await PlayEatAnimation();
        }

        public void Cleanup()
        {
            // Clean up temp icon files
            try
            {
                if (Directory.Exists(tempIconFolder))
                {
                    Directory.Delete(tempIconFolder, true);
                }
            }
            catch { }
        }
    }
}
