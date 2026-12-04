Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.AIPrompt
    Public Partial Class Suggestions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radaiprompt-suggestions-defining_a_sample_model_and_a_view_model-vb
        Public Class SuggestionItem
            Public Property SuggestionItemName As String
        End Class

        Public Class SuggestionsViewModel
            Public Sub New()
                SuggestionItems = New ObservableCollection(Of SuggestionItem)() From {
    New SuggestionItem() With {
    .SuggestionItemName = "Hello"
},
    New SuggestionItem() With {
    .SuggestionItemName = "World"
}
}
            End Sub

            Public Property SuggestionItems As ObservableCollection(Of SuggestionItem)
        End Class
        ' << radaiprompt-suggestions-defining_a_sample_model_and_a_view_model-vb

    End Class
End Namespace
