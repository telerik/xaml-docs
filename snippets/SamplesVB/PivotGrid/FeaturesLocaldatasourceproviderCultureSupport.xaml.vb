Imports System.Globalization
Imports System.Windows
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderCultureSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-localdatasourceprovider-culture-support-block_2-vb
            Dim dataProvider = New LocalDataSourceProvider With {
                .Culture = New CultureInfo("en-US")
            }
            ' << radpivotgrid-features-localdatasourceprovider-culture-support-block_2-vb

            ' >> radpivotgrid-features-localdatasourceprovider-culture-support-block_4-vb
            Dim provider = TryCast(Resources("LocalDataProvider"), LocalDataSourceProvider)
            Dim itemsSource = provider.ItemsSource
            provider.ItemsSource = Nothing
            provider.Culture = New CultureInfo("fr-FR")
            provider.ItemsSource = itemsSource
            ' << radpivotgrid-features-localdatasourceprovider-culture-support-block_4-vb
        End Sub



    End Class
End Namespace
