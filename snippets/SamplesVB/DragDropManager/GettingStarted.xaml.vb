Imports System.Collections
Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports Telerik.Windows.DragDrop

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> dragdropmanager-getting-started-set_itemssource-vb
            Me.ApplicationList.ItemsSource = ApplicationInfo.GenerateApplicationInfos()
            Me.MyAppList.ItemsSource = New ObservableCollection(Of ApplicationInfo)()
            ' << dragdropmanager-getting-started-set_itemssource-vb

            ' >> dragdropmanager-getting-started-attach_drag_drop_event_handlers-vb
            Call DragDropManager.AddDragInitializeHandler(Me.ApplicationList, New DragInitializeEventHandler(AddressOf OnDragInitialize))
            Call DragDropManager.AddDragInitializeHandler(Me.MyAppList, New DragInitializeEventHandler(AddressOf OnDragInitialize))

            Call DragDropManager.AddGiveFeedbackHandler(Me.ApplicationList, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback))
            Call DragDropManager.AddGiveFeedbackHandler(Me.MyAppList, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback))

            Call DragDropManager.AddDragDropCompletedHandler(Me.ApplicationList, New DragDropCompletedEventHandler(AddressOf OnDragCompleted))
            Call DragDropManager.AddDragDropCompletedHandler(Me.MyAppList, New DragDropCompletedEventHandler(AddressOf OnDragCompleted))

            Call DragDropManager.AddDropHandler(Me.ApplicationList, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            Call DragDropManager.AddDropHandler(Me.MyAppList, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            ' << dragdropmanager-getting-started-attach_drag_drop_event_handlers-vb
        End Sub

        ' >> dragdropmanager-getting-started-create_applicationinfo-vb
        Public Class ApplicationInfo
            Public Property Price As Double
            Public Property IconPath As String
            Public Property Name As String
            Public Property Author As String
            Public Shared Function GenerateApplicationInfos() As ObservableCollection(Of ApplicationInfo)
                Dim result As ObservableCollection(Of ApplicationInfo) = New ObservableCollection(Of ApplicationInfo)()
                Dim info1 As ApplicationInfo = New ApplicationInfo()
                info1.Name = "Large Collider"
                info1.Author = "C.E.R.N."
                info1.IconPath = "img/Atom.png"
                result.Add(info1)
                Dim info2 As ApplicationInfo = New ApplicationInfo()
                info2.Name = "Paintbrush"
                info2.Author = "Imagine Inc."
                info2.IconPath = "img/Brush.png"
                result.Add(info2)
                Dim info3 As ApplicationInfo = New ApplicationInfo()
                info3.Name = "Lively Calendar"
                info3.Author = "Control AG"
                info3.IconPath = "img/CalendarEvents.png"
                result.Add(info3)
                Dim info4 As ApplicationInfo = New ApplicationInfo()
                info4.Name = "Fire Burning ROM"
                info4.Author = "The CD Factory"
                info4.IconPath = "img/CDBurn.png"
                result.Add(info4)
                Dim info5 As ApplicationInfo = New ApplicationInfo()
                info5.Name = "Fav Explorer"
                info5.Author = "Star Factory"
                info5.IconPath = "img/favorites.png"
                result.Add(info5)
                Dim info6 As ApplicationInfo = New ApplicationInfo()
                info6.Name = "IE Fox"
                info6.Author = "Open Org"
                info6.IconPath = "img/Connected.png"
                result.Add(info6)
                Dim info7 As ApplicationInfo = New ApplicationInfo()
                info7.Name = "Charting"
                info7.Author = "AA-AZ inc"
                info7.IconPath = "img/ChartDot.png"
                result.Add(info7)
                Dim info8 As ApplicationInfo = New ApplicationInfo()
                info8.Name = "SuperPlay"
                info8.Author = "EB Games"
                info8.IconPath = "img/Games.png"
                result.Add(info8)
                Return result
            End Function
        End Class
        ' << dragdropmanager-getting-started-create_applicationinfo-vb



        ' >> dragdropmanager-getting-started-implement_ondraginitialize-vb
        Private Sub OnDragInitialize(sender As Object, args As DragInitializeEventArgs)
            args.AllowedEffects = DragDropEffects.All
            Dim payload = Telerik.Windows.DragDrop.DragDropPayloadManager.GeneratePayload(Nothing)
            Dim data = CType(args.OriginalSource, FrameworkElement).DataContext
            payload.SetData("DragData", data)
            args.Data = payload
            args.DragVisual = New ContentControl With {
                .Content = data,
                .ContentTemplate = CType(Resources("ApplicationTemplate"), DataTemplate)
            }
        End Sub
        ' << dragdropmanager-getting-started-implement_ondraginitialize-vb

        ' >> dragdropmanager-getting-started-implement_ongivefeedback-vb
        Private Sub OnGiveFeedback(sender As Object, args As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            args.SetCursor(Cursors.Arrow)
            args.Handled = True
        End Sub
        ' << dragdropmanager-getting-started-implement_ongivefeedback-vb

        ' >> dragdropmanager-getting-started-implement_ondrop-vb
        Private Sub OnDrop(sender As Object, args As Telerik.Windows.DragDrop.DragEventArgs)
            Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(args.Data, "DragData")
            CType(TryCast(sender, Controls.ListBox).ItemsSource, IList).Add(data)
        End Sub

        Public Sub OnDragCompleted(sender As Object, args As DragDropCompletedEventArgs)
            Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(args.Data, "DragData")
            CType(TryCast(sender, Controls.ListBox).ItemsSource, IList).Remove(data)
        End Sub
        ' << dragdropmanager-getting-started-implement_ondrop-vb



    End Class
    Friend Class Wrapper
        ' >> dragdropmanager-getting-started-implement_ondrop-vb
        Private Sub OnDrop(sender As Object, args As Telerik.Windows.DragDrop.DragEventArgs)
            Dim data = CType(args.Data, DataObject).GetData("DragData")
            CType(TryCast(sender, Controls.ListBox).ItemsSource, IList).Add(data)
        End Sub

        Public Sub OnDragCompleted(sender As Object, args As DragDropCompletedEventArgs)
            Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(args.Data, "DragData")
            CType(TryCast(sender, Controls.ListBox).ItemsSource, IList).Remove(data)
        End Sub
        ' << dragdropmanager-getting-started-implement_ondrop-vb
    End Class
End Namespace
