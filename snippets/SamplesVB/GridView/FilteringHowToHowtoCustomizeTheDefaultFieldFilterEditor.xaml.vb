Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Filtering.Editors

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoCustomizeTheDefaultFieldFilterEditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_1-vb
        Private Sub OnRadGridViewFieldFilterEditorCreated(sender As Object, e As Telerik.Windows.Controls.GridView.EditorCreatedEventArgs)
            If Equals(e.Column.UniqueName, "HireDate") Then
                Dim picker As RadDateTimePicker = TryCast(e.Editor, RadDateTimePicker)
                If picker IsNot Nothing Then
                    picker.InputMode = InputMode.DateTimePicker
                End If
            End If
        End Sub
        ' << radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_1-vb        

        Public Class DummyClass1
            ' >> radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_2-vb
            Private Sub OnRadGridViewFieldFilterEditorCreated(sender As Object, e As Telerik.Windows.Controls.GridView.EditorCreatedEventArgs)
                Dim stringFilterEditor = TryCast(e.Editor, StringFilterEditor)

                If stringFilterEditor IsNot Nothing Then
                    AddHandler e.Editor.Loaded, Sub(s1, e1)
                                                    Dim textBox = e.Editor.ChildrenOfType(Of TextBox)().[Single]()
                                                    AddHandler textBox.TextChanged, Sub(s2, e2) textBox.GetBindingExpression(TextBox.TextProperty).UpdateSource()
                                                End Sub
                End If
            End Sub
            ' << radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_2-vb
        End Class
    End Class
End Namespace
