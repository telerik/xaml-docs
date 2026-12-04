using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class LocalizationSettingDefaultStartupLanguage3 : Window
    {
        public LocalizationSettingDefaultStartupLanguage3()
        {
            this.InitializeComponent();
        }

        // >> radgridview-localization-setting-default-startup-language3-block_2-cs
        Thread.CurrentThread.CurrentCulture = new CultureInfo("es");
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("es");
        // << radgridview-localization-setting-default-startup-language3-block_2-cs
    }
}