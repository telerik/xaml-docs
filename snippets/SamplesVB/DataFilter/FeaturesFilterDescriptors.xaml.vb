Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.DataFilter
    Public Partial Class FeaturesFilterDescriptors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetupFilterDescriptors()
            ' >> raddatafilter-features-filter-descriptors-block_2-vb

            Me.radDataFilter.Source = GetEmployees()
            Me.radDataFilter.FilterDescriptors.Add(New FilterDescriptor("Name", FilterOperator.Contains, "m"))
            ' << raddatafilter-features-filter-descriptors-block_2-vb
        End Sub
    End Class
End Namespace
