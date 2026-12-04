Imports System.Windows

Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsAnnotationsFeaturesCustomAnnotations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class CustomRangeStart
            Inherits AnnotationRangeStart
            Public Overrides ReadOnly Property SkipPositionBefore As Boolean
                Get
                    Return True
                End Get
            End Property

            ' >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_1-vb
            Protected Overrides Function CreateNewElementInstance() As DocumentElement
                Return New CustomRangeStart()
            End Function

            Protected Overrides Sub CopyContentFromOverride(fromElement As DocumentElement)
            End Sub
            ' << radrichtextbox-document-elements-annotations-features-custom-annotations-block_1-vb
        End Class

        Public Partial Class CustomRangeEnd
            Inherits AnnotationRangeEnd
            Public Overrides ReadOnly Property SkipPositionBefore As Boolean
                Get
                    Return False
                End Get
            End Property

            Protected Overrides Function CreateNewElementInstance() As DocumentElement
                Return New CustomRangeEnd()
            End Function

            Protected Overrides Sub CopyContentFromOverride(fromElement As DocumentElement)
            End Sub

            ' >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_2-vb
            Protected Overrides Function CreateRangeStartInstance() As AnnotationRangeStart
                Return New CustomRangeStart()
            End Function
            ' << radrichtextbox-document-elements-annotations-features-custom-annotations-block_2-vb
        End Class

        Public Partial Class CustomRangeStart
            Inherits AnnotationRangeStart
            ' >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_3-vb
            Protected Overrides Sub CopyPropertiesFromOverride(fromElement As DocumentElement)
                MyBase.CopyPropertiesFromOverride(fromElement)
                Name = CType(fromElement, CustomRangeStart).Name
            End Sub
            ' << radrichtextbox-document-elements-annotations-features-custom-annotations-block_3-vb

            ' >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_4-vb
            Public Overrides ReadOnly Property DeleteBehavior As AnnotationMarkerDeleteBehavior
                Get
                    Return AnnotationMarkerDeleteBehavior.SelectAnnotation
                End Get
            End Property

            Public Overrides ReadOnly Property BackspaceBehavior As AnnotationMarkerDeleteBehavior
                Get
                    Return AnnotationMarkerDeleteBehavior.SelectAnnotation
                End Get
            End Property

            Public Overrides ReadOnly Property DeleteSelectedBehavior As AnnotationMarkerDeleteBehavior
                Get
                    Return AnnotationMarkerDeleteBehavior.RemoveAnnotation
                End Get
            End Property
            ' << radrichtextbox-document-elements-annotations-features-custom-annotations-block_4-vb
        End Class

        Public Partial Class CustomRangeEnd
            Inherits AnnotationRangeEnd
            ' >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_5-vb
            Public Overrides ReadOnly Property DeleteBehavior As AnnotationMarkerDeleteBehavior
                Get
                    Return AnnotationMarkerDeleteBehavior.PreserveAnnotation
                End Get
            End Property

            Public Overrides ReadOnly Property BackspaceBehavior As AnnotationMarkerDeleteBehavior
                Get
                    Return AnnotationMarkerDeleteBehavior.RemoveAnnotation
                End Get
            End Property

            Public Overrides ReadOnly Property DeleteSelectedBehavior As AnnotationMarkerDeleteBehavior
                Get
                    Return AnnotationMarkerDeleteBehavior.RemoveAnnotation
                End Get
            End Property
            ' << radrichtextbox-document-elements-annotations-features-custom-annotations-block_5-vb
        End Class

        Public Partial Class CustomRangeStart
            Inherits AnnotationRangeStart
            ' >> radrichtextbox-document-elements-annotations-features-custom-annotations-block_6-vb
            <XamlSerializable>
            Public Property Name As String
            ' << radrichtextbox-document-elements-annotations-features-custom-annotations-block_6-vb
        End Class

    End Class
End Namespace
