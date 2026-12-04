Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GettingStartedBuildingHierarchicalGridView
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-getting-started-building-hierarchical-grid-view-setting_the_control_s_itemssource-vb
            Me.HierarchicalGridView.ItemsSource = DivisionsService.GetDivisions()
            ' << radgridview-getting-started-building-hierarchical-grid-view-setting_the_control_s_itemssource-vb

        End Sub

        ' >> radgridview-getting-started-building-hierarchical-grid-view-the_team_class-vb
        Public Class Team
            Public Property Id As Integer
            Public Property Name As String
            Public Property Place As Integer
        End Class
        ' << radgridview-getting-started-building-hierarchical-grid-view-the_team_class-vb

        ' >> radgridview-getting-started-building-hierarchical-grid-view-the_division_class-vb
        Public Class Division
            Public Property Id As Integer
            Public Property Name As String
            Public Property Teams As List(Of Team)
        End Class
        ' << radgridview-getting-started-building-hierarchical-grid-view-the_division_class-vb

        ' >> radgridview-getting-started-building-hierarchical-grid-view-the_divisionsservice_class-vb
        Public Class DivisionsService
            Public Shared Function GetDivisions() As ObservableCollection(Of Division)
                Return New ObservableCollection(Of Division) From {
                        New Division With {
        .Id = 1,
        .Name = "Division A",
                                .Teams = New List(Of Team) From {
            New Team With {
                .Id = 1,
                .Name = "Team I",
                .Place = 1
            },
            New Team With {
                .Id = 2,
                .Name = "Team II",
                .Place = 2
            },
            New Team With {
                .Id = 3,
                .Name = "Team III",
                .Place = 3
            }
        }
    },
                        New Division With {
        .Id = 2,
        .Name = "Division B",
                                .Teams = New List(Of Team) From {
            New Team With {
                .Id = 1,
                .Name = "Team Red",
                .Place = 1
            },
            New Team With {
                .Id = 2,
                .Name = "Team Green",
                .Place = 2
            },
            New Team With {
                .Id = 3,
                .Name = "Team Blue",
                .Place = 3
            }
        }
    },
                        New Division With {
        .Id = 3,
        .Name = "Division C",
                                .Teams = New List(Of Team) From {
            New Team With {
                .Id = 1,
                .Name = "Team Alpha",
                .Place = 1
            },
            New Team With {
                .Id = 2,
                .Name = "Team Beta",
                .Place = 2
            },
            New Team With {
                .Id = 3,
                .Name = "Team Gama",
                .Place = 3
            }
        }
    }
}
            End Function
        End Class
        ' << radgridview-getting-started-building-hierarchical-grid-view-the_divisionsservice_class-vb      
    End Class
End Namespace
