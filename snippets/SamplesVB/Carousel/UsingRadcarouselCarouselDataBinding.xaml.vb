Imports System
Imports System.Windows
Imports System.Data

Namespace WpfApplication.SamplesCS.Carousel
    Public Partial Class UsingRadcarouselCarouselDataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radcarousel-using-radcarousel-carousel-data-binding-example_1_setting_radcarousel_s_itemssource-vb
            Dim dataTable = GetDataTable()
            Me.RadCarousel1.ItemsSource = dataTable
            ' << radcarousel-using-radcarousel-carousel-data-binding-example_1_setting_radcarousel_s_itemssource-vb

            ' >> radcarousel-using-radcarousel-carousel-data-binding-example_2_providing_a_dataset_as_an_itemssource-vb
            Dim dataSet = dataTable.DataSet
            Me.RadCarousel1.ItemsSource = dataSet
            ' << radcarousel-using-radcarousel-carousel-data-binding-example_2_providing_a_dataset_as_an_itemssource-vb
        End Sub

        Private Function GetDataTable() As DataTable
            Throw New NotImplementedException()
        End Function
    End Class

End Namespace
