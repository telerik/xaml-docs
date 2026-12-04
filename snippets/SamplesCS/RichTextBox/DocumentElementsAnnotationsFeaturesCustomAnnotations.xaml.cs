using Telerik.Windows.Controls;
using System.Windows;

using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsAnnotationsFeaturesCustomAnnotations : Window
    {
        public DocumentElementsAnnotationsFeaturesCustomAnnotations()
        {
            this.InitializeComponent();
        }

        public partial class CustomRangeStart : AnnotationRangeStart
        {
            public override bool SkipPositionBefore => true;

        // >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_1-cs
        protected override DocumentElement CreateNewElementInstance()
        {
            return new CustomRangeStart();
        }

        protected override void CopyContentFromOverride(DocumentElement fromElement)
        {
        }
        // << radrichtextbox-document-elements-annotations-features-custom-annotations-block_1-cs
        }

        public partial class CustomRangeEnd : AnnotationRangeEnd
        {
            public override bool SkipPositionBefore => false;

            protected override DocumentElement CreateNewElementInstance() => new CustomRangeEnd();

            protected override void CopyContentFromOverride(DocumentElement fromElement) { }

        // >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_2-cs
        protected override AnnotationRangeStart CreateRangeStartInstance()
        {
            return new CustomRangeStart();
        }
        // << radrichtextbox-document-elements-annotations-features-custom-annotations-block_2-cs
        }

        public partial class CustomRangeStart : AnnotationRangeStart
        {
        // >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_3-cs
        protected override void CopyPropertiesFromOverride(DocumentElement fromElement)
        {
            base.CopyPropertiesFromOverride(fromElement);
            this.Name = ((CustomRangeStart)fromElement).Name;
        }
        // << radrichtextbox-document-elements-annotations-features-custom-annotations-block_3-cs

        // >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_4-cs
        public override AnnotationMarkerDeleteBehavior DeleteBehavior
        {
            get { return AnnotationMarkerDeleteBehavior.SelectAnnotation; }
        }

        public override AnnotationMarkerDeleteBehavior BackspaceBehavior
        {
            get { return AnnotationMarkerDeleteBehavior.SelectAnnotation; }
        }

        public override AnnotationMarkerDeleteBehavior DeleteSelectedBehavior
        {
            get { return AnnotationMarkerDeleteBehavior.RemoveAnnotation; }
        }
        // << radrichtextbox-document-elements-annotations-features-custom-annotations-block_4-cs
        }

        public partial class CustomRangeEnd : AnnotationRangeEnd
        {
        // >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_5-cs
        public override AnnotationMarkerDeleteBehavior DeleteBehavior
        {
            get { return AnnotationMarkerDeleteBehavior.PreserveAnnotation; }
        }

        public override AnnotationMarkerDeleteBehavior BackspaceBehavior
        {
            get { return AnnotationMarkerDeleteBehavior.RemoveAnnotation; }
        }

        public override AnnotationMarkerDeleteBehavior DeleteSelectedBehavior
        {
            get { return AnnotationMarkerDeleteBehavior.RemoveAnnotation; }
        }
        // << radrichtextbox-document-elements-annotations-features-custom-annotations-block_5-cs
        }

        public partial class CustomRangeStart : AnnotationRangeStart
        {
        // >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_6-cs
        [XamlSerializable]
        public string Name { get; set; }
        // << radrichtextbox-document-elements-annotations-features-custom-annotations-block_6-cs
        }

    }
}