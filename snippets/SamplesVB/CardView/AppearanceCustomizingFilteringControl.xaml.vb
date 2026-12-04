Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Data.CardView
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.CardView
    Public Partial Class AppearanceCustomizingFilteringControl
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcardview-appearance-customizing-filtering-control-example_7_setting_the_custom_filteringcontrol-vb
            Dim descriptor = Me.cardView.DataFieldDescriptors(0)
            descriptor.FilteringControl = New CustomFilteringControl(descriptor)

            ' << radcardview-appearance-customizing-filtering-control-example_7_setting_the_custom_filteringcontrol-vb
        End Sub

        ' >> radcardview-appearance-customizing-filtering-control-example_6_creating_custom_filteringcontrol_and_changing_few_of_the_default_settings-vb
        Public Class CustomFilteringControl
            Inherits FilteringControl
            Public Sub New(cardDataFieldDescriptor As CardDataFieldDescriptor)
                MyBase.New(cardDataFieldDescriptor)
            End Sub

            Public Overrides Sub Prepare(cardDataFieldDescriptorToPrepare As CardDataFieldDescriptor)
                MyBase.Prepare(cardDataFieldDescriptorToPrepare)
                Dim viewModel = CType(DataContext, FilteringViewModel)
                viewModel.FieldFilterLogicalOperator = FilterCompositionLogicalOperator.Or
                viewModel.Filter1.Operator = FilterOperator.Contains
                viewModel.Filter1.Value = "1"
                viewModel.SelectAll = True
            End Sub
        End Class
        ' << radcardview-appearance-customizing-filtering-control-example_6_creating_custom_filteringcontrol_and_changing_few_of_the_default_settings-vb




    End Class
End Namespace
