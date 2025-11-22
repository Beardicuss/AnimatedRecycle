using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32;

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

        public RecycleWatcher(string emptyIconPath, string fullIconPath)
        {
            emptyIcon = emptyIconPath;
            fullIcon = fullIconPath;
        }

        public RecycleWatcher(string emptyIconPath, string fullIconPath, string framesFolderPath)
            : this(emptyIconPath, fullIconPath)
        {
            if (Directory.Exists(framesFolderPath))
            {
                foreach (var file in Directory.GetFiles(framesFolderPath, "*.png"))
                {
                    framePaths.Add(file);
                }
            }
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
            var recycler = new DirectoryInfo(@"C:\$Recycle.Bin");
            return recycler.GetFiles("*", SearchOption.AllDirectories).Length == 0;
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
    }
}

using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32;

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

        public RecycleWatcher(string emptyIconPath, string fullIconPath)
        {
            emptyIcon = emptyIconPath;
            fullIcon = fullIconPath;
        }

        public RecycleWatcher(string emptyIconPath, string fullIconPath, string framesFolderPath)
            : this(emptyIconPath, fullIconPath)
        {
            if (Directory.Exists(framesFolderPath))
            {
                foreach (var file in Directory.GetFiles(framesFolderPath, "*.png"))
                {
                    framePaths.Add(file);
                }
            }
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
            var recycler = new DirectoryInfo(@"C:\$Recycle.Bin");
            return recycler.GetFiles("*", SearchOption.AllDirectories).Length == 0;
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
    }
}
