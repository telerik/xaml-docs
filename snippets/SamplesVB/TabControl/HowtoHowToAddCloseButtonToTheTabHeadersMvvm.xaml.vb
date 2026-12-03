Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class HowtoHowToAddCloseButtonToTheTabHeadersMvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_2-vb
        Public Class MainViewModel

            Private _Tabs As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.TabControl.HowtoHowToAddCloseButtonToTheTabHeadersMvvm.TabViewModel)
            Public Sub New()
                Tabs = New ObservableCollection(Of TabViewModel)()
                AddItem(Nothing)
            End Sub

            Public Property Tabs As ObservableCollection(Of TabViewModel)
                Get
                    Return _Tabs
                End Get
                Private Set(value As ObservableCollection(Of TabViewModel))
                    _Tabs = value
                End Set
            End Property

            Public Sub AddItem(sender As TabViewModel)
                Dim newTabItem As TabViewModel = New TabViewModel(Me)
                newTabItem.Header = "New Tab"
                newTabItem.IsSelected = True
                If sender IsNot Nothing Then
                    Dim insertIndex = Tabs.IndexOf(sender) + 1
                    Tabs.Insert(insertIndex, newTabItem)
                Else
                    Tabs.Add(newTabItem)
                End If
            End Sub

            Public Sub RemoveItem(tabItem As TabViewModel)
                Tabs.Remove(tabItem)
                tabItem.Dispose()
            End Sub
        End Class
        ' << radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_2-vb

        ' >> radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_4-vb
        Public Class TabViewModel
            Implements INotifyPropertyChanged, IDisposable
            Private isSelectedField As Boolean
            Private ReadOnly mainViewModel As MainViewModel

            Public Sub New(mainViewModel As MainViewModel)
                Me.mainViewModel = mainViewModel
                AddHandler Me.mainViewModel.Tabs.CollectionChanged, AddressOf Tabs_CollectionChanged

                AddItemCommand = New DelegateCommand(Sub() Me.mainViewModel.AddItem(Me), Function() Me.mainViewModel.Tabs.Count < 5)

                RemoveItemCommand = New DelegateCommand(Sub() Me.mainViewModel.RemoveItem(Me), Function() Me.mainViewModel.Tabs.Count > 1)
            End Sub

            Public Sub Dispose() Implements IDisposable.Dispose
                RemoveHandler mainViewModel.Tabs.CollectionChanged, AddressOf Tabs_CollectionChanged
            End Sub

            Private Sub Tabs_CollectionChanged(sender As Object, e As Specialized.NotifyCollectionChangedEventArgs)
                AddItemCommand.InvalidateCanExecute()
                RemoveItemCommand.InvalidateCanExecute()
            End Sub

            Public Property Header As String

            Public Property IsSelected As Boolean
                Get
                    Return isSelectedField
                End Get
                Set(value As Boolean)
                    If isSelectedField <> value Then
                        isSelectedField = value
                        OnPropertyChanged("IsSelected")
                    End If
                End Set
            End Property

            Public Property AddItemCommand As DelegateCommand
            Public Property RemoveItemCommand As DelegateCommand

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_4-vb

    End Class
End Namespace
