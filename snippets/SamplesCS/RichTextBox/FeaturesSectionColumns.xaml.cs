using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesSectionColumns : Window
    {
        public FeaturesSectionColumns()
        {
            this.InitializeComponent();
        }

        private void SetEqualColumns(Section section)
        {
        // >> radrichtextbox-features-section-columns-block_1-cs
        SectionColumnCollection sectionColumnCollection = new SectionColumnCollection(2, 75, true);
        // << radrichtextbox-features-section-columns-block_1-cs

        // >> radrichtextbox-features-section-columns-block_2-cs
        section.Columns = sectionColumnCollection;
// << radrichtextbox-features-section-columns-block_2-cs
        }

        private void SetCustomColumns(Section section)
        {
// >> radrichtextbox-features-section-columns-block_3-cs

	IEnumerable<SectionColumn> columns = new List<SectionColumn>()
    {
        new SectionColumn(100, 5),
        new SectionColumn(200, 10),
        new SectionColumn(300, 15)
    };

        SectionColumnCollection sectionColumnCollection = new SectionColumnCollection(columns);
        section.Columns = sectionColumnCollection;
// << radrichtextbox-features-section-columns-block_3-cs
        }

        private void ChangeColumns(RadRichTextBox editor)
        {
// >> radrichtextbox-features-section-columns-block_4-cs
	editor.ChangeSectionColumns(SectionColumnsLayout.Left);
// << radrichtextbox-features-section-columns-block_4-cs
        }

    }
}