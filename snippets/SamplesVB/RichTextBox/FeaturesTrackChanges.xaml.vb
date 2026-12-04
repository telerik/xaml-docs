Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model.Revisions
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesTrackChanges
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureTrackChanges()
            ' >> radrichtextbox-features-track-changes-block_1-vb
            radRichTextBox.IsTrackChangesEnabled = True
            ' << radrichtextbox-features-track-changes-block_1-vb

            ' >> radrichtextbox-features-track-changes-block_2-vb
            radRichTextBox.TrackChangesOptions.Insert.Decoration = RevisionDecoration.ColorOnly
            radRichTextBox.TrackChangesOptions.Insert.ColorOptions = New RevisionColor(Colors.Green)

            radRichTextBox.TrackChangesOptions.Delete.Decoration = RevisionDecoration.Underline
            radRichTextBox.TrackChangesOptions.Delete.ColorOptions = New RevisionColor(Colors.Orange)

            radRichTextBox.TrackChangesOptions.ChangedLinesDecorationColorOptions.ColorOptions = New RevisionColor(Colors.Red)
            ' << radrichtextbox-features-track-changes-block_2-vb

            ' >> radrichtextbox-features-track-changes-block_3-vb
            radRichTextBox.CurrentUser = New UserInfo("Group", "Boby", "Boby", "bobby@telerik.com")
            ' << radrichtextbox-features-track-changes-block_3-vb
        End Sub

        Public Interface IDummyInterface
            ' >> radrichtextbox-features-track-changes-block_4-vb
            Function GoToPreviousRevision() As Revision

            Function GoToNextRevision() As Revision

            Function GetCurrentRevision() As Revision

            Function GetNextRevision() As Revision

            Function GetPreviousRevision() As Revision

            Function GetAllRevisions() As IEnumerable(Of Revision)
            ' << radrichtextbox-features-track-changes-block_4-vb
        End Interface
    End Class
End Namespace
