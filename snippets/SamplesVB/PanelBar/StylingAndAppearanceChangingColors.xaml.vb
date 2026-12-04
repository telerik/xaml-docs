Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.PanelBar
    Public Partial Class StylingAndAppearanceChangingColors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpanelbar-styling-and-appearance-changing-colors-block_2-vb
            Dim myPanelBar As RadPanelBar = New RadPanelBar() With {
    .Background = New SolidColorBrush(Color.FromArgb(&HFF, &HBA, &HDD, &H27))
}
            ' << radpanelbar-styling-and-appearance-changing-colors-block_2-vb

            ' >> radpanelbar-styling-and-appearance-changing-colors-block_4-vb
            myPanelBar.Foreground = New SolidColorBrush(Colors.Red)
            ' << radpanelbar-styling-and-appearance-changing-colors-block_4-vb

            ' >> radpanelbar-styling-and-appearance-changing-colors-block_6-vb
            myPanelBar.BorderThickness = New Thickness(2)
            myPanelBar.BorderBrush = New SolidColorBrush(Colors.Red)
            ' << radpanelbar-styling-and-appearance-changing-colors-block_6-vb
        End Sub



    End Class
End Namespace
