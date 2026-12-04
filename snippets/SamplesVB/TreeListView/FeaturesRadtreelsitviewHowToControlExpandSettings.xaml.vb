Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeListView
    Public Partial Class FeaturesRadtreelsitviewHowToControlExpandSettings
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private TreeListView As RadTreeListView

        ' >> radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_1-vb
        Private Sub TreeListView_Loaded(sender As Object, e As RoutedEventArgs)
            TreeListView.ExpandHierarchyItem(TreeListView.Items(2), True)
        End Sub
        ' << radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_1-vb

        ' >> radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_3-vb
        Public Class WarehouseItem
            Inherits ViewModelBase
            ' other members

            Private isExpandedField As Boolean

            Public Property IsExpanded As Boolean
                Get
                    Return isExpandedField
                End Get
                Set(value As Boolean)
                    If value <> isExpandedField Then
                        isExpandedField = value
                        OnPropertyChanged("IsExpanded")
                    End If
                End Set
            End Property
        End Class
        ' << radtreelistview-features-radtreelsitview-how-to-control-expand-settings-block_3-vb

    End Class
End Namespace
