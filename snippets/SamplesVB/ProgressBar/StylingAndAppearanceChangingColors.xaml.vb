Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ProgressBar
    Public Partial Class StylingAndAppearanceChangingColors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetColors()
            ' >> radprogressbar-styling-and-appearance-changing-colors-block_2-vb
            Dim myProgressBar As RadProgressBar = New RadProgressBar()
            ' Set Background directly 
            myProgressBar.Background = New SolidColorBrush(Colors.Yellow)
            ' Set Background using a Style
            Dim myStyle As Style = New Style(GetType(RadProgressBar))
            myStyle.Setters.Add(New Setter(BackgroundProperty, New SolidColorBrush(Colors.Yellow)))
            myProgressBar.Style = myStyle
            ' << radprogressbar-styling-and-appearance-changing-colors-block_2-vb

            ' >> radprogressbar-styling-and-appearance-changing-colors-block_4-vb
            ' Set Foreground directly
            myProgressBar.Foreground = New SolidColorBrush(Colors.Yellow)
            ' Set Foreground using a Style
            Dim myStyle2 As Style = New Style(GetType(RadProgressBar))
            myStyle2.Setters.Add(New Setter(ForegroundProperty, New SolidColorBrush(Colors.Yellow)))
            myProgressBar.Value = 50
            myProgressBar.Style = myStyle2
            ' << radprogressbar-styling-and-appearance-changing-colors-block_4-vb

            ' >> radprogressbar-styling-and-appearance-changing-colors-block_6-vb
            ' Set BorderBrush  directly
            myProgressBar.BorderBrush = New SolidColorBrush(Colors.Red)
            ' Set BorderBrush using a Style
            Dim myStyle3 As Style = New Style(GetType(RadProgressBar))
            myStyle3.Setters.Add(New Setter(BorderBrushProperty, New SolidColorBrush(Colors.Red)))
            myProgressBar.Value = 50
            myProgressBar.Style = myStyle3
            ' << radprogressbar-styling-and-appearance-changing-colors-block_6-vb
        End Sub

    End Class
End Namespace
