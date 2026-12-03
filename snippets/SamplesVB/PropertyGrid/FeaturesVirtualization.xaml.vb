Imports System.Windows

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesVirtualization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-virtualization-block_2-vb
            Me.propertyGrid1.Item = GetVeryLargeDataSource()
            ' << radpropertygrid-features-virtualization-block_2-vb
        End Sub
        Private Function GetVeryLargeDataSource() As Object
            Return "asd"
        End Function


    End Class
End Namespace
