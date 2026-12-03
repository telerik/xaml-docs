Imports System.Windows
Imports System.Linq
' >> radtreeview-how-to-howto-tri-state-mvvm-block_2-vb
Imports System
Imports System.Collections.ObjectModel
' >> radtreeview-how-to-howto-tri-state-mvvm-block_16-vb
Imports WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage1

    Namespace TreeViewMVVMCheckBoxSample.ViewModels
        Public Class CategoryViewModel
            Inherits Global.WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage1.ViewModelBase
            Private _name As String
            Private _isChecked As Boolean?

            Private _subCategories As ObservableCollection(Of CategoryViewModel) = Nothing

            Public Property Name As String
                Get
                    Return _name
                End Get
                Set(value As String)
                    _name = value
                End Set
            End Property
            Public Property IsChecked As Boolean?
                Get
                    Return _isChecked
                End Get
                Set(value As Boolean?)
                    If _isChecked <> value Then
                        _isChecked = value
                        MyBase.OnPropertyChanged("IsChecked")
                    End If
                End Set
            End Property

            Public ReadOnly Property SubCategories As ObservableCollection(Of CategoryViewModel)
                Get
                    If _subCategories Is Nothing Then
                        _subCategories = New ObservableCollection(Of CategoryViewModel)()
                    End If
                    Return _subCategories
                End Get
            End Property
        End Class
    End Namespace
    ' << radtreeview-how-to-howto-tri-state-mvvm-block_2-vb

    Public Class ViewModelBase
        Implements ComponentModel.INotifyPropertyChanged
        Public Event PropertyChanged As ComponentModel.PropertyChangedEventHandler Implements ComponentModel.INotifyPropertyChanged.PropertyChanged

        Protected Overridable Sub OnPropertyChanged(propertyName As String)
            RaiseEvent PropertyChanged(Me, New ComponentModel.PropertyChangedEventArgs(propertyName))
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage2
    Public Class CategoryViewModel
        ' >> radtreeview-how-to-howto-tri-state-mvvm-block_4-vb
        Private parentItem As CategoryViewModel
        ' << radtreeview-how-to-howto-tri-state-mvvm-block_4-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage3
    Public Class CategoryViewModel
        Private _subCategories As ObservableCollection(Of CategoryViewModel) = New ObservableCollection(Of CategoryViewModel)()
        Public ReadOnly Property SubCategories As ObservableCollection(Of CategoryViewModel)
            Get
                Return _subCategories
            End Get
        End Property
        Public Property IsChecked As Boolean?

        ' >> radtreeview-how-to-howto-tri-state-mvvm-block_6-vb
        Private Sub UpdateChildrenCheckState()
            For Each item In SubCategories
                If IsChecked IsNot Nothing Then
                    item.IsChecked = IsChecked
                End If
            Next
        End Sub
        ' << radtreeview-how-to-howto-tri-state-mvvm-block_6-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage4
    Public Class CategoryViewModel
        Private _subCategories As ObservableCollection(Of CategoryViewModel) = New ObservableCollection(Of CategoryViewModel)()
        Public ReadOnly Property SubCategories As ObservableCollection(Of CategoryViewModel)
            Get
                Return _subCategories
            End Get
        End Property
        Public Property IsChecked As Boolean?

        ' >> radtreeview-how-to-howto-tri-state-mvvm-block_8-vb
        Private Function DetermineCheckState() As Boolean?
            Dim allChildrenChecked = Enumerable.Count(SubCategories, Function(x) x.IsChecked = True) = SubCategories.Count
            If allChildrenChecked Then
                Return True
            End If

            Dim allChildrenUnchecked = Enumerable.Count(SubCategories, Function(x) x.IsChecked = False) = SubCategories.Count
            If allChildrenUnchecked Then
                Return False
            End If

            Return Nothing
        End Function
        ' << radtreeview-how-to-howto-tri-state-mvvm-block_8-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage5

    Public Class CategoryViewModel
        Private _isChecked As Boolean?
        Private parentItem As CategoryViewModel
        Private _subCategories As ObservableCollection(Of CategoryViewModel) = New ObservableCollection(Of CategoryViewModel)()
        Public ReadOnly Property SubCategories As ObservableCollection(Of CategoryViewModel)
            Get
                Return _subCategories
            End Get
        End Property

        Private Sub OnPropertyChanged(propertyName As String)
        End Sub

        Private Sub UpdateChildrenCheckState()
        End Sub

        Private Function DetermineCheckState() As Boolean?
            Return Nothing
        End Function

        ' >> radtreeview-how-to-howto-tri-state-mvvm-block_10-vb
        Public Property IsChecked As Boolean?
            Get
                Return _isChecked
            End Get
            Set(value As Boolean?)
                If _isChecked <> value Then
                    _isChecked = value
                    UpdateCheckState()
                    OnPropertyChanged("IsChecked")
                End If
            End Set
        End Property

        Private Sub UpdateCheckState()
            ' update all children:
            If SubCategories.Count <> 0 Then
                UpdateChildrenCheckState()
            End If
            'update parent item
            If parentItem IsNot Nothing Then
                Dim parentIsChecked As Boolean? = parentItem.DetermineCheckState()
                parentItem.IsChecked = parentIsChecked
            End If
        End Sub
        ' << radtreeview-how-to-howto-tri-state-mvvm-block_10-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage6
    Public Class CategoryViewModel
        Private _isChecked As Boolean?

        Private Sub OnPropertyChanged(propertyName As String)
        End Sub

        Private Sub UpdateCheckState()
        End Sub

        ' >> radtreeview-how-to-howto-tri-state-mvvm-block_12-vb
        Private reentrancyCheck As Boolean = False
        Public Property IsChecked As Boolean?
            Get
                Return _isChecked
            End Get
            Set(value As Boolean?)
                If _isChecked <> value Then
                    If reentrancyCheck Then Return
                    reentrancyCheck = True
                    _isChecked = value
                    UpdateCheckState()
                    OnPropertyChanged("IsChecked")
                    reentrancyCheck = False
                End If
            End Set
        End Property
        ' << radtreeview-how-to-howto-tri-state-mvvm-block_12-vb
    End Class
