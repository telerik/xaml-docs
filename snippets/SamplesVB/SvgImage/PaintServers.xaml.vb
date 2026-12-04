Imports System.Windows
Imports System.Collections.Generic
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.SvgImage
    Public Partial Class PaintServers
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radsvgimage-paint-servers-block_2-vb
    Public Class CustomDictionary
        Inherits Dictionary(Of String, Brush)
    End Class
    ' << radsvgimage-paint-servers-block_2-vb
End Namespace
