Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.NavigationView
    Public Partial Class PopulatingWithDataHierarchicalDatabinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radnavigationview-populating-with-data-hierarchical-databinding-block_1-vb
        Public Class NavigationItemModel
            Public Property Title As String
            Public Property IconGlyph As String
            Public Property Children As ObservableCollection(Of NavigationItemModel)
        End Class
        ' << radnavigationview-populating-with-data-hierarchical-databinding-block_1-vb

        ' >> radnavigationview-populating-with-data-hierarchical-databinding-block_2-vb
        Public Sub PopulateWithItems()
            Dim source = New ObservableCollection(Of NavigationItemModel)() From {
                    New NavigationItemModel() With {
        .Title = "Accounts",
        .IconGlyph = "&#xe81b;",
                            .Children = New ObservableCollection(Of NavigationItemModel)() From {
            New NavigationItemModel() With {
                .Title = "Martin Ivanov (mi@prgs.com)",
                .IconGlyph = "&#xe801;"
            },
            New NavigationItemModel() With {
                .Title = "Jon Doe (jd@prgs.com)",
                .IconGlyph = "&#xe801;"
            }
        }
    },
                    New NavigationItemModel() With {
        .Title = "Folders",
        .IconGlyph = "&#xe900;",
                            .Children = New ObservableCollection(Of NavigationItemModel)() From {
            New NavigationItemModel() With {
                .Title = "Inbox",
                .IconGlyph = "&#xe802;"
            },
            New NavigationItemModel() With {
                .Title = "Drafts",
                .IconGlyph = "&#xe906;"
            },
            New NavigationItemModel() With {
                .Title = "Sent Items",
                .IconGlyph = "&#xe101;"
            },
            New NavigationItemModel() With {
                .Title = "Deleted Items",
                .IconGlyph = "&#xe10c;"
            }
        }
    }
}

            DataContext = source
        End Sub
        ' << radnavigationview-populating-with-data-hierarchical-databinding-block_2-vb



    End Class
End Namespace
