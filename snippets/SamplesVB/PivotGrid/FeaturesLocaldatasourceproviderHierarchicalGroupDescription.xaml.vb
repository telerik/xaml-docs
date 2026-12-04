Imports System.Windows

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderHierarchicalGroupDescription
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpivotgrid-features-localdatasourceprovider-hierarchical-group-description-block_1-vb
        Public Class Order
            Public Property Customer As Customer
            Public Property Product As String
            Public Property Quantity As Integer
            Public Property Promotion As String
            Public Property [Date] As Date
        End Class

        Public Class Customer
            Public Property FirstName As String
            Public Property LastName As String
            Public Property Company As Company
        End Class

        Public Class Company
            Public Property Name As String
            Public Property Industry As String
        End Class
        ' << radpivotgrid-features-localdatasourceprovider-hierarchical-group-description-block_1-vb

    End Class
End Namespace
