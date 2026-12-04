Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class GettingStartedWindow
        Inherits Window

        ' >> radcardview-getting-started-example_1_creating_card_model-vb
        Public Class CardInfo
            Public Property Header As String
            Public Property Name As String
            Public Property Number As Integer
        End Class
        ' << radcardview-getting-started-example_1_creating_card_model-vb

        ' >> radcardview-getting-started-example_3_populating_the_control_with_data-vb
        Public Sub New()
            Me.InitializeComponent()
            Dim source = New ObservableCollection(Of CardInfo)()
            For i = 0 To 5
                source.Add(New CardInfo() With {
                    .Header = "Card " & i.ToString(),
                    .Name = "Name " & i.ToString(),
                    .Number = i
                })
            Next
            Me.cardView.ItemsSource = source
        End Sub
        ' << radcardview-getting-started-example_3_populating_the_control_with_data-vb
    End Class
End Namespace
