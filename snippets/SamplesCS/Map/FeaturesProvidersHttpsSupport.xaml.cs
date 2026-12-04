using System.Net;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.Map
{
    public partial class FeaturesProvidersHttpsSupport : Window
    {
        // >> radmap-features-providers-https-support-block_1-cs
        public FeaturesProvidersHttpsSupport()
        {
            ProtocolHelper.UseHttpsScheme = true;
            this.InitializeComponent();
        }
        // << radmap-features-providers-https-support-block_1-cs

        // >> radmap-features-providers-https-support-block_2-cs
        public void SetSecurityProtocolTls12()
        {
            ProtocolHelper.UseHttpsScheme = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            InitializeComponent();
        }
        // << radmap-features-providers-https-support-block_2-cs

        // >> radmap-features-providers-https-support-block_3-cs
        public void SetSecurityProtocol3072()
        {
            ProtocolHelper.UseHttpsScheme = true;
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

            InitializeComponent();
        }
        // << radmap-features-providers-https-support-block_3-cs

    }
}