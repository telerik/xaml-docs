Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FluidContentControl
    Public Partial Class DataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radfluidcontentcontrol-data-binding-example_3_setting_up_the_model-vb


            Dim model As FluidContentModel = New FluidContentModel()
            model.SmallContent = "Small content"
            model.NormalContent = "Normal content"
            model.LargeContent = "Large content"
            model.State = FluidContentControlState.Normal
            Me.radFluidContentControl.DataContext = model

            ' << radfluidcontentcontrol-data-binding-example_3_setting_up_the_model-vb
            ' >> radfluidcontentcontrol-data-binding-example_6_setting_up_the_control-vb
            Me.gridPanel.DataContext = model
            ' << radfluidcontentcontrol-data-binding-example_6_setting_up_the_control-vb
        End Sub
    End Class

    ' >> radfluidcontentcontrol-data-binding-example_1_defining_the_model-vb
    Public Class FluidContentModel
        Inherits ViewModelBase
        Private stateField As FluidContentControlState

        Public Property State As FluidContentControlState
            Get
                Return stateField
            End Get
            Set(value As FluidContentControlState)
                stateField = value
                OnPropertyChanged("State")
            End Set
        End Property

        Public Property SmallContent As String
        Public Property NormalContent As String
        Public Property LargeContent As String
    End Class
    ' << radfluidcontentcontrol-data-binding-example_1_defining_the_model-vb
End Namespace
