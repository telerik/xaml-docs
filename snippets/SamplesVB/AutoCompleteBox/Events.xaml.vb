Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class Events
        Inherits Window

        Private autoCompleteBox As RadAutoCompleteBox = New RadAutoCompleteBox()

        ' >> radautocompletebox-events-example_1_modify_the_collection_with_the_found_results_from_the_event_arguments-vb
        Public Sub New()
            Me.InitializeComponent()

            Dim source = New List(Of ItemInfo)()
            For i = 0 To 99999
                source.Add(New ItemInfo() With {
                    .Id = i
                })
            Next
            autoCompleteBox.ItemsSource = source
            Dim behavior = New AsyncFilteringBehavior()
            AddHandler behavior.ItemsFound, AddressOf Behavior_ItemsFound
            autoCompleteBox.FilteringBehavior = behavior
        End Sub

        Private Sub Behavior_ItemsFound(sender As Object, e As Primitives.AsyncItemSearchEventArgs)
            Dim result = CType(e.Result, List(Of Object))
            Dim orderedResult = result.OfType(Of ItemInfo)().OrderByDescending(Function(x) x.Id).ToList()
            result.Clear()
            For Each item In orderedResult
                result.Add(item)
            Next
        End Sub
        ' << radautocompletebox-events-example_1_modify_the_collection_with_the_found_results_from_the_event_arguments-vb

        Private Class ItemInfo
            Private _Id As Integer

            Public Property Id As Integer
                Get
                    Return _Id
                End Get
                Friend Set(value As Integer)
                    _Id = value
                End Set
            End Property
        End Class
    End Class
End Namespace
