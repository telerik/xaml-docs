Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SelectionSelecteditemCurrentitem
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-selection-selecteditem-currentitem-example_2_the_viewmodel_s_selecteditem_property-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Private selectedItemField As Object

            Public Property SelectedItem As Object
                Get
                    Return selectedItemField
                End Get
                Set(value As Object)
                    If value IsNot selectedItemField Then
                        selectedItemField = value
                        OnPropertyChanged("SelectedItem")
                    End If
                End Set
            End Property
        End Class
        ' << radgridview-selection-selecteditem-currentitem-example_2_the_viewmodel_s_selecteditem_property-vb
    End Class
End Namespace
