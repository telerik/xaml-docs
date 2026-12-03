Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class HowtoHowToAddCloseButtonToTheTabHeaders
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-block_5-vb
        Public Partial Class MainPage
            Inherits UserControl
            Private tabControl As RadTabControl
            Private tabItemsModel As ObservableCollection(Of TabItemModel) = New ObservableCollection(Of TabItemModel)()
            Public Sub New()
                CreateTabItems()
                Call EventManager.RegisterClassHandler(GetType(RadTabItem), RoutedEventHelper.CloseTabEvent, New RoutedEventHandler(AddressOf OnCloseClicked))
            End Sub
            Public Sub OnCloseClicked(sender As Object, e As RoutedEventArgs)
                Dim tabItem = TryCast(sender, RadTabItem)
                ' Remove the item from the collection the control is bound to
                tabItemsModel.Remove(TryCast(tabItem.DataContext, TabItemModel))
            End Sub
            Private Sub CreateTabItems()
                ' Create items:
                For num = 0 To 4
                    tabItemsModel.Add(New TabItemModel() With {
    .Title = String.Format("Item {0}", num),
    .Content = String.Format("Item Content {0}", num)
})
                Next
                ' Attach the items:
                tabControl.ItemsSource = tabItemsModel
            End Sub
        End Class
        Public Class TabItemModel
            Public Property Title As String
            Public Property Content As String
        End Class
        ' << radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-block_5-vb

    End Class
    ' >> radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-block_2-vb
    Public Class RoutedEventHelper
        'Create the routed event:
        Public Shared ReadOnly CloseTabEvent As RoutedEvent = EventManager.RegisterRoutedEvent("CloseTab", RoutingStrategy.Bubble, GetType(RoutedEventHandler), GetType(RoutedEventHelper))
        'Add an attached property:
        Public Shared Function GetEnableRoutedClick(obj As DependencyObject) As Boolean
            Return obj.GetValue(EnableRoutedClickProperty)
        End Function
        Public Shared Sub SetEnableRoutedClick(obj As DependencyObject, value As Boolean)
            obj.SetValue(EnableRoutedClickProperty, value)
        End Sub
        ' Using a DependencyProperty as the backing store for EnableRoutedClick.
        ' This enables animation, styling, binding, etc...
        Public Shared ReadOnly EnableRoutedClickProperty As DependencyProperty = DependencyProperty.RegisterAttached("EnableRoutedClick", GetType(Boolean), GetType(RoutedEventHelper), New PropertyMetadata(AddressOf OnEnableRoutedClickChanged))
        Private Shared Sub OnEnableRoutedClickChanged(sender As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim newValue = CBool(e.NewValue)
            Dim button = TryCast(sender, Button)
            If button Is Nothing Then Return
            If newValue Then AddHandler button.Click, New RoutedEventHandler(AddressOf OnButtonClick)
        End Sub
        Private Shared Sub OnButtonClick(sender As Object, e As RoutedEventArgs)
            Dim control = TryCast(sender, Control)
            If control IsNot Nothing Then
                control.RaiseEvent(New RadRoutedEventArgs(CloseTabEvent, control))
            End If
        End Sub
    End Class
    ' << radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-block_2-vb
End Namespace