End Namespace

' >> radtreeview-how-to-howto-tri-state-mvvm-block_14-vb
Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock13

    Namespace TreeViewMVVMCheckBoxSample.ViewModels
        Public Class CategoryViewModel
            Inherits Telerik.Windows.Controls.ViewModelBase
            Private _name As String
            Private _isChecked As Boolean?
            Private reentrancyCheck As Boolean = False
            Private parentItem As CategoryViewModel

            Private _subCategories As ObservableCollection(Of CategoryViewModel) = Nothing

            Public Property Name As String
                Get
                    Return _name
                End Get
                Set(value As String)
                    _name = value
                End Set
            End Property
            Public Property IsChecked As Boolean?
                Get
                    Return _isChecked
                End Get
                Set(value As Boolean?)
                    If _isChecked <> value Then
                        If reentrancyCheck Then Return
                        reentrancyCheck = True
                        _isChecked = value
                        UpdateCheckState()
                        MyBase.OnPropertyChanged("IsChecked")
                        reentrancyCheck = False
                    End If
                End Set
            End Property

            Public ReadOnly Property SubCategories As ObservableCollection(Of CategoryViewModel)
                Get
                    If _subCategories Is Nothing Then
                        _subCategories = New ObservableCollection(Of CategoryViewModel)()
                    End If
                    Return _subCategories
                End Get
            End Property

            Public Sub New(parent As CategoryViewModel)
                parentItem = parent
            End Sub

            Private Sub UpdateCheckState()
                ' update all children:
                If SubCategories.Count <> 0 Then
                    UpdateChildrenCheckState()
                End If
                'update parent item
                If parentItem IsNot Nothing Then
                    Dim parentIsChecked As Boolean? = parentItem.DetermineCheckState()
                    parentItem.IsChecked = parentIsChecked

                End If
            End Sub

            Private Sub UpdateChildrenCheckState()
                For Each item In SubCategories
                    If IsChecked IsNot Nothing Then
                        item.IsChecked = IsChecked
                    End If
                Next
            End Sub

            Private Function DetermineCheckState() As Boolean?
                Dim allChildrenChecked = Enumerable.Count(SubCategories, Function(x) x.IsChecked = True) = SubCategories.Count
                If allChildrenChecked Then
                    Return True
                End If

                Dim allChildrenUnchecked = Enumerable.Count(SubCategories, Function(x) x.IsChecked = False) = SubCategories.Count
                If allChildrenUnchecked Then
                    Return False
                End If

                Return Nothing
            End Function
        End Class
    End Namespace
    ' << radtreeview-how-to-howto-tri-state-mvvm-block_14-vb
End Namespace

Namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock15

    Namespace TreeViewMVVMCheckBoxSample.ViewModels
        Public Class MainViewModel
            Public Property Categories As ObservableCollection(Of Global.WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel)

            Public Sub New()
                Categories = New ObservableCollection(Of WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel)()

                Dim beverages As TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel = New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(Nothing)
                beverages.Name = "Bevereges"

                For i = 0 To 4
                    Dim prod As TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel = New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(beverages) With {
    .Name = String.Format("Beverage {0}", i),
    .IsChecked = False
}

                    For j = 0 To 2
                        prod.SubCategories.Add(New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(prod) With {
    .Name = String.Format("SubBeverage {0}.{1}", i, j),
    .IsChecked = False
})
                    Next
                    beverages.SubCategories.Add(prod)
                Next
                Categories.Add(beverages)


                Dim confections As TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel = New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(Nothing)
                confections.Name = "Confections"
                For i = 0 To 6
                    confections.SubCategories.Add(New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(confections) With {
    .Name = String.Format("Confection {0}", i),
    .IsChecked = False
})
                Next
                Categories.Add(confections)

                Dim condiments As TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel = New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(Nothing)
                condiments.Name = "Condiments"
                For i = 0 To 2
                    condiments.SubCategories.Add(New TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels.CategoryViewModel(condiments) With {
    .Name = String.Format("Condiment {0}", i),
    .IsChecked = False
})
                Next
                Categories.Add(condiments)
            End Sub
        End Class
    End Namespace
    ' << radtreeview-how-to-howto-tri-state-mvvm-block_16-vb
End Namespace

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToHowtoTriStateMvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
    Friend Class MainViewModel
    End Class

End Namespace
