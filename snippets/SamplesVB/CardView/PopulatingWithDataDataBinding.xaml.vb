Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class MainWindowExample
        Inherits Window
        ' >> radcardview-populating-with-data-data-binding-example_2_setting_the_data_context-vb
        Public Sub New()
            Me.InitializeComponent()
            DataContext = New MainViewModel()
        End Sub
        ' << radcardview-populating-with-data-data-binding-example_2_setting_the_data_context-vb

        ' >> radcardview-populating-with-data-data-binding-example_1_defining_the_model-vb
        Public Class CardInfo
            Public Property Header As String
            Public Property Name As String
            Public Property Number As Integer
            Public Property Category As String
        End Class

        Public Class MainViewModel
            Public Property Items As ObservableCollection(Of CardInfo)
            Public Sub New()
                Dim counter = 0
                Items = New ObservableCollection(Of CardInfo)()
                For g = 0 To 2
                    For i = 0 To 5
                        Items.Add(New CardInfo() With {
    .Header = "Card " & counter.ToString(),
    .Name = "Name " & counter.ToString(),
    .Number = counter,
    .Category = "Category " & g.ToString()
})
                        counter += 1
                    Next
                Next
            End Sub
        End Class
        ' << radcardview-populating-with-data-data-binding-example_1_defining_the_model-vb




    End Class
End Namespace
