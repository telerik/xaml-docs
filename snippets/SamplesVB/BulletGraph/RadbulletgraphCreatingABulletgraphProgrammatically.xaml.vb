Imports System.Windows

Namespace WpfApplication.SamplesCS.BulletGraph
    Public Partial Class RadbulletgraphCreatingABulletgraphProgrammatically
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' 
#If False Then
        ' >> radbulletgraph-radbulletgraph-creating-a-bulletgraph-programmatically-block_1-vb
        Dim horizontalBulletGraph As RadHorizontalBulletGraph = New RadHorizontalBulletGraph()
        Me.LayoutRoot.Children.Add(horizontalBulletGraph)
        ' << radbulletgraph-radbulletgraph-creating-a-bulletgraph-programmatically-block_1-vb
#End If
        ' 
#If False Then
        ' >> radbulletgraph-radbulletgraph-creating-a-bulletgraph-programmatically-block_2-vb
        horizontalBulletGraph.AutoRange = False
        horizontalBulletGraph.Width = 300
        horizontalBulletGraph.Height = 60
        horizontalBulletGraph.Minimum = 0
        horizontalBulletGraph.Maximum = 100
        horizontalBulletGraph.FeaturedMeasure = 60R
        horizontalBulletGraph.ComparativeMeasure = 65R
        horizontalBulletGraph.ProjectedValue = 75R
        Dim range As QualitativeRange = New QualitativeRange()
        range.Value = 50
        range.Brush = CombineAlphaAndColorInSolidColorBrush(1, "#A8A8A8")
        horizontalBulletGraph.QualitativeRanges.Add(range)
        Dim range1 As QualitativeRange = New QualitativeRange()
        range1.Value = 70
        range1.Brush = CombineAlphaAndColorInSolidColorBrush(1, "#C6C8C8")
        horizontalBulletGraph.QualitativeRanges.Add(range1)
        Dim range2 As QualitativeRange = New QualitativeRange()
        range2.Brush = CombineAlphaAndColorInSolidColorBrush(1, "#E8E8E8")
        horizontalBulletGraph.QualitativeRanges.Add(range2)
        ' << radbulletgraph-radbulletgraph-creating-a-bulletgraph-programmatically-block_2-vb
#End If
        ' 
#If False Then
        ' >> radbulletgraph-radbulletgraph-creating-a-bulletgraph-programmatically-block_3-vb
        Public Sub New()
            InitializeComponent()
            Dim horizontalBulletGraph As RadHorizontalBulletGraph = New RadHorizontalBulletGraph()
            horizontalBulletGraph.AutoRange = False
            horizontalBulletGraph.Width = 300
            horizontalBulletGraph.Height = 60
            horizontalBulletGraph.Minimum = 0
            horizontalBulletGraph.Maximum = 100
            horizontalBulletGraph.FeaturedMeasure = 60R
            horizontalBulletGraph.ComparativeMeasure = 65R
            horizontalBulletGraph.ProjectedValue = 75R
            Dim range As QualitativeRange = New QualitativeRange()
            range.Value = 50
            range.Brush = CombineAlphaAndColorInSolidColorBrush(1, "#A8A8A8")
            horizontalBulletGraph.QualitativeRanges.Add(range)
            Dim range1 As QualitativeRange = New QualitativeRange()
            range1.Value = 70
            range1.Brush = CombineAlphaAndColorInSolidColorBrush(1, "#C6C8C8")
            horizontalBulletGraph.QualitativeRanges.Add(range1)
            Dim range2 As QualitativeRange = New QualitativeRange()
            range2.Brush = CombineAlphaAndColorInSolidColorBrush(1, "#E8E8E8")
            horizontalBulletGraph.QualitativeRanges.Add(range2)
            Me.LayoutRoot.Children.Add(horizontalBulletGraph)
        End Sub

        Protected Shared Function CombineAlphaAndColorInSolidColorBrush(opacity As Double, color As String) As SolidColorBrush
            Dim theAnswer As SolidColorBrush = New SolidColorBrush()
            ' deal with opacity
            If opacity > 1.0 Then opacity = 1.0
            If opacity < 0.0 Then opacity = 0.0
            ' get the hex value of the alpha chanel (opacity):
            Dim a As Byte = Convert.ToInt32(255 * opacity)
            ' deal with the color
            Try
                Dim r As Byte = Convert.ToUInt32(color.Substring(1, 2), 16)
                Dim g As Byte = Convert.ToUInt32(color.Substring(3, 2), 16)
                Dim b As Byte = Convert.ToUInt32(color.Substring(5, 2), 16)
                theAnswer.Color = Color.FromArgb(a, r, g, b)
            Catch
                theAnswer.Color = Color.FromArgb(255, 255, 0, 0)
            End Try

            Return theAnswer
        End Function
        ' << radbulletgraph-radbulletgraph-creating-a-bulletgraph-programmatically-block_3-vb
#End If
        ' 
        ' 
    End Class
End Namespace
