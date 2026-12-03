Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesWorkingWithRadwindow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WorkWithRadWindow()
            ' >> radwindow-features-working-with-radwindow-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Width = 400
            radWindow.Height = 300
            ' << radwindow-features-working-with-radwindow-block_2-vb

            ' >> radwindow-features-working-with-radwindow-block_4-vb
            radWindow.Show()
            ' << radwindow-features-working-with-radwindow-block_4-vb

            ' >> radwindow-features-working-with-radwindow-block_6-vb
            radWindow.ShowDialog()
            ' << radwindow-features-working-with-radwindow-block_6-vb

            ' >> radwindow-features-working-with-radwindow-block_8-vb
            Dim grid As Grid = New Grid()
            grid.Background = New SolidColorBrush(Color.FromArgb(255, 240, 255, 255))
            radWindow.Content = grid
            ' << radwindow-features-working-with-radwindow-block_8-vb

            ' >> radwindow-features-working-with-radwindow-block_11-vb
            radWindow.ContentTemplate = TryCast(Resources("WindowContentTemplate"), DataTemplate)
            ' << radwindow-features-working-with-radwindow-block_11-vb
        End Sub

    End Class
End Namespace
