using System;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;

namespace RecycleGoblin
{
    public partial class MainWindow : Window
    {
        private readonly RecycleWatcher watcher;

        public MainWindow()
        {
            InitializeComponent();
            // Adjust paths as needed; assuming icons are in project root
            string emptyIconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "empty.ico");
            string fullIconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "full.ico");
            string framesFolderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "SkullFrames");
            watcher = new RecycleWatcher(emptyIconPath, fullIconPath, framesFolderPath);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Simulate a delete action by refreshing the watcher, which will trigger animation if needed
            watcher.Refresh();
        }
    }
}