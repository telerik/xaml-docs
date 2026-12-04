Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Badge
    Public Partial Class KeyProperties
        Inherits Window
        Private radBadge As RadBadge = New RadBadge()
        Public Sub New()
            Me.InitializeComponent()

            ' >> radbadge-key-properties-block_2-vb
            radBadge.Geometry = GeometryFactory.GetGeometry(GeometryType.Hexagon)
            ' << radbadge-key-properties-block_2-vb
        End Sub


    End Class
End Namespace
