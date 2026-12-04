using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class FeaturesFilteringbehavior : Window
    {
        public FeaturesFilteringbehavior()
        {
            this.InitializeComponent();
        }

        // >> radcombobox-features-filteringbehavior-block_1-cs
        public class StringLengthFilteringBehavior : ComboBoxFilteringBehavior
        {

        }
        // << radcombobox-features-filteringbehavior-block_1-cs

        private class StringLengthFilteringBehaviorImpl : ComboBoxFilteringBehavior
        {
            // >> radcombobox-features-filteringbehavior-block_3-cs
            private int charLength;
            public override List<int> FindMatchingIndexes(string text)
            {
                if (int.TryParse(text, out this.charLength))
                {
                    return this.ComboBox.Items.OfType<DataItem>().Where(i => i.Title.Length >= this.charLength).Select(i => this.ComboBox.Items.IndexOf(i)).ToList();
                }
                return new List<int>();
            }
            // << radcombobox-features-filteringbehavior-block_3-cs

            // >> radcombobox-features-filteringbehavior-block_5-cs
            public override int FindFullMatchIndex(ReadOnlyCollection<int> matchIndexes)
            {
                var fullMatch = this.ComboBox.Items.OfType<DataItem>().FirstOrDefault(i => i.Title.Length == charLength);
                if (fullMatch == null)
                {
                    return -1;
                }
                var fullMatchIndex = this.ComboBox.Items.IndexOf(fullMatch);
                if (matchIndexes.Contains(fullMatchIndex))
                {
                    return fullMatchIndex;
                }
                return -1;
            }
            // << radcombobox-features-filteringbehavior-block_5-cs
        }
    }

    public class DataItem
    {
        public string Title { get; set; }
    }

    public class StringLenghtFilteringBehavior : ComboBoxFilteringBehavior
    {
    }
}