Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToDisposingMap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            Dim radMap As RadMap = New RadMap()
            ' >> radmap-how-to-disposing-map-block_1-vb
            radMap.Dispose()
            ' << radmap-how-to-disposing-map-block_1-vb
        End Sub



    End Class
End Namespace
