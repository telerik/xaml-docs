Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Pivot.Core
Imports Telerik.Windows.Controls.Pivot
Imports System.Windows.Data
Imports System

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class StylesAndTemplatesTemplatingCells
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radpivotgrid-styles-and-templates-templating-cells-block_3-vb
    Public Class CellTemplateSelector
        Inherits DataTemplateSelector
        Public Property RedTemplate As DataTemplate
        Public Property GreenTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim cellAggregate = TryCast(item, CellAggregateValue)

            If cellAggregate IsNot Nothing Then
                Dim description = TryCast(cellAggregate.Description, PropertyAggregateDescription)

                If Equals(description.PropertyName, "Net") AndAlso cellAggregate.RowGroup.Type = GroupType.BottomLevel AndAlso cellAggregate.ColumnGroup.Type = GroupType.BottomLevel Then
                    If Convert.ToDouble(cellAggregate.Value) > 1000R Then
                        Return GreenTemplate
                    Else
                        Return RedTemplate
                    End If
                End If
            End If

            Return MyBase.SelectTemplate(item, container)
        End Function
    End Class
    ' << radpivotgrid-styles-and-templates-templating-cells-block_3-vb

    ' >> radpivotgrid-styles-and-templates-templating-cells-block_7-vb
    Public Class HeaderTemplateSelector
        Inherits DataTemplateSelector
        Public Property ProductTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim element As FrameworkElement = TryCast(container, FrameworkElement)
            Dim data As GroupData = TryCast(element.DataContext, GroupData)
            Dim pgd As PropertyGroupDescriptionBase = TryCast(data.GroupDescription, PropertyGroupDescriptionBase)

            If pgd IsNot Nothing AndAlso Equals(pgd.PropertyName, "Product") Then
                Return ProductTemplate
            End If

            Return MyBase.SelectTemplate(item, container)
        End Function
    End Class
    ' << radpivotgrid-styles-and-templates-templating-cells-block_7-vb

    ' >> radpivotgrid-styles-and-templates-templating-cells-block_10-vb
    Public Class ProductToImageConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim product = System.Convert.ToString(value)
            Return String.Format("/CustomHeaderTemplate;component/ProductImages/{0}.png", product)
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radpivotgrid-styles-and-templates-templating-cells-block_10-vb
End Namespace
