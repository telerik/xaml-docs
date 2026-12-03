Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersEmptyProvider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-empty-provider-block_2-vb
            Dim provider As EmptyProvider = New EmptyProvider()
            Me.radMap.Provider = provider
            ' << radmap-features-providers-empty-provider-block_2-vb
        End Sub



    End Class
End Namespace
