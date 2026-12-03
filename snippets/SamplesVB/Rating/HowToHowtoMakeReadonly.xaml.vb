Imports System.Windows

Namespace WpfApplication.SamplesCS.Rating
    Public Partial Class HowToHowtoMakeReadonly
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block3Method()
            ' >> radrating-how-to-howto-make-readonly-block_4-vb
            Me.radRating.IsReadOnly = True
            ' << radrating-how-to-howto-make-readonly-block_4-vb
        End Sub
    End Class
End Namespace
