Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Windows.Data
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Controls
Imports System.Windows.Media
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataHowToHowtoCreateCustomEditor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Public Class DummyGridViewColumn
            Inherits GridViewDataColumn
            ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_9_overriding_the_updatesourcewitheditorvalue_method-vb
            Public Overrides Function UpdateSourceWithEditorValue(gridViewCell As GridViewCell) As IList(Of String)
                Dim errors As List(Of String) = New List(Of String)()
                Dim editor As RadColorPicker = TryCast(gridViewCell.GetEditingElement(), RadColorPicker)
                Dim bindingExpression As BindingExpression = TryCast(editor.ReadLocalValue(RadColorPicker.SelectedColorProperty), BindingExpression)
                If bindingExpression IsNot Nothing Then
                    bindingExpression.UpdateSource()
                    For Each [error] In Validation.GetErrors(editor)
                        errors.Add([error].ErrorContent.ToString())
                    Next
                End If
                Return errors.ToList()
            End Function
            ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_9_overriding_the_updatesourcewitheditorvalue_method-vb

            ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_10_overriding_the_getnewvaluefromeditor_method-vb
            Public Overrides Function GetNewValueFromEditor(editor As Object) As Object
                Dim colorPicker As RadColorPicker = TryCast(editor, RadColorPicker)
                If colorPicker IsNot Nothing Then
                    Return colorPicker.SelectedColor
                Else
                    Return Nothing
                End If
            End Function
            ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_10_overriding_the_getnewvaluefromeditor_method-vb
            ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_4_overriding_the_createcelleditelement_method-vb
            Public Overrides Function CreateCellEditElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
                Dim cellEditElement = New RadColorPicker()

                BindingTarget = RadColorPicker.SelectedColorProperty

                cellEditElement.MainPalette = MainPalette

                Dim valueBinding As Binding = CreateValueBinding()

                cellEditElement.SetBinding(RadColorPicker.SelectedColorProperty, valueBinding)

                Return TryCast(cellEditElement, FrameworkElement)
            End Function
            ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_4_overriding_the_createcelleditelement_method-vb

            ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_5_the_createvaluebinding_method-vb
            Private Function CreateValueBinding() As Binding
                Dim valueBinding As Binding = New Binding()
                valueBinding.Mode = BindingMode.TwoWay
                valueBinding.NotifyOnValidationError = True
                valueBinding.ValidatesOnExceptions = True
                valueBinding.UpdateSourceTrigger = UpdateSourceTrigger.Explicit
                valueBinding.Path = New PropertyPath(DataMemberBinding.Path.Path)
                Return valueBinding
            End Function
            ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_5_the_createvaluebinding_method-vb

            ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_6_overriding_the_copypropertiesfrom_method-vb
            Public Overrides Sub CopyPropertiesFrom(source As Telerik.Windows.Controls.GridViewColumn)
                MyBase.CopyPropertiesFrom(source)
                Dim radColorPickerColumn = TryCast(source, RadColorPickerColumn)
                If radColorPickerColumn IsNot Nothing Then
                    MainPalette = radColorPickerColumn.MainPalette
                End If
            End Sub

            Public Property MainPalette As ColorPreset
                Get
                    Return GetValue(MainPaletteProperty)
                End Get
                Set(value As ColorPreset)
                    SetValue(MainPaletteProperty, value)
                End Set
            End Property

            Public Shared ReadOnly MainPaletteProperty As DependencyProperty = DependencyProperty.Register("MainPalette", GetType(ColorPreset), GetType(RadColorPickerColumn), New PropertyMetadata(Nothing))
            ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_6_overriding_the_copypropertiesfrom_method-vb

        End Class

        ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_7_the_final_radcolorpickercolumn_class-vb
        Public Class RadColorPickerColumn
            Inherits GridViewBoundColumnBase
            Public Overrides Function CreateCellElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
                Dim cellElement As Border = New Border()
                Dim valueBinding = New Binding(DataMemberBinding.Path.Path) With {
    .Mode = BindingMode.OneTime,
    .Converter = New ColorToBrushConverter()
}
                cellElement.SetBinding(Border.BackgroundProperty, valueBinding)
                cellElement.Width = 45
                cellElement.Height = 20
                cellElement.CornerRadius = New CornerRadius(5)
                Return cellElement
            End Function
            Public Overrides Function CreateCellEditElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
                Dim cellEditElement = New RadColorPicker()
                BindingTarget = RadColorPicker.SelectedColorProperty
                cellEditElement.MainPalette = MainPalette
                Dim valueBinding As Binding = CreateValueBinding()
                cellEditElement.SetBinding(RadColorPicker.SelectedColorProperty, valueBinding)
                Return TryCast(cellEditElement, FrameworkElement)
            End Function
            Private Function CreateValueBinding() As Binding
                Dim valueBinding As Binding = New Binding()
                valueBinding.Mode = BindingMode.TwoWay
                valueBinding.NotifyOnValidationError = True
                valueBinding.ValidatesOnExceptions = True
                valueBinding.UpdateSourceTrigger = UpdateSourceTrigger.Explicit
                valueBinding.Path = New PropertyPath(DataMemberBinding.Path.Path)
                Return valueBinding
            End Function
            Public Overrides Sub CopyPropertiesFrom(source As Telerik.Windows.Controls.GridViewColumn)
                MyBase.CopyPropertiesFrom(source)
                Dim radColorPickerColumn = TryCast(source, RadColorPickerColumn)
                If radColorPickerColumn IsNot Nothing Then
                    MainPalette = radColorPickerColumn.MainPalette
                End If
            End Sub
            Public Property MainPalette As ColorPreset
                Get
                    Return GetValue(MainPaletteProperty)
                End Get
                Set(value As ColorPreset)
                    SetValue(MainPaletteProperty, value)
                End Set
            End Property
            Public Shared ReadOnly MainPaletteProperty As DependencyProperty = DependencyProperty.Register("MainPalette", GetType(ColorPreset), GetType(RadColorPickerColumn), New PropertyMetadata(Nothing))
        End Class
        ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_7_the_final_radcolorpickercolumn_class-vb        
    End Class

    Namespace DummyNamespace1
        ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_1_creating_the_radcolorpickercolumn_class-vb
        Public Class RadColorPickerColumn
            Inherits GridViewBoundColumnBase
        End Class
        ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_1_creating_the_radcolorpickercolumn_class-vb
    End Namespace

    ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_2_overriding_the_createcellelement_method-vb
    Public Class RadColorPickerColumn
        Inherits GridViewBoundColumnBase
        Public Overrides Function CreateCellElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
            Dim cellElement As Border = TryCast(cell.Content, Border)
            If cellElement Is Nothing Then
                cellElement = New Border()
            End If
            Dim valueBinding = New Binding(DataMemberBinding.Path.Path) With {
    .Mode = BindingMode.OneTime,
    .Converter = New ColorToBrushConverter()
}
            cellElement.SetBinding(Border.BackgroundProperty, valueBinding)
            cellElement.Width = 45
            cellElement.Height = 20
            cellElement.CornerRadius = New CornerRadius(5)
            Return cellElement
        End Function

        Public Property MainPalette As ColorPreset
            Get
                Return GetValue(MainPaletteProperty)
            End Get
            Set(value As ColorPreset)
                SetValue(MainPaletteProperty, value)
            End Set
        End Property

        Public Shared ReadOnly MainPaletteProperty As DependencyProperty = DependencyProperty.Register("MainPalette", GetType(ColorPreset), GetType(RadColorPickerColumn), New PropertyMetadata(Nothing))
    End Class
    ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_2_overriding_the_createcellelement_method-vb

    ' >> radgridview-managing-data-how-to-howto-create-custom-editor-example_3_the_colortobrushconverter_class-vb
    Public Class ColorToBrushConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return New SolidColorBrush(value)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return value
        End Function
    End Class
    ' << radgridview-managing-data-how-to-howto-create-custom-editor-example_3_the_colortobrushconverter_class-vb
End Namespace
