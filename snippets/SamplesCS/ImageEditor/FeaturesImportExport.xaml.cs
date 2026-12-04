using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Forms;
using Telerik.Windows.Media.Imaging.FormatProviders;
using System.Text;
using System.IO;
using System.Collections.Generic;
using Telerik.Windows.Media.Imaging;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class FeaturesImportExport : Window
    {
        RadImageEditor imageEditor;
        RadImageEditorUI imageEditorUI;
        public FeaturesImportExport()
        {
            this.InitializeComponent();
            // >> radimageeditor-features-import-export-commit_a_change-cs
            this.imageEditorUI.ImageEditor.CommitTool();
            // << radimageeditor-features-import-export-commit_a_change-cs

            // >> radimageeditor-features-import-export-registering_a_format_provider-cs
            ImageFormatProviderManager.RegisterFormatProvider(new Jpeg2000FormatProvider());
            // << radimageeditor-features-import-export-registering_a_format_provider-cs

            Jpeg2000FormatProvider formatProvider = new Jpeg2000FormatProvider();
            Stream stream = new FileStream("asd", FileMode.Open);
            // >> radimageeditor-features-import-export-load_an_image-cs
            this.imageEditor.Image = formatProvider.Import(stream);
            // << radimageeditor-features-import-export-load_an_image-cs
        }
        class Jpeg2000FormatProvider : IImageFormatProvider
        {
            public string FilesDescription => throw new System.NotImplementedException();

            public IEnumerable<string> SupportedExtensions => throw new System.NotImplementedException();

            public bool CanImport => throw new System.NotImplementedException();

            public bool CanExport => throw new System.NotImplementedException();

            public void Export(RadBitmap image, Stream stream)
            {
                throw new System.NotImplementedException();
            }

            public byte[] Export(RadBitmap image)
            {
                throw new System.NotImplementedException();
            }

            public RadBitmap Import(Stream stream)
            {
                throw new System.NotImplementedException();
            }

            public RadBitmap Import(byte[] bytes)
            {
                throw new System.NotImplementedException();
            }
        }


        // >> radimageeditor-features-import-export-load_an_image_through_the_openfiledialog-cs
        private void AddImageInEditor()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PNG Images (*.png)|*.png|JPEG Images (*.jpg,*.jpeg)|*.jpg;*.jpeg|All images|*.*";
            ofd.FilterIndex = 3;
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.Yes)
            {
                string extension = Path.GetExtension(ofd.SafeFileName).ToLower();
                Stream stream = ofd.OpenFile();
                IImageFormatProvider formatProvider = ImageFormatProviderManager.GetFormatProviderByExtension(extension);
                if (formatProvider == null)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("Unable to find format provider for extension: ")
                      .Append(extension).Append(" .");
                    return;
                }
                else
                {
                    this.imageEditor.Image = formatProvider.Import(stream);
                }
            }
        }
        // << radimageeditor-features-import-export-load_an_image_through_the_openfiledialog-cs

        // >> radimageeditor-features-import-export-save_an_image_through_the_savefiledialog-cs
        private void ExportImageInEditor()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Images (*.png)|*.png|BMP Images (*.bmp)|*.bmp;*|All images|*.*";
            sfd.FilterIndex = 3;
            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.Yes)
            {
                string extension = System.IO.Path.GetExtension(sfd.FileName).ToLower();
                Stream stream = sfd.OpenFile();
                IImageFormatProvider formatProvider = ImageFormatProviderManager.GetFormatProviderByExtension(extension);
                if (formatProvider == null)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append("Unable to find format provider for extension: ")
                        .Append(extension).Append(" .");
                    return;
                }
                else
                {
                    using (stream)
                    {
                        formatProvider.Export(this.imageEditorUI.ImageEditor.Image, stream);
                    }
                }
            }
        }
        // << radimageeditor-features-import-export-save_an_image_through_the_savefiledialog-cs


    }
}