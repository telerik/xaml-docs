using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Telerik.Windows;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.TreeView.HowToWpfWindowsexplorerLikeTreeview;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToWpfWindowsexplorerLikeTreeview : Window
    {
        public HowToWpfWindowsexplorerLikeTreeview()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_2-cs
        public class File
        {
            public File(string fullPath, string name)
            {
                this.FullPath = fullPath;
                this.Name = name;
            }
            public string FullPath
            {
                get;
                set;
            }
            public string Name
            {
                get;
                set;
            }
        }
        // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_2-cs

        // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_4-cs
        public class Directory
        {
            public Directory(string fullPath, string name)
            {
                this.FullPath = fullPath;
                this.Name = name;
                this.Children = new ObservableCollection<object>();
            }
            public string FullPath
            {
                get;
                set;
            }
            public string Name
            {
                get;
                set;
            }
            public bool IsReady
            {
                get;
                set;
            }
            public ObservableCollection<object> Children
            {
                get;
                private set;
            }
        }
        // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_4-cs

        // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_6-cs
        public class Drive
        {
            public Drive(string name, bool isReady)
            {
                this.Name = name;
                this.IsReady = isReady;
                this.Children = new ObservableCollection<object>();
            }
            public string Name
            {
                get;
                set;
            }
            public bool IsReady
            {
                get;
                set;
            }
            public ObservableCollection<object> Children
            {
                get;
                private set;
            }
        }
        // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_6-cs

        // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_8-cs
        public sealed class ServiceFacade
        {
            private static ServiceFacade instance;
            public static ServiceFacade Instance
            {
                get
                {
                    if (instance == null)
                    {
                        instance = new ServiceFacade();
                        instance.Initialize();
                    }
                    return instance;
                }
            }
            public ObservableCollection<Drive> Drives
            {
                get;
                private set;
            }
            private void Initialize()
            {
            }

            internal void LoadChildren(Directory drive)
            {

            }

            internal void LoadChildren(Drive drive)
            {
                throw new NotImplementedException();
            }
        }
        // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_8-cs
        class Wrapper
        {
            public ObservableCollection<Drive> Drives
            {
                get;
                private set;
            }
            // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_10-cs
            private void Initialize()
            {
                this.Drives = new ObservableCollection<Drive>();
                this.Drives.Add(new Drive("My Computer", true));
                foreach (DriveInfo driveInfo in System.IO.DriveInfo.GetDrives())
                {
                    this.Drives[0].Children.Add(new Drive(driveInfo.Name, driveInfo.IsReady));
                }
            }
            // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_10-cs
        }




        // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_18-cs
        public class MainViewModel
        {
            public MainViewModel()
            {
                LoadOnDemandCommand = new DelegateCommand(On_LoadOnDemandCommand);
                ItemPreparedCommand = new DelegateCommand(On_ItemPreparedCommand);
            }

            public ICommand LoadOnDemandCommand { get; set; }
            public ICommand ItemPreparedCommand { get; set; }

            private void On_ItemPreparedCommand(object obj)
            {
                var args = obj as RadTreeViewItemPreparedEventArgs;
                if (args.PreparedItem.DataContext is File)
                {
                    args.PreparedItem.IsLoadOnDemandEnabled = false;
                }
            }

            private void On_LoadOnDemandCommand(object obj)
            {
                var args = obj as RadRoutedEventArgs;
                RadTreeViewItem expandedItem = args.OriginalSource as RadTreeViewItem;
                if (expandedItem == null)
                    return;

                Drive drive = expandedItem.Item as Drive;
                if (drive != null)
                {
                    ServiceFacade.Instance.LoadChildren(drive);
                    if (drive.Children.Count == 0)
                    {
                        drive.IsReady = false;
                    }
                    return;
                }

                Directory directory = expandedItem.Item as Directory;
                if (directory != null)
                {
                    ServiceFacade.Instance.LoadChildren(directory);
                    if (directory.Children.Count == 0)
                    {
                        directory.IsReady = false;
                    }
                }
            }
        }
        // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_18-cs

        // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_19-cs
        public void LoadChildren(Drive d)
        {
            foreach (string directory in System.IO.Directory.GetDirectories(d.Name))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(directory);
                d.Children.Add(new Directory(directory, directoryInfo.Name));
            }
            foreach (string file in System.IO.Directory.GetFiles(d.Name))
            {
                FileInfo fileInfo = new FileInfo(file);
                d.Children.Add(new File(file, fileInfo.Name));
            }
        }

        public void LoadChildren(Directory d)
        {
            foreach (string directory in System.IO.Directory.GetDirectories(d.FullPath))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(directory);
                d.Children.Add(new Directory(directory, directoryInfo.Name));
            }
            foreach (string file in System.IO.Directory.GetFiles(d.FullPath))
            {
                FileInfo fileInfo = new FileInfo(file);
                d.Children.Add(new File(file, fileInfo.Name));
            }
        }
        // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_19-cs

    }
    // >> radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_14-cs
    public class ItemStyleSelector : StyleSelector
    {
        public override System.Windows.Style SelectStyle(object item, System.Windows.DependencyObject container)
        {
            if (item is Drive)
                return this.DriveStyle;
            else if (item is System.IO.Directory)
                return this.DirectoryStyle;
            else if (item is System.IO.File)
                return this.FileStyle;
            return base.SelectStyle(item, container);
        }

        public Style DirectoryStyle
        {
            get;
            set;
        }
        public Style FileStyle
        {
            get;
            set;
        }
        public Style DriveStyle
        {
            get;
            set;
        }
    }
    // << radtreeview-how-to-wpf-windowsexplorer-like-treeview-block_14-cs



}