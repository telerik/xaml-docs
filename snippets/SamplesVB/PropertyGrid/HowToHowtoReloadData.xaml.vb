Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class HowToHowtoReloadData
        Inherits Window
        Private radPropertyGrid As RadPropertyGrid
        Public Sub New()
            Me.InitializeComponent()

            ' >> radpropertygrid-how-to-howto-reload-data-block_1-vb
            radPropertyGrid.ReloadData()
            ' << radpropertygrid-how-to-howto-reload-data-block_1-vb
        End Sub


    End Class
End Namespace
