Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Linq

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerColorizer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-information-layer-colorizer-block_9-vb
        Private Sub ColorMeasureScale_PrepareCompleted(sender As Object, e As ShapeColorizerEventArgs)
            Dim scale As ColorMeasureScale = TryCast(sender, ColorMeasureScale)
            If scale IsNot Nothing Then
                'this lines of code modify the second last item and remove the last item.
                scale.RangeCollection(scale.RangeCollection.Count - 2).MaxValue = Enumerable.Last(scale.RangeCollection).MaxValue
                scale.RangeCollection.Remove(scale.RangeCollection.Last())
            End If
        End Sub
        ' << radmap-features-information-layer-colorizer-block_9-vb

    End Class
End Namespace
