Imports System.Globalization
Imports System.Windows
Imports Telerik.Pivot.Queryable

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesQueryabledataproviderCultureSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-queryabledataprovider-culture-support-block_2-vb
            Dim dataProvider = New QueryableDataProvider With {
                .Culture = New CultureInfo("en-US")
            }
            ' << radpivotgrid-features-queryabledataprovider-culture-support-block_2-vb

            ' >> radpivotgrid-features-queryabledataprovider-culture-support-block_3-vb
            Dim provider = TryCast(Resources("QueryableProvider"), QueryableDataProvider)
            Dim source = provider.Source
            provider.Source = Nothing
            provider.Culture = New CultureInfo("fr-FR")
            provider.Source = source
            ' << radpivotgrid-features-queryabledataprovider-culture-support-block_3-vb
        End Sub



    End Class
End Namespace
