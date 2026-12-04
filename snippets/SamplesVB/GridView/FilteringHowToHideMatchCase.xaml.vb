Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Filtering.Editors
Imports System.Windows.Controls.Primitives
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHideMatchCase
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-hide-match-case-block_1-vb
        Private Sub gridView_FieldFilterEditorCreated2(sender As Object, e As Telerik.Windows.Controls.GridView.EditorCreatedEventArgs)
            'get the StringFilterEditor in your RadGridView
            Dim stringFilterEditor = TryCast(e.Editor, StringFilterEditor)
            If stringFilterEditor IsNot Nothing Then
                stringFilterEditor.MatchCaseVisibility = Visibility.Hidden
            End If
        End Sub
        ' << radgridview-filtering-how-to-hide-match-case-block_1-vb

        ' >> radgridview-filtering-how-to-hide-match-case-block_2-vb
        Private Sub gridView_FieldFilterEditorCreated(sender As Object, e As Telerik.Windows.Controls.GridView.EditorCreatedEventArgs)
            'get the StringFilterEditor in your RadGridView
            Dim stringFilterEditor = TryCast(e.Editor, StringFilterEditor)
            If stringFilterEditor IsNot Nothing Then
                AddHandler stringFilterEditor.Loaded, New RoutedEventHandler(AddressOf stringFilterEditor_Loaded)
            End If
        End Sub

        Private Sub stringFilterEditor_Loaded(sender As Object, e As RoutedEventArgs)
            'Hide the Match case toogle button in its Loaded event
            Enumerable.FirstOrDefault(CType(sender, StringFilterEditor).ChildrenOfType(Of ToggleButton)).Visibility = Visibility.Collapsed
        End Sub
        ' << radgridview-filtering-how-to-hide-match-case-block_2-vb
    End Class
End Namespace
