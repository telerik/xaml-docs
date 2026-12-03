using Telerik.Windows.Controls;
using System.Windows;
using System.IO;
using System.Reflection;
using System;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }



        // >> radimageeditor-getting-started-example_3_load_image_in_radimageeditor-cs
        public void LoadSampleImage()
        {
            ImageExampleHelper.LoadSampleImage(this.ImageEditor, "RadImageEditor.png");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.ImageEditor.Commands.Rotate180.Execute(this.ImageEditor);
        }

        // << radimageeditor-getting-started-example_3_load_image_in_radimageeditor-cs

        // >> radimageeditor-getting-started-example_4_imageexamplehelper_used_in_example_3-cs
        public class ImageExampleHelper
        {
            private static string SampleImageFolder = "SampleImages/";

            public static void LoadSampleImage(RadImageEditor imageEditor, string image)
            {
                using (Stream stream = Application.GetResourceStream(GetResourceUri(SampleImageFolder + image)).Stream)
                {
                    imageEditor.Image = new Telerik.Windows.Media.Imaging.RadBitmap(stream);
                    imageEditor.ApplyTemplate();
                    imageEditor.ScaleFactor = 0;
                }
            }

            public static Uri GetResourceUri(string resource)
            {
                AssemblyName assemblyName = new AssemblyName(typeof(ImageExampleHelper).Assembly.FullName);
                string resourcePath = "/" + assemblyName.Name + ";component/" + resource;
                Uri resourceUri = new Uri(resourcePath, UriKind.Relative);

                return resourceUri;
            }
        }
        // << radimageeditor-getting-started-example_4_imageexamplehelper_used_in_example_3-cs
    }
}