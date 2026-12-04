Imports System.Windows

Namespace WpfApplication.SamplesCS.ColorPicker
    Public Partial Class HowtoUseIsrecentcolorsactive
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcolorpicker-howto-use-isrecentcolorsactive-block_3-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Me.xColorPicker.IsDropDownOpen = False
            Me.xExpander.Opacity = 1
            Me.xExpander.IsExpanded = True
        End Sub
        ' << radcolorpicker-howto-use-isrecentcolorsactive-block_3-vb

        ' >> radcolorpicker-howto-use-isrecentcolorsactive-block_4-vb
        Private Sub OK_RadButton_Click(sender As Object, e As RoutedEventArgs)
            Me.xColorPicker.SelectedColor = Me.xColorEditor.SelectedColor
            Me.xExpander.IsExpanded = False
            Me.xExpander.Opacity = 0
            Me.xColorPicker.IsDropDownOpen = True
        End Sub
        ' << radcolorpicker-howto-use-isrecentcolorsactive-block_4-vb
    End Class
End Namespace
