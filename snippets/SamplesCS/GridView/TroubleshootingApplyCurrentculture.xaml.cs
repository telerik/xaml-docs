using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TroubleshootingApplyCurrentculture : Window
    {
        public TroubleshootingApplyCurrentculture()
        {
            this.InitializeComponent();
        }
    }

    public class MainWindow : Window
    {
        // >> radgridview-troubleshooting-apply-currentculture-solution-cs
        public MainWindow()
        {
            InitializeComponent();
            this.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        }
        // << radgridview-troubleshooting-apply-currentculture-solution-cs

        public void InitializeComponent()
        {
        }
    }

    public class MainPage : Page
    {
        // >> radgridview-troubleshooting-apply-currentculture-solution-cs
        public MainPage()
        {
            InitializeComponent();
            Dispatcher.BeginInvoke(new Action(() => this.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.Name)));
        }
        // << radgridview-troubleshooting-apply-currentculture-solution-cs

        public void InitializeComponent()
        {
        }
    }
}