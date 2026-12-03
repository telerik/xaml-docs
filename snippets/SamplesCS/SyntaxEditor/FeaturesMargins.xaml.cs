using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using Telerik.Windows.Controls.SyntaxEditor.Taggers;
using System.Windows.Shapes;
using System.Windows.Media;
using Telerik.Windows.SyntaxEditor.Core.Text;
using Telerik.Windows.Controls.SyntaxEditor.UI.Margins;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesMargins : Window
    {
        BookmarksMargin bookmarksMargin;
        public FeaturesMargins()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-margins-block_4-cs
            this.bookmarksMargin = new BookmarksMargin(this.syntaxEditor);
            this.syntaxEditor.Margins.ScrollableLeft.Insert(0, this.bookmarksMargin);
            // << radsyntaxeditor-features-margins-block_4-cs

            // >> radsyntaxeditor-features-margins-block_5-cs
            this.syntaxEditor.Document = new Telerik.Windows.SyntaxEditor.Core.Text.TextDocument();
            this.syntaxEditor.Margins.ScrollableLeft.Clear();

            // << radsyntaxeditor-features-margins-block_5-cs
        }



        // >> radsyntaxeditor-features-margins-block_3-cs
        /// <summary>
        /// A margin holding a collection of bookmarks to highlight lines of the RadSyntaxEditor control.
        /// </summary>
        public class BookmarksMargin : IndicatorsMargin<System.Windows.Shapes.Path>
        {
            private TypeConverter stringToGeometryConverter;
            private Geometry bookmarkGeometry;

            static BookmarksMargin()
            {
                BookmarksMargin.BackgroundProperty.OverrideMetadata(typeof(BookmarksMargin), new FrameworkPropertyMetadata(new SolidColorBrush(Color.FromArgb(255, 200, 200, 200))));
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="BookmarksMargin"/> class.
            /// </summary>
            /// <param name="syntaxEditor">The RadSyntaxEditor instance.</param>
            public BookmarksMargin(RadSyntaxEditor syntaxEditor)
                : base(syntaxEditor)
            {
                this.IndicatorBrush = new SolidColorBrush(Color.FromArgb(255, 70, 70, 70));
                this.stringToGeometryConverter = TypeDescriptor.GetConverter(typeof(Geometry));
                string data = "M15,5H8C6.9,5,6,5.9,6,7v3h3v11l4-3l4,3V7C17,5.9,16.1,5,15,5z M9,9H7V7c0-0.6,0.4-1,1-1h1V9z";
                this.bookmarkGeometry = (Geometry)this.stringToGeometryConverter.ConvertFrom(data);
            }

            /// <summary>
            /// Called when an indicator needs to be updated. This can happen when the indicator is
            /// first created, when it is brought inside or outside of the viewport or when
            /// the EditorFontSize property of the RadSyntaxEditor or the IndicatorBrush property
            /// of the margin change.
            /// </summary>
            /// <param name="path">The Path to update.</param>
            /// <param name="lineNumber">The line number the indicator is placed on.</param>
            protected override void UpdateIndicator(System.Windows.Shapes.Path path, int lineNumber)
            {
                if (path.Data != this.bookmarkGeometry)
                {
                    path.Data = this.bookmarkGeometry;
                }

                if (path.Stretch != Stretch.UniformToFill)
                {
                    path.Stretch = Stretch.UniformToFill;
                }

                if (path.Width != this.Editor.EditorFontSize)
                {
                    path.Width = this.Editor.EditorFontSize;
                }

                if (path.Height != this.Editor.EditorFontSize)
                {
                    path.Height = this.Editor.EditorFontSize;
                }

                if (path.Fill != this.IndicatorBrush)
                {
                    path.Fill = this.IndicatorBrush;
                }
            }
        }
        // << radsyntaxeditor-features-margins-block_3-cs



    }
    class Wrapper55
    {
        private RadSyntaxEditor syntaxEditor1;

        public RadSyntaxEditor syntaxEditor
        {
            get { return syntaxEditor1; }
            set { syntaxEditor1 = value; }
        }



        public partial class MainWindow : Window
        {
            RadSyntaxEditor syntaxEditor;
            // >> radsyntaxeditor-features-margins-block_2-cs
            public void SetRadSyntaxEditor()
            {
                using (StreamReader reader = new StreamReader("../../Files/MainWindow.xaml.cs"))
                {
                    this.syntaxEditor.Document = new TextDocument(reader);
                }

                var foldingTagger = new CSharpFoldingTagger(this.syntaxEditor);
                this.syntaxEditor.TaggersRegistry.RegisterTagger(foldingTagger);

                this.syntaxEditor.Margins.Left.Add(new Rectangle() { Fill = Brushes.Yellow, Width = 20 });
                this.syntaxEditor.Margins.Right.Add(new Rectangle() { Fill = Brushes.Green, Width = 20 });
                this.syntaxEditor.Margins.Top.Add(new Rectangle() { Fill = Brushes.Red, Height = 20 });
                this.syntaxEditor.Margins.Bottom.Add(new Rectangle() { Fill = Brushes.Brown, Height = 20 });
                this.syntaxEditor.Margins.ScrollableLeft.Add(new Rectangle() { Fill = Brushes.Brown, Width = 20 });
                this.syntaxEditor.Margins.ScrollableRight.Add(new Rectangle() { Fill = Brushes.Purple, Width = 20 });
                this.syntaxEditor.Margins.ScrollableTop.Add(new Rectangle() { Fill = Brushes.Pink, Height = 20 });
                this.syntaxEditor.Margins.ScrollableBottom.Add(new Rectangle() { Fill = Brushes.Black, Height = 20 });
            }
            // << radsyntaxeditor-features-margins-block_2-cs
        }

    }
}