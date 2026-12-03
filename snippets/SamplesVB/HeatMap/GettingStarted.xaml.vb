Imports System.Windows
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radheatmap-getting-started-example_1_defining_the_model-vb
        Public Class TempInfo
            Public Property Year As Integer
            Public Property Month As String
            Public Property Temperature As Double
        End Class
        ' << radheatmap-getting-started-example_1_defining_the_model-vb

        ' >> radheatmap-getting-started-example_3_creating_the_data_and_setting_the_itemssource-vb
        Private Sub PrepareData()
            Dim year = 2018
            Dim months = New String(5) {"Jan", "Feb", "Mar", "Apr", "May", "Jun"}
            Dim randomNumberGenerator = New Random()

            Dim source = New ObservableCollection(Of TempInfo)()
            For i = 0 To months.Length - 1
                For k = 0 To 5
                    Dim info = New TempInfo() With {
                        .Year = year + k,
                        .Month = months(i),
                        .Temperature = randomNumberGenerator.Next(10, 300)
                    }
                    source.Add(info)
                Next
            Next

            Me.categoricalDefinition.ItemsSource = source
        End Sub
        ' << radheatmap-getting-started-example_3_creating_the_data_and_setting_the_itemssource-vb
    End Class
End Namespace
