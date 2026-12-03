Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesOverviewFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-features-overview-filtering-block_2-vb
            Dim descriptor As FilterDescriptor = New FilterDescriptor()
            descriptor.Member = "Country"
            descriptor.Operator = FilterOperator.IsEqualTo
            descriptor.Value = "Germany"
            Me.radGridView.FilterDescriptors.Add(descriptor)
            ' << radgridview-features-overview-filtering-block_2-vb
        End Sub
    End Class
End Namespace
