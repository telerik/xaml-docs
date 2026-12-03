Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.ComponentModel.DataAnnotations

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToPreventColumnAutogenerate
        Inherits Window
        Public Class Player
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-how-to-prevent-column-autogenerate-example_1_using_dataannotations-vb
        Private playersField As ObservableCollection(Of Player)

        <Display(AutoGenerateField:=False)>
        Public ReadOnly Property Players As ObservableCollection(Of Player)
            Get
                If Nothing Is playersField Then
                    playersField = New ObservableCollection(Of Player)()
                End If
                Return playersField
            End Get
        End Property
        ' << radgridview-columns-how-to-prevent-column-autogenerate-example_1_using_dataannotations-vb

        ' >> radgridview-columns-how-to-prevent-column-autogenerate-example_2_canceling_adding_a_column_in_autogeneratingcolumn_event-vb
        Private Sub clubsGrid_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            If Equals(e.Column.UniqueName, "Players") Then
                e.Cancel = True
            End If
        End Sub
        ' << radgridview-columns-how-to-prevent-column-autogenerate-example_2_canceling_adding_a_column_in_autogeneratingcolumn_event-vb
    End Class
End Namespace
