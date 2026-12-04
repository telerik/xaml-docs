Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Data
Imports Telerik.Windows.Controls.Data.PropertyGrid

Namespace WpfApplication.SamplesCS.PropertyGrid
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpropertygrid-features-keyboard-support-block_3-vb
            Me.RadPropertyGrid.CommandProvider = New CustomKeyboardCommandProvider(Me.RadPropertyGrid)
            ' << radpropertygrid-features-keyboard-support-block_3-vb

            ' >> radpropertygrid-features-keyboard-support-block_7-xaml
            TextSearch.AutoCompleteTimeout = New TimeSpan(1500)
            ' << radpropertygrid-features-keyboard-support-block_7-xaml
        End Sub





        ' >> radpropertygrid-features-keyboard-support-block_8-vb
        Public Class CustomKeyboardCommandProviderWithoutNavigation
            Inherits PropertyGridCommandProvider
            Public Sub New()
                MyBase.New(Nothing)
            End Sub
            Public Sub New(propertyGrid As RadPropertyGrid)
                MyBase.New(propertyGrid)
                Me.PropertyGrid = propertyGrid
                EnableBuiltInNavigation = False
            End Sub
        End Class
        ' << radpropertygrid-features-keyboard-support-block_8-vb

    End Class
    ' >> radpropertygrid-features-keyboard-support-block_1-vb
    Public Class CustomKeyboardCommandProvider
        Inherits PropertyGridCommandProvider
        Public Sub New()
            MyBase.New(Nothing)
        End Sub
        Public Sub New(propertyGrid As RadPropertyGrid)
            MyBase.New(propertyGrid)
            Me.PropertyGrid = propertyGrid
        End Sub
        Public Overrides Function ProvideCommandsForKey(args As KeyEventArgs) As List(Of DelegateCommandWrapper)
            Dim actionsToExecute = MyBase.ProvideCommandsForKey(args)
            If args.Key = Key.Tab Then
                actionsToExecute.Clear()
                actionsToExecute.Add(New PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.MoveToNext, PropertyGrid))
                If Not PropertyGrid.SelectedPropertyDefinition.IsExpanded Then
                    actionsToExecute.Add(New PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.ExpandCurrentField, PropertyGrid))
                End If
            End If
            If args.Key = Key.Tab AndAlso Keyboard.Modifiers = ModifierKeys.Shift Then
                actionsToExecute.Clear()
                actionsToExecute.Add(New PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.MoveToPrevious, PropertyGrid))
                If Not PropertyGrid.SelectedPropertyDefinition.IsExpanded Then
                    actionsToExecute.Add(New PropertyGridDelegateCommandWrapper(RadPropertyGridCommands.ExpandCurrentField, PropertyGrid))
                End If
            End If
            Return actionsToExecute
        End Function
    End Class
    ' << radpropertygrid-features-keyboard-support-block_1-vb
End Namespace
