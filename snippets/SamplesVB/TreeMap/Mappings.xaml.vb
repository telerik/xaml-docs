Imports System.Windows
Imports Telerik.Windows.Controls.TreeMap
Imports System.Windows.Media
Imports System.IO

Namespace WpfApplication.SamplesCS.TreeMap
    Public Partial Class Mappings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreemap-mappings-block_2-vb
        Public Class FileCustomMapping
            Inherits CustomMapping
            Protected Overrides Sub Apply(treemapItem As RadTreeMapItem, dataItem As Object)
                If TypeOf dataItem Is File Then
                    treemapItem.Background = New SolidColorBrush(Colors.Red)
                Else
                    treemapItem.Background = New SolidColorBrush(Colors.Blue)
                End If
            End Sub

            Protected Overrides Sub Clear(treemapItem As RadTreeMapItem, dataItem As Object)
                treemapItem.ClearValue(BackgroundProperty)
            End Sub
        End Class
        ' << radtreemap-mappings-block_2-vb

    End Class
End Namespace
