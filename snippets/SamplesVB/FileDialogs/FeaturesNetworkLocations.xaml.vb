Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesNetworkLocations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private theHostWindowInstance As Window

        Private Sub Example1Method()
            ' >> radfiledialogs-features-network-locations-block_1-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = theHostWindowInstance
            openFileDialog.ShowNetworkLocations = True
            openFileDialog.ShowDialog()
            ' << radfiledialogs-features-network-locations-block_1-vb
        End Sub
    End Class
End Namespace
