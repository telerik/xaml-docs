Imports System.Windows
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesCaret
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-features-caret-block_1-vb
        Public Class MyCaret
            Inherits Caret
            Public Sub New()
                MyBase.New()
                EnableAsynchronousTextInsertion = False
            End Sub
        End Class
        ' << radrichtextbox-features-caret-block_1-vb

        ' >> radrichtextbox-features-caret-block_2-vb
        Public Class MyCaretFactory
            Implements ICaretFactory
            Public Function CreateCaret() As Caret Implements ICaretFactory.CreateCaret
                Return New MyCaret()
            End Function
        End Class
        ' << radrichtextbox-features-caret-block_2-vb

    End Class
End Namespace
