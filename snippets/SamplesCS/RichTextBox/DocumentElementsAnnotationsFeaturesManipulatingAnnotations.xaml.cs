using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System;
using Telerik.Windows.Documents;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsAnnotationsFeaturesManipulatingAnnotations : Window
    {
        public DocumentElementsAnnotationsFeaturesManipulatingAnnotations()
        {
            this.InitializeComponent();
        }

        public interface IDummyInterface
        {
            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_1-cs
            /// <summary>
            /// Determines whether the document contains annotation markers of type T.
            /// </summary>
            public bool ContainsAnnotationMarkersOfType<T>()
                where T : AnnotationMarkerBase;

            /// <summary>
            /// Gets all annotation markers of type T in the document.
            /// </summary>
            public IEnumerable<T> GetAnnotationMarkersOfType<T>()
                where T : AnnotationMarkerBase;
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_1-cs

            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_3-cs
            /// <summary>
            /// Determines whether the specified inline is in annotation range of type TRangeStart.
            /// </summary>
            /// <param name="inline">The inline.</param>
            /// <param name="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            public bool IsInAnnotationRange<TRangeStart>(Inline inline, bool inclusive = false)
                where TRangeStart : AnnotationRangeStart;

            /// <summary>
            /// Gets the annotation ranges of type TRangeStart surrounding an inline.
            /// </summary>
            /// <param name="inline">The inline.</param>
            /// <param name="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            public IEnumerable<TRangeStart> GetContainingAnnotationRanges<TRangeStart>(Inline inline, bool inclusive = false)
                where TRangeStart : AnnotationRangeStart;
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_3-cs

            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_4-cs
            /// <summary>
            /// Determines whether the specified inline is in annotation range of type TRangeStart that matches a condition.
            /// </summary>
            /// <param name="inline">The inline.</param>
            /// <param name="filter">The filter.</param>
            /// <param name="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            public bool IsInAnnotationRange<TRangeStart>(Inline inline, Predicate<TRangeStart> filter, bool inclusive = false)
                where TRangeStart : AnnotationRangeStart;

            /// <summary>
            /// Gets the annotation ranges of type TRangeStart surrounding an inline that match a condition.
            /// </summary>
            /// <param name="inline">The inline.</param>
            /// <param name="filter">The filter.</param>
            /// <param name="inclusive">Specifies whether to return the inline itself if it is a TRangeStart.</param>
            public IEnumerable<TRangeStart> GetContainingAnnotationRanges<TRangeStart>(Inline inline, Predicate<TRangeStart> filter, bool inclusive = false)
                where TRangeStart : AnnotationRangeStart;
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_4-cs

            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_5-cs
            /// <summary>
            /// Inserts an annotation range.
            /// </summary>
            /// <param name="rangeStart">The annotation range start.</param>
            /// <param name="rangeEnd">The annotation range end.</param>
            public void InsertAnnotationRange(AnnotationRangeStart rangeStart, AnnotationRangeEnd rangeEnd);
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_5-cs

            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_6-cs
            /// <summary>
            /// Deletes an annotation range.
            /// </summary>
            /// <param name="rangeStart">The start of the range that is to be deleted.</param>
            public void DeleteAnnotationRange(AnnotationRangeStart rangeStart);
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_6-cs

            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_8-cs
            /// <summary>
            /// Splits an annotation range at the caret position, resulting in two new ranges.
            /// </summary>
            /// <param name="rangeStart">The annotation range start to be split.</param>
            public void SplitAnnotationRange(AnnotationRangeStart rangeStart);

            /// <summary>
            /// Splits an annotation range at the specified position, resulting in two new ranges.
            /// </summary>
            /// <param name="rangeStart">The annotation range start to be split.</param>
            /// <param name="position">The position where the range start should be split.</param>
            public void SplitAnnotationRange(AnnotationRangeStart rangeStart, DocumentPosition position);
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_8-cs
        }

        private RadRichTextBox editor = new RadRichTextBox();

        private void DeleteRange(AnnotationRangeStart start)
        {
            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_7-cs
            editor.Document.Selection.SelectAnnotationRange(start);
            editor.Delete(false);
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_7-cs
        }

        private void GetCurrentInline()
        {
            // >> radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_2-cs
            Inline currentInline = this.editor.Document.CaretPosition.GetCurrentInline();
            // << radrichtextbox-document-elements-annotations-features-manipulating-annotations-block_2-cs
        }
    }
}