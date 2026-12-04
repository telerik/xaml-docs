using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesComments : Window
    {
        public FeaturesComments()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-features-comments-block_2-cs
        private void RadRichTexBox_CommentShowing(object sender, CommentShowingEventArgs e)
        {
            if (e.Comment.Author == "Boss")
            {
                e.AppearanceSettings.BorderBrush = new SolidColorBrush(Colors.Red);
                e.AppearanceSettings.BackgroundBrush = new SolidColorBrush(Colors.Orange);
                e.AppearanceSettings.HighlightColor = Colors.Orange;
            }
            else
            {
                e.AppearanceSettings.BorderBrush = new SolidColorBrush(Colors.Green);
                e.AppearanceSettings.BackgroundBrush = new SolidColorBrush(Colors.LightGray);
                e.AppearanceSettings.HighlightColor = Colors.LightGray;
            }
        }
        // << radrichtextbox-features-comments-block_2-cs

    }
}