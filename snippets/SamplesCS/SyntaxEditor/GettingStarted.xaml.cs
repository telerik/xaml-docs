using System.IO;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.Tagging.Taggers;
using Telerik.Windows.SyntaxEditor.Core.Text;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-getting-started-block_3-cs
            var cSharptagger = new CSharpTagger(this.syntaxEditor);
            this.syntaxEditor.TaggersRegistry.RegisterTagger(cSharptagger);
            // << radsyntaxeditor-getting-started-block_3-cs

            // >> radsyntaxeditor-getting-started-block_2-cs
            using (StreamReader reader = new StreamReader("../../CS_File.txt"))
            {
                this.syntaxEditor.Document = new TextDocument(reader);
            }
            // << radsyntaxeditor-getting-started-block_2-cs
        }





    }
}