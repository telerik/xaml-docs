Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.AutoCompleteBox
    Public Partial Class FeaturesFilteringbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-vb
        Public Class MyCustomFilteringBehavior
            Inherits FilteringBehavior
        End Class
        ' << radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-vb


    End Class

    ' >> radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-vb
    Public Class MyCustomFilteringBehavior
        Inherits FilteringBehavior
        Public Overrides Function FindMatchingItems(searchText As String, items As IList, escapedItems As IEnumerable(Of Object), textSearchPath As String, textSearchMode As TextSearchMode) As IEnumerable(Of Object)
            Dim result = TryCast(MyBase.FindMatchingItems(searchText, items, escapedItems, textSearchPath, textSearchMode), IEnumerable(Of Object))

            If String.IsNullOrEmpty(searchText) OrElse Not result.Any() Then
                Return CType(items, IEnumerable(Of Object)).Where(Function(x) Not escapedItems.Contains(x))
            End If
            Return result
        End Function
    End Class
    ' << radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-vb
End Namespace
