Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Data.DataForm
Imports Telerik.Windows.Controls.Data

Namespace WpfApplication.SamplesCS.DataForm
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> raddataform-features-keyboard-support-example_1_creating_a_custom_keyboardcommandprovider-vb
    Public Class CustomKeyboardCommandProvider
        Inherits DataFormCommandProvider
        Public Sub New()
            MyBase.New(Nothing)
        End Sub
        Public Sub New(dataForm As RadDataForm)
            MyBase.New(dataForm)
            Me.DataForm = dataForm
        End Sub
        Public Overrides Function ProvideCommandsForKey(args As KeyEventArgs) As List(Of DelegateCommandWrapper)
            Dim actionsToExecute = MyBase.ProvideCommandsForKey(args)
            If args.Key = Key.Right Then
                actionsToExecute.Clear()
                actionsToExecute.Add(New DataFormDelegateCommandWrapper(RadDataFormCommands.MoveCurrentToNext, DataForm))
                actionsToExecute.Add(New DataFormDelegateCommandWrapper(RadDataFormCommands.BeginEdit, DataForm))
            End If
            If args.Key = Key.Left Then
                actionsToExecute.Clear()
                actionsToExecute.Add(New DataFormDelegateCommandWrapper(RadDataFormCommands.MoveCurrentToPrevious, DataForm))
                actionsToExecute.Add(New DataFormDelegateCommandWrapper(RadDataFormCommands.BeginEdit, DataForm))
            End If
            If actionsToExecute.Count > 0 Then
                actionsToExecute.Add(New DataFormDelegateCommandWrapper(New Action(Sub() DataForm.AcquireFocus()), 100, DataForm))
                args.Handled = True
            End If
            Return actionsToExecute
        End Function
    End Class
    ' << raddataform-features-keyboard-support-example_1_creating_a_custom_keyboardcommandprovider-vb

    Public Partial Class FeaturesKeyboardSupport
        Private Sub SetCommandProviderExample2()
            ' >> raddataform-features-keyboard-support-example_2_set_the_commandprovider_property-vb
            Me.RadDataForm1.CommandProvider = New CustomKeyboardCommandProvider(Me.RadDataForm1)
            ' << raddataform-features-keyboard-support-example_2_set_the_commandprovider_property-vb
        End Sub
    End Class

    ' >> raddataform-features-keyboard-support-example_3_setting_the_enablebuiltinnavigation_property_to_false-vb
    Public Class NoBuiltInNavigationKeyboardCommandProvider
        Inherits DataFormCommandProvider
        Public Sub New()
            MyBase.New(Nothing)
        End Sub
        Public Sub New(dataForm As RadDataForm)
            MyBase.New(dataForm)
            Me.DataForm = dataForm
            EnableBuiltInNavigation = False
        End Sub
    End Class
    ' << raddataform-features-keyboard-support-example_3_setting_the_enablebuiltinnavigation_property_to_false-vb

    ' >> raddataform-features-keyboard-support-example_4_setting_the_shouldprocesshandledevents_to_false-vb
    Public Class ProcessHandledEventsKeyboardCommandProvider
        Inherits DataFormCommandProvider
        Public Sub New()
            MyBase.New(Nothing)
        End Sub
        Public Sub New(dataForm As RadDataForm)
            MyBase.New(dataForm)
            Me.DataForm = dataForm
            ShouldProcessHandledEvents = False
        End Sub
    End Class
    ' << raddataform-features-keyboard-support-example_4_setting_the_shouldprocesshandledevents_to_false-vb
End Namespace
