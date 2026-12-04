using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.ToolBar.HowtoUseMvvmInRadtoolbar;

namespace WpfApplication.SamplesCS.ToolBar
{
    public partial class HowtoUseMvvmInRadtoolbar : Window
    {
        public HowtoUseMvvmInRadtoolbar()
        {
            this.InitializeComponent();
        }
    }


    // >> radtoolbar-howto-use-mvvm-in-radtoolbar-block_4-cs
    public class ColorPickerViewModel : ViewModelBase
    {
        public ColorPickerViewModel()
        {
            this.MainPaletteColors = new ObservableCollection<Color>()
            {
                Color.FromArgb(255, 253, 253, 0),
                Color.FromArgb(255, 0, 253, 0),
                Color.FromArgb(255, 0, 253, 253),
                Color.FromArgb(255, 253, 0, 253),
                Color.FromArgb(255, 0, 0 , 253 ),
                Color.FromArgb(255, 253, 0 ,0),
                Color.FromArgb(255, 0 , 0, 126),
                Color.FromArgb(255, 0, 126, 126),
                Color.FromArgb(255, 0, 126, 0),
                Color.FromArgb(255, 126, 0, 126),
                Color.FromArgb(255, 126, 0, 0),
                Color.FromArgb(255, 126, 126, 0),
                Color.FromArgb(255, 126, 126, 126),
                Color.FromArgb(255, 190, 190, 190),
                Color.FromArgb(255, 0 , 1 , 1)
            };
        }
        public ObservableCollection<Color> MainPaletteColors { get; set; }
    }

    public class TextBlockViewModel : ViewModelBase
    {
        public TextBlockViewModel(string text)
        {
            this.Text = text;
        }

        private string text;
        public string Text
        {
            get { return this.text; }
            set
            {
                if (this.text != value)
                {
                    this.text = value;
                    this.OnPropertyChanged("Text");
                }
            }
        }

    }
    // << radtoolbar-howto-use-mvvm-in-radtoolbar-block_4-cs

    // >> radtoolbar-howto-use-mvvm-in-radtoolbar-block_7-cs
    public class MainViewModel
    {
        public MainViewModel()
        {
            this.PopulateSampleViewModel();
        }
        public ObservableCollection<ViewModelBase> Items { get; set; }

        private void PopulateSampleViewModel()
        {
            this.Items = new ObservableCollection<ViewModelBase>()
            {
                new TextBlockViewModel("Foreground:"),
                new ColorPickerViewModel(),
                new TextBlockViewModel("Background:"),
                new ColorPickerViewModel(),
                new TextBlockViewModel("BorderColor:"),
                new ColorPickerViewModel(),
            };
        }
    }
    // << radtoolbar-howto-use-mvvm-in-radtoolbar-block_7-cs



    // >> radtoolbar-howto-use-mvvm-in-radtoolbar-block_1-cs
    public class ToolBarItemTemplateSelector : DataTemplateSelector
    {
        public override System.Windows.DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is TextBlockViewModel)
            {
                return this.TextBlockTemplate;
            }
            else if (item is ColorPickerViewModel)
            {
                return this.ColorPickerTemplate;
            }
            return base.SelectTemplate(item, container);
        }

        public DataTemplate TextBlockTemplate { get; set; }
        public DataTemplate ColorPickerTemplate { get; set; }
    }
    // << radtoolbar-howto-use-mvvm-in-radtoolbar-block_1-cs
}