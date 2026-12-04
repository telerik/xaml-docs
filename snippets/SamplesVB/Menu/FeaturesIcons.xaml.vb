Imports System.Windows
Imports System
Imports System.Windows.Controls
Imports System.Windows.Media.Imaging

Namespace WpfApplication.SamplesCS.Menu
    Public Partial Class FeaturesIcons
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmenu-features-icons-block_2-vb
        Public Class MenuItem
            '...

            Public Property IconUrl As Uri

            Public ReadOnly Property Icon As Image
                Get
                    Return New Image() With {
    .Source = New BitmapImage(IconUrl)
}
                End Get
            End Property

            '...
        End Class
        ' << radmenu-features-icons-block_2-vb

    End Class
End Namespace
