using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Rating
{
    public partial class PopulatingWithDataPopulatingInCodeBehind : Window
    {
        public PopulatingWithDataPopulatingInCodeBehind()
        {
            this.InitializeComponent();
        }

        private void Block2Method()
        {
            // >> radrating-populating-with-data-populating-in-code-behind-block_2-cs
            RadRatingItem ratingItem = new RadRatingItem();
            this.radRating.Items.Add(ratingItem);
            // << radrating-populating-with-data-populating-in-code-behind-block_2-cs
        }

        private void Block4Method()
        {
            // >> radrating-populating-with-data-populating-in-code-behind-block_4-cs
            this.radRating.Items.Clear();
            RadRatingItem ratingItem = new RadRatingItem();
            ratingItem.Content = "1";
            this.radRating.Items.Add(ratingItem);
            ratingItem = new RadRatingItem();
            ratingItem.Content = "2";
            this.radRating.Items.Add(ratingItem);
            // << radrating-populating-with-data-populating-in-code-behind-block_4-cs
        }

        // >> radrating-populating-with-data-populating-in-code-behind-block_6-cs
        private void RemoveRatingItem(RadRatingItem itemToRemove)
        {
            this.radRating.Items.Remove(itemToRemove);
        }
        // << radrating-populating-with-data-populating-in-code-behind-block_6-cs

    }
}