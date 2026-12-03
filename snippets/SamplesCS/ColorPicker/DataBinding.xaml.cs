using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class DataBinding : Window
    {
        public DataBinding()
        {
            this.InitializeComponent();
        }
    }

    // >> radcolorpicker-data-binding-defining_the_view_model-cs
    public class MainViewModel : ViewModelBase
    {
        private static Random r = new Random(0);
        private Color selectedColor;

        public Color SelectedColor
        {
            get { return selectedColor; }
            set { selectedColor = value; OnPropertyChanged("SelectedColor"); }
        }

        public ObservableCollection<Color> MainPaletteColors { get; set; }
        public ObservableCollection<Color> HeaderPaletteColors { get; set; }
        public ObservableCollection<Color> StandardPaletteColors { get; set; }

        public MainViewModel()
        {
            MainPaletteColors = new ObservableCollection<Color>();
            for (int i = 0; i < 50; i++)
            {
                MainPaletteColors.Add(GetRandomColor());
            }

            HeaderPaletteColors = new ObservableCollection<Color>();
            for (int i = 0; i < 10; i++)
            {
                HeaderPaletteColors.Add(GetRandomColor());
            }

            StandardPaletteColors = new ObservableCollection<Color>();
            for (int i = 0; i < 10; i++)
            {
                StandardPaletteColors.Add(GetRandomColor());
            }

            this.SelectedColor = MainPaletteColors[10];
        }

        private static Color GetRandomColor()
        {
            return Color.FromRgb((byte)r.Next(1, 255), (byte)r.Next(1, 255), (byte)r.Next(1, 233));
        }
    }
    // << radcolorpicker-data-binding-defining_the_view_model-cs

    public class MainWindow
    {
        private object DataContext;

        private void InitializeComponent()
        {
        }

        // >> radcolorpicker-data-binding-setting_up_the_data_context-cs
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
        // << radcolorpicker-data-binding-setting_up_the_data_context-cs
    }
}