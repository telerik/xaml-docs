using Telerik.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SamplesCS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            const string themePath = "/Telerik.Windows.Themes.Fluent;component/Themes/";
#if NETFRAMEWORK
            this.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(themePath + "Telerik.Windows.Controls.RichTextBoxUI.xaml", UriKind.Relative) });
            this.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(themePath + "Telerik.Windows.Documents.Proofing.xaml", UriKind.Relative) });
            this.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(themePath + "Telerik.Windows.Documents.xaml", UriKind.Relative) });
#else
            this.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(themePath + "Telerik.Windows.Controls.RichTextBox.xaml", UriKind.Relative) });
#endif
            base.OnStartup(e);
        }
    }
}
