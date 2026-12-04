Imports System.Windows
Imports System.Collections.ObjectModel
Imports System
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.PanelBar
    Public Partial Class HowtoDisplayHierarchicalData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpanelbar-howto-display-hierarchical-data-block_5-vb
            Me.radPanelBar.ItemsSource = MyViewModel.GenerateItems()
            ' << radpanelbar-howto-display-hierarchical-data-block_5-vb
        End Sub



        Public Class MyViewModel
            Public Sub New()
                RelatedItems = New ObservableCollection(Of Object)()
            End Sub
            Public Property Title As String
            Public Property DateCreated As Date
            Public Property Price As Double
            Public Property RelatedItems As IList(Of Object)
            ' >> radpanelbar-howto-display-hierarchical-data-block_2-vb
            Public Shared Function GenerateItems() As IList(Of Object)
                Dim result = New ObservableCollection(Of Object)()
                For Each num In Enumerable.Range(1, 5)
                    Dim item = New MyViewModel()
                    item.DateCreated = Date.Today.AddDays(-num Mod 15)
                    item.Price = num * 100 + Convert.ToDouble(num) / 100
                    item.Title = String.Format("Item {0}", num)
                    For i = 0 To 4
                        Dim child = New MyViewModel()
                        child.DateCreated = Date.Today.AddDays(-num Mod 5 - i)
                        child.Price = num * 100 + Convert.ToDouble(num + i) / 100
                        child.Title = String.Format("Item {0}.{1}", num, i)
                        item.RelatedItems.Add(child)
                    Next
                    result.Add(item)
                Next
                Return result
            End Function
            ' << radpanelbar-howto-display-hierarchical-data-block_2-vb

        End Class


    End Class
    Friend Class WrapperClass
        ' >> radpanelbar-howto-display-hierarchical-data-block_1-vb
        Public Class MyViewModel
            Public Sub New()
                RelatedItems = New ObservableCollection(Of Object)()
            End Sub
            Public Property Title As String
            Public Property DateCreated As Date
            Public Property Price As Double
            Public Property RelatedItems As IList(Of Object)
        End Class
        ' << radpanelbar-howto-display-hierarchical-data-block_1-vb
    End Class
End Namespace
