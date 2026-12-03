Imports System.Windows
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderDoublegroupdescription
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-localdatasourceprovider-doublegroupdescription-block_2-vb
            Dim doubleGroupDescription1 As DoubleGroupDescription = New DoubleGroupDescription()
            doubleGroupDescription1.PropertyName = "Quantity"

            Dim doubleGroupDescription2 As DoubleGroupDescription = New DoubleGroupDescription()
            doubleGroupDescription2.PropertyName = "Quantity"
            doubleGroupDescription2.Step = 200

            Dim dataProvider = New LocalDataSourceProvider()
            dataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription1)
            dataProvider.ColumnGroupDescriptions.Add(doubleGroupDescription2)
            ' << radpivotgrid-features-localdatasourceprovider-doublegroupdescription-block_2-vb
        End Sub



    End Class
End Namespace
