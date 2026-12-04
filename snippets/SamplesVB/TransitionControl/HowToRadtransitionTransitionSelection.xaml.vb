Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Data
Imports System.Globalization
Imports Telerik.Windows.Controls.TransitionControl

Namespace WpfApplication.SamplesCS.TransitionControl
    Public Partial Class HowToRadtransitionTransitionSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class

    ' >> radtransitioncontrol-how-to-radtransition-transition-selection-block_1-vb
    Public Class BooleanToTransitionConverter
        Implements IValueConverter
        Public Property TransitionForward As TransitionProvider
        Public Property TransitionBackward As TransitionProvider

        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If Not (TypeOf value Is Boolean) OrElse CBool(value) Then
                Return TransitionForward
            Else
                Return TransitionBackward
            End If
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radtransitioncontrol-how-to-radtransition-transition-selection-block_1-vb

    Public Class WizzardPage
        Public Property PageIndex As Integer
    End Class

    ' >> radtransitioncontrol-how-to-radtransition-transition-selection-block_3-vb
    Public Class WizzardPageTransition
        Inherits TransitionProvider
        Public Property BackTransition As TransitionProvider
        Public Property ForwardTransition As TransitionProvider
        Public Overrides Function CreateTransition(context As TransitionContext) As Transition
            Dim oldPage As WizzardPage = TryCast(context.OldContent, WizzardPage)
            Dim newPage As WizzardPage = TryCast(context.CurrentContent, WizzardPage)
            If oldPage Is Nothing OrElse newPage Is Nothing Then
                Return Nothing
            ElseIf newPage.PageIndex > oldPage.PageIndex Then
                Return ForwardTransition.CreateTransition(context)
            Else
                Return BackTransition.CreateTransition(context)
            End If
        End Function
    End Class
    ' << radtransitioncontrol-how-to-radtransition-transition-selection-block_3-vb

End Namespace
