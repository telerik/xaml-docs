Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Windows.Data
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class Sorting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radlistbox-sorting-block_1-vb
    Public Class ItemInfo
        Inherits ViewModelBase
        Private numberField As Double

        Public Property Number As Double
            Get
                Return numberField
            End Get
            Set(value As Double)
                numberField = value
                OnPropertyChanged("Number")
            End Set
        End Property

        Public Property Label As String
    End Class
    ' << radlistbox-sorting-block_1-vb

    Namespace SortingBlock2NS
        Public Class MainWindow
            Inherits Window
            Private listBox As RadListBox = New RadListBox()
            Private source As ObservableCollection(Of ItemInfo)
            Private queryableCollectionView As QueryableCollectionView

            Private Sub InitializeComponent()
            End Sub

            ' >> radlistbox-sorting-block_2-vb
            Public Sub New()
                InitializeComponent()

                Dim r = New Random(0)
                Dim source = New ObservableCollection(Of ItemInfo)()
                For i = 0 To 5
                    source.Add(New ItemInfo() With {
                        .Label = "Item " & i.ToString(),
                        .Number = r.[Next](10, 100)
                    })
                Next

                Dim qcv = New QueryableCollectionView(source)
                qcv.SortDescriptors.Add(New SortDescriptor() With {
                    .Member = "Number",
                    .SortDirection = ListSortDirection.Descending
                })
                listBox.ItemsSource = qcv
            End Sub
            ' << radlistbox-sorting-block_2-vb

            Private Sub RunBlock4()
                ' >> radlistbox-sorting-block_4-vb
                source(0).Number = -20
                queryableCollectionView.SortDescriptors.Reset()
                ' << radlistbox-sorting-block_4-vb
            End Sub
        End Class
    End Namespace

    Namespace SortingBlock5NS
        Public Class MainWindow
            Inherits Window
            Private r As Random = New Random(0)

            Private Sub InitializeComponent()
            End Sub

            ' >> radlistbox-sorting-block_5-vb
            Public Sub New()
                InitializeComponent()
                Dim source = New ObservableCollection(Of ItemInfo)()
                For i = 0 To 5
                    source.Add(New ItemInfo() With {
                        .Label = "Item " & i.ToString(),
                        .Number = r.[Next](10, 100)
                    })
                Next

                Dim lcv = New ListCollectionView(source)
                lcv.IsLiveSorting = True
                lcv.SortDescriptions.Add(New SortDescription("Number", ListSortDirection.Descending))
                DataContext = lcv
            End Sub
            ' << radlistbox-sorting-block_5-vb
        End Class
    End Namespace
End Namespace
