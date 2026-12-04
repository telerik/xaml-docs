Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class FeaturesHighlightbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-features-highlightbehavior-creation_of_custom_class-vb
        Public Class MyHighlightBehavior
            Inherits HighlightBehavior
        End Class
        ' << radautocompletebox-features-highlightbehavior-creation_of_custom_class-vb


        Public Class MyHighlightBehavior2
            Inherits HighlightBehavior
            ' >> radautocompletebox-features-highlightbehavior-overriding_findhighlightedindex-vb
            Public Overrides Function FindHighlightedIndex(searchText As String, filteredItems As IList, escapedItems As IEnumerable(Of Object), textSearchPath As String, textSearchMode As TextSearchMode) As Integer
                Dim items = filteredItems.OfType(Of Item)().ToList()
                If items IsNot Nothing Then
                    If items.Any(Function(x) Equals(x.Name, searchText)) Then
                        ' there is an exact match
                        Dim matchedItem = items.First(Function(x) Equals(x.Name, searchText))
                        ' return the index of the matched item
                        Return items.IndexOf(matchedItem)
                    End If
                End If
                ' there isn't exact match
                ' return the index of the last item from the filtered items 
                Return items.Count - 1
            End Function


            ' << radautocompletebox-features-highlightbehavior-overriding_findhighlightedindex-vb
        End Class
        Private Class Item
            Public Property Name As String
        End Class
    End Class
End Namespace
