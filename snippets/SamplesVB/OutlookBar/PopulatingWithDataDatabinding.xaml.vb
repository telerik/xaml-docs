Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.OutlookBar
    Public Partial Class PopulatingWithDataDatabinding
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
            ' >> radoutlookbar-populating-with-data-databinding-block_4-vb
            Me.radOutlookBar.DataContext = New MailMenuViewModel()
            ' << radoutlookbar-populating-with-data-databinding-block_4-vb
        End Sub

        ' >> radoutlookbar-populating-with-data-databinding-block_2-vb
        Public Class MenuItem
            Public Property Header As String
            Public Property Content As String
            Public Property ImageSourcePath As String
        End Class
        ' << radoutlookbar-populating-with-data-databinding-block_2-vb

        ' >> radoutlookbar-populating-with-data-databinding-block_3-vb
        Public Class MailMenuViewModel
            Inherits ViewModelBase
            Public Property MenuItems As ObservableCollection(Of MenuItem)

            Private selectedItemField As MenuItem
            Public Property SelectedItem As MenuItem
                Get
                    Return selectedItemField
                End Get
                Set(value As MenuItem)
                    If selectedItemField IsNot value Then
                        selectedItemField = value
                        OnPropertyChanged("SelectedItem")
                    End If
                End Set
            End Property

            Public Sub New()
                MenuItems = New ObservableCollection(Of MenuItem)()
                MenuItems.Add(New MenuItem() With {
                    .Content = "Mails content",
                    .Header = "Mail",
                    .ImageSourcePath = "/images/mailBig.png"
                })
                MenuItems.Add(New MenuItem() With {
                    .Content = "Contacts content",
                    .Header = "Contacts",
                    .ImageSourcePath = "/images/contactsBig.png"
                })
                MenuItems.Add(New MenuItem() With {
                    .Content = "Calendar content",
                    .Header = "Calendar",
                    .ImageSourcePath = "/images/calendarBig.png"
                })

                selectedItemField = MenuItems(0)
            End Sub
        End Class
        ' << radoutlookbar-populating-with-data-databinding-block_3-vb



    End Class
End Namespace
