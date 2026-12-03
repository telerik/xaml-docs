Imports System
Imports System.Collections
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.AutoSuggestBox

Namespace WpfApplication.SamplesCS.AutoSuggestBox
    Public Partial Class Events
        Inherits Window
        Private radAutoSuggestBox As RadAutoCompleteBox = New RadAutoCompleteBox()
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautosuggestbox-events-block_1-vb
        Private Sub RadAutoSuggestBox_TextChanged(sender As Object, e As TextChangedEventArgs)
            If e.Reason = TextChangeReason.UserInput Then
                radAutoSuggestBox.ItemsSource = MyGetFilteredItems(radAutoSuggestBox.SearchText)
            End If
        End Sub
        ' << radautosuggestbox-events-block_1-vb

        Private Function MyGetFilteredItems(text As Object) As IEnumerable
            Throw New NotImplementedException()
        End Function

        ' >> radautosuggestbox-events-block_2-vb
        Private Sub RadAutoSuggestBox_QuerySubmitted(sender As Object, e As QuerySubmittedEventArgs)
        End Sub
        ' << radautosuggestbox-events-block_2-vb

        ' >> radautosuggestbox-events-block_3-vb
        Private Sub RadAutoSuggestBox_SuggestionChosen(sender As Object, e As SuggestionChosenEventArgs)
        End Sub
        ' << radautosuggestbox-events-block_3-vb
    End Class
End Namespace
