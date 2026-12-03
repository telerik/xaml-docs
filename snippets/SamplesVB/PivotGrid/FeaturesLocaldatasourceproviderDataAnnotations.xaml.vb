Imports System.Windows
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderDataAnnotations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_1-vb
        Public Class Order
            Public Property [Date] As Date
            Public Property Product As String
            Public Property Quantity As Integer
            Public Property Net As Double
            Public Property Promotion As String
            Public Property Advertisement As String
        End Class
        ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_1-vb

        Public Class OrderBlock2
            ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_2-vb
            'Rename the Date property to Month in the UI
            <Display(Name:="Month")>
            Public Property [Date] As Date

            'Hide Product from the UI
            <Display(AutoGenerateField:=False)>
            Public Property Product As String
            ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_2-vb
        End Class

        Public Class OrderBlock3
            ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_3-vb
            'Hide Product from the UI
            <Browsable(False)>
            Public Property Product As String
            ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_3-vb
        End Class

        Public Class OrderBlock4
            ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_4-vb
            'Rename the Date property to Month in the UI
            <DisplayName("Month")>
            Public Property [Date] As Date
            ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_4-vb
        End Class

        Public Class OrderBlock5
            ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_5-vb
            'Rename the Date property to Month in the UI
            <Display(Name:="Month")>
            Public Property [Date] As Date

            'Hide Product from the UI
            <Display(AutoGenerateField:=False)>
            Public Property Product As String
            ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_5-vb
        End Class

        Public Class OrderBlock6
            ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_6-vb
            'Hide Product from the UI
            <Browsable(False)>
            Public Property Product As String
            ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_6-vb
        End Class

        ' >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_7-vb
        Public Class OrderAnnotated
            'Rename the Date property to Month in the UI
            <Display(Name:="Month")>
            Public Property [Date] As Date

            Public Property Product As String

            'Hide Quantiy from the UI
            <Display(AutoGenerateField:=False)>
            Public Property Quantity As Integer

            Public Property Net As Double

            Public Property Promotion As String

            'Hide Product from the UI
            <Browsable(False)>
            Public Property Advertisement As String
        End Class
        ' << radpivotgrid-features-localdatasourceprovider-data-annotations-block_7-vb

    End Class
End Namespace
