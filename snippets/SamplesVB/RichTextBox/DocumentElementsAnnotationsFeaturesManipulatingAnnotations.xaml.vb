Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsAnnotationsFeaturesManipulatingAnnotations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Interface IDummyInterface
            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_1-vb
            ''' <summary>
            ''' Determines whether the document contains annotation markers of type T.
            ''' </summary>
            Function ContainsAnnotationMarkersOfType(Of T As AnnotationMarkerBase)() As Boolean

            ''' <summary>
            ''' Gets all annotation markers of type T in the document.
            ''' </summary>
            Function GetAnnotationMarkersOfType(Of T As AnnotationMarkerBase)() As IEnumerable(Of T)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_1-vb

            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_3-vb
            ''' <summary>
            ''' Determines whether the specified inline is in annotation range of type TRangeStart.
            ''' </summary>
            ''' <paramname="inline">The inline.</param>
            ''' <paramname="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            Function IsInAnnotationRange(Of TRangeStart As AnnotationRangeStart)(inline As Inline, Optional inclusive As Boolean = False) As Boolean

            ''' <summary>
            ''' Gets the annotation ranges of type TRangeStart surrounding an inline.
            ''' </summary>
            ''' <paramname="inline">The inline.</param>
            ''' <paramname="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            Function GetContainingAnnotationRanges(Of TRangeStart As AnnotationRangeStart)(inline As Inline, Optional inclusive As Boolean = False) As IEnumerable(Of TRangeStart)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_3-vb

            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_4-vb
            ''' <summary>
            ''' Determines whether the specified inline is in annotation range of type TRangeStart that matches a condition.
            ''' </summary>
            ''' <paramname="inline">The inline.</param>
            ''' <paramname="filter">The filter.</param>
            ''' <paramname="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            Function IsInAnnotationRange(Of TRangeStart As AnnotationRangeStart)(inline As Inline, filter As Predicate(Of TRangeStart), Optional inclusive As Boolean = False) As Boolean

            ''' <summary>
            ''' Gets the annotation ranges of type TRangeStart surrounding an inline that match a condition.
            ''' </summary>
            ''' <paramname="inline">The inline.</param>
            ''' <paramname="filter">The filter.</param>
            ''' <paramname="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            Function GetContainingAnnotationRanges(Of TRangeStart As AnnotationRangeStart)(inline As Inline, filter As Predicate(Of TRangeStart), Optional inclusive As Boolean = False) As IEnumerable(Of TRangeStart)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_4-vb

            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_5-vb
            ''' <summary>
            ''' Inserts an annotation range.
            ''' </summary>
            ''' <paramname="rangeStart">The annotation range start.</param>
            ''' <paramname="rangeEnd">The annotation range end.</param>
            Sub InsertAnnotationRange(rangeStart As AnnotationRangeStart, rangeEnd As AnnotationRangeEnd)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_5-vb

            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_6-vb
            ''' <summary>
            ''' Deletes an annotation range.
            ''' </summary>
            ''' <paramname="rangeStart">The start of the range that is to be deleted.</param>
            Sub DeleteAnnotationRange(rangeStart As AnnotationRangeStart)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_6-vb

            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_8-vb
            ''' <summary>
            ''' Splits an annotation range at the caret position, resulting in two new ranges.
            ''' </summary>
            ''' <paramname="rangeStart">The annotation range start to be split.</param>
            Sub SplitAnnotationRange(rangeStart As AnnotationRangeStart)

            ''' <summary>
            ''' Splits an annotation range at the specified position, resulting in two new ranges.
            ''' </summary>
            ''' <paramname="rangeStart">The annotation range start to be split.</param>
            ''' <paramname="position">The position where the range start should be split.</param>
            Sub SplitAnnotationRange(rangeStart As AnnotationRangeStart, position As DocumentPosition)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_8-vb
        End Interface

        Private editor As RadRichTextBox = New RadRichTextBox()

        Private Sub DeleteRange(start As AnnotationRangeStart)
            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_7-vb
            editor.Document.Selection.SelectAnnotationRange(start)
            editor.Delete(False)
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_7-vb
        End Sub

        Private Sub GetCurrentInline()
            ' >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_2-vb
            Dim currentInline As Inline = editor.Document.CaretPosition.GetCurrentInline()
            ' << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_2-vb
        End Sub
    End Class
End Namespace
