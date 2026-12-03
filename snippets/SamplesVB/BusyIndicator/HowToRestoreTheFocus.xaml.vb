Imports System
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Threading
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.BusyIndicator
    Public Partial Class HowToRestoreTheFocus
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbusyindicator-how-to-restore-the-focus-declaring_the_attachedproperty-vb
        Public Class FocusHelper
            Private Shared Sub OnEnsureFocusChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
                If Not CBool(e.NewValue) Then
                    Dim control = TryCast(d, Control)
                    control.Dispatcher.BeginInvoke(New Action(Sub() control.Focus()))
                End If
            End Sub

            Public Shared Function GetEnsureFocus(obj As DependencyObject) As Boolean
                Return obj.GetValue(EnsureFocusProperty)
            End Function

            Public Shared Sub SetEnsureFocus(obj As DependencyObject, value As Boolean)
                obj.SetValue(EnsureFocusProperty, value)
            End Sub

            Public Shared ReadOnly EnsureFocusProperty As DependencyProperty = DependencyProperty.RegisterAttached("EnsureFocus", GetType(Boolean), GetType(FocusHelper), New PropertyMetadata(AddressOf OnEnsureFocusChanged))
        End Class
        ' << radbusyindicator-how-to-restore-the-focus-declaring_the_attachedproperty-vb

        ' >> radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-vb
        Private Property focusedElement As Control
        ' << radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-vb

        ' >> radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-vb
        Private Property dispatcherTimer As DispatcherTimer

        Public Sub Example()
            dispatcherTimer = New DispatcherTimer()
            dispatcherTimer.Interval = New TimeSpan(0, 0, 5)
            AddHandler dispatcherTimer.Tick, New EventHandler(AddressOf timerTick)
            dispatcherTimer.Start()
        End Sub
        Private Sub timerTick(sender As Object, e As EventArgs)
            Dim isBusy = Me.BusyIndicator.IsBusy
            If Not isBusy Then
                focusedElement = TryCast(FocusManagerHelper.GetFocusedElement(Me.StackPanel), Control)
                Me.BusyIndicator.IsBusy = True
            Else
                Me.BusyIndicator.IsBusy = False
                If focusedElement IsNot Nothing Then
                    AddHandler focusedElement.IsEnabledChanged, AddressOf focusedElement_IsEnabledChanged
                End If
            End If
        End Sub

        Private Sub focusedElement_IsEnabledChanged(sender As Object, e As DependencyPropertyChangedEventArgs)
            focusedElement.Focus()
            RemoveHandler focusedElement.IsEnabledChanged, AddressOf focusedElement_IsEnabledChanged
        End Sub
        ' << radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-vb
    End Class
End Namespace
