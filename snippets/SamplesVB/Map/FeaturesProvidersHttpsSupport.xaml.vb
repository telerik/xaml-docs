Imports System.Net
Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersHttpsSupport
        Inherits Window
        ' >> radmap-features-providers-https-support-block_1-vb
        Public Sub New()
            ProtocolHelper.UseHttpsScheme = True
            Me.InitializeComponent()
        End Sub
        ' << radmap-features-providers-https-support-block_1-vb

        ' >> radmap-features-providers-https-support-block_2-vb
        Public Sub SetSecurityProtocolTls12()
            ProtocolHelper.UseHttpsScheme = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

            Me.InitializeComponent()
        End Sub
        ' << radmap-features-providers-https-support-block_2-vb

        ' >> radmap-features-providers-https-support-block_3-vb
        Public Sub SetSecurityProtocol3072()
            ProtocolHelper.UseHttpsScheme = True
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            Me.InitializeComponent()
        End Sub
        ' << radmap-features-providers-https-support-block_3-vb

    End Class
End Namespace
