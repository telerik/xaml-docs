Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesSectionColumns
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetEqualColumns(section As Section)
            ' >> radrichtextbox-features-section-columns-block_1-vb
            Dim sectionColumnCollection As SectionColumnCollection = New SectionColumnCollection(2, 75, True)
            ' << radrichtextbox-features-section-columns-block_1-vb

            ' >> radrichtextbox-features-section-columns-block_2-vb
            section.Columns = sectionColumnCollection
            ' << radrichtextbox-features-section-columns-block_2-vb
        End Sub

        Private Sub SetCustomColumns(section As Section)
            ' >> radrichtextbox-features-section-columns-block_3-vb

            Dim columns As IEnumerable(Of SectionColumn) = New List(Of SectionColumn)() From {
            New SectionColumn(100, 5),
            New SectionColumn(200, 10),
            New SectionColumn(300, 15)
        }

            Dim sectionColumnCollection As SectionColumnCollection = New SectionColumnCollection(columns)
            section.Columns = sectionColumnCollection
            ' << radrichtextbox-features-section-columns-block_3-vb
        End Sub

        Private Sub ChangeColumns(editor As RadRichTextBox)
            ' >> radrichtextbox-features-section-columns-block_4-vb
            editor.ChangeSectionColumns(SectionColumnsLayout.Left)
            ' << radrichtextbox-features-section-columns-block_4-vb
        End Sub

    End Class
End Namespace
