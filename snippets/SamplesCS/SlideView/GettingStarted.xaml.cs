using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.SlideView.GettingStarted;

namespace WpfApplication.SamplesCS.SlideView
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radslideview-getting-started-block_2-cs
        public class Photo
        {
            public string Title { get; set; }
            public string ImagePath { get; set; }
        }
        // << radslideview-getting-started-block_2-cs



    }
    // >> radslideview-getting-started-block_4-cs
    public class PhotosViewModel
    {
        public PhotosViewModel()
        {
            this.Photos = new ObservableCollection<Photo>()
            {
                new Photo() { Title = "First Photo", ImagePath = "FirstPhoto.png" },
                new Photo() { Title = "Second Photo", ImagePath = "SecondPhoto.png" },
                new Photo() { Title = "Third Photo", ImagePath = "ThirdPhoto.png" },
            };
        }
        public ObservableCollection<Photo> Photos { get; set; }
    }
    // << radslideview-getting-started-block_4-cs
}