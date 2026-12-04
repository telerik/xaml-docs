Imports System
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView
Imports WpfApplication.SamplesCS.ScheduleView.FeaturesCustomizingDialogWindows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesCustomizingDialogWindows
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class WrapperClass2
            ' >> radscheduleview-features-customizing-dialog-windows-block_1-vb
            Public Class CustomScheduleViewDialogHostFactory
                Inherits ScheduleViewDialogHostFactory
                Protected Overrides Function CreateNew(scheduleView As ScheduleViewBase, dialogType As DialogType) As IScheduleViewDialogHost
                    Dim host = MyBase.CreateNew(scheduleView, dialogType)
                    Dim window = TryCast(host, RadWindow)
                    ' Set properties on RadWindow here.
                    Return host
                End Function
            End Class
            ' << radscheduleview-features-customizing-dialog-windows-block_1-vb
        End Class



        ' >> radscheduleview-features-customizing-dialog-windows-block_3-vb
        Public Class WindowDialogHost
            Inherits Window
            Implements IScheduleViewDialogHost
            Public Shadows Event Closed As EventHandler(Of WindowClosedEventArgs) Implements IScheduleViewDialogHost.Closed
            Public Property ScheduleView As ScheduleViewBase Implements IScheduleViewDialogHost.ScheduleView

            Private Property DialogContent As Object Implements IScheduleViewDialogHost.Content
                Get
                    Return Content
                End Get
                Set(value As Object)
                    Content = value
                End Set
            End Property

            Private Property DialogDataContext As Object Implements IScheduleViewDialogHost.DataContext
                Get
                    Return DataContext
                End Get
                Set(value As Object)
                    DataContext = value
                End Set
            End Property

            Private Property DialogStyle As Style Implements IScheduleViewDialogHost.Style
                Get
                    Return Style
                End Get
                Set(value As Style)
                    Style = value
                End Set
            End Property

            Private Sub CloseDialog() Implements IScheduleViewDialogHost.Close
                Close()
            End Sub

            Protected Overrides Sub OnClosed(e As EventArgs)
                MyBase.OnClosed(e)
                RaiseEvent Closed(Me, New WindowClosedEventArgs())
            End Sub
            Public Sub Show(isModal As Boolean) Implements IScheduleViewDialogHost.Show
                If Owner Is Nothing AndAlso ScheduleView IsNot Nothing Then
                    Owner = ScheduleView.ParentOfType(Of Window)()
                End If
                If isModal Then
                    ShowDialog()
                Else
                    MyBase.Show()
                End If
            End Sub
        End Class
        ' << radscheduleview-features-customizing-dialog-windows-block_3-vb

        Friend Class Wrapper333
            Public Class ChildWindow
                Protected Overridable Sub OnOpened()
                End Sub
                Protected Overridable Sub OnClosed(e As EventArgs)
                End Sub
                Protected Sub Close()
                End Sub
                Protected Sub Show()
                End Sub
            End Class

            ' >> radscheduleview-features-customizing-dialog-windows-block_4-vb
            Public Class WindowDialogHost
                Inherits ChildWindow
                Implements IScheduleViewDialogHost
                Private opened As Boolean

                Protected Overrides Sub OnOpened()
                    MyBase.OnOpened()
                    opened = True
                End Sub
                Protected Overrides Sub OnClosed(e As EventArgs)
                    MyBase.OnClosed(e)
                    If ClosedEvent IsNot Nothing AndAlso opened Then
                        opened = False
                        RaiseEvent Closed(Me, New WindowClosedEventArgs())
                    End If
                End Sub

                Public Event Closed As EventHandler(Of WindowClosedEventArgs) Implements IScheduleViewDialogHost.Closed

                Public Property ScheduleView As ScheduleViewBase Implements IScheduleViewDialogHost.ScheduleView
                Public Property DataContext As Object Implements IScheduleViewDialogHost.DataContext
                    Get
                        Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                    End Get
                    Set(value As Object)
                        Throw New NotImplementedException()
                    End Set
                End Property
                Public Property Style As Style Implements IScheduleViewDialogHost.Style
                    Get
                        Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                    End Get
                    Set(value As Style)
                        Throw New NotImplementedException()
                    End Set
                End Property
                Public Property Content As Object Implements IScheduleViewDialogHost.Content
                    Get
                        Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                    End Get
                    Set(value As Object)
                        Throw New NotImplementedException()
                    End Set
                End Property

                Private Sub Close() Implements IScheduleViewDialogHost.Close
                    If opened Then
                        Close()
                    End If
                End Sub

                Public Sub Show(isModal As Boolean) Implements IScheduleViewDialogHost.Show
                    MyBase.Show()
                End Sub

                Private Class CSharpImpl
                    <Obsolete("Please refactor calling code to use normal throw statements")>
                    Shared Function __Throw(Of T)(ByVal e As Exception) As T
                        Throw e
                    End Function
                End Class
            End Class
            ' << radscheduleview-features-customizing-dialog-windows-block_4-vb
        End Class




        ' >> radscheduleview-features-customizing-dialog-windows-block_6-vb
        Public Class CustomScheduleViewDialogHostFactory
            Implements IScheduleViewDialogHostFactory
            Public Overridable Function CreateNew(scheduleView As ScheduleViewBase, dialogType As DialogType) As IScheduleViewDialogHost Implements IScheduleViewDialogHostFactory.CreateNew
                Dim window = New WindowDialogHost With {
    .Content = New SchedulerDialog(),
    .ScheduleView = scheduleView
}
' Set additional properties here
                Return window
            End Function
        End Class
        ' << radscheduleview-features-customizing-dialog-windows-block_6-vb

    End Class
    ' >> radscheduleview-features-customizing-dialog-windows-block_5-vb
    Public Class CustomScheduleViewDialogHostFactory
        Inherits ScheduleViewDialogHostFactory
        Protected Overrides Function CreateNew(scheduleView As ScheduleViewBase, dialogType As DialogType) As IScheduleViewDialogHost
            Dim window = New WindowDialogHost With {
    .Content = New SchedulerDialog(),
    .ScheduleView = scheduleView,
    .Width = 580,
    .Height = 350,
    .Background = New SolidColorBrush(Colors.LightSkyBlue)
}
' Set additional properties here
            Return window
        End Function
    End Class
    ' << radscheduleview-features-customizing-dialog-windows-block_5-vb
End Namespace
