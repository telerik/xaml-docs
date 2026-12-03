Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Breadcrumb
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radbreadcrumb-getting-started-block_2-vb
            Dim radBreadcrumb1 As RadBreadcrumb = New RadBreadcrumb()
            radBreadcrumb1.Header = "Breadcrumb Header"
            radBreadcrumb1.HorizontalAlignment = HorizontalAlignment.Stretch
            radBreadcrumb1.VerticalAlignment = VerticalAlignment.Top
            ' << radbreadcrumb-getting-started-block_2-vb
        End Sub


        Private Sub GettingStartedMethod()

            ' >> radbreadcrumb-getting-started-block_4-vb
            Dim item1 As RadBreadcrumbItem = New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 1",
                .DropDownHeader = "DropDownItem 1"
            }
            item1.Items.Add(New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 1.1",
                .DropDownHeader = "DropDownItem 1.1"
            })
            item1.Items.Add(New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 1.2",
                .DropDownHeader = "DropDownItem 1.2"
            })
            item1.Items.Add(New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 1.3",
                .DropDownHeader = "DropDownItem 1.3"
            })
            Me.breadcrumb.Items.Add(item1)
            Dim item2 As RadBreadcrumbItem = New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 2",
                .DropDownHeader = "DropDownItem 2"
            }
            item2.Items.Add(New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 2.1",
                .DropDownHeader = "DropDownItem 2.1"
            })
            item2.Items.Add(New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 2.2",
                .DropDownHeader = "DropDownItem 2.2"
            })
            item2.Items.Add(New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 2.3",
                .DropDownHeader = "DropDownItem 2.3"
            })
            Me.breadcrumb.Items.Add(item2)
            Dim item3 As RadBreadcrumbItem = New RadBreadcrumbItem() With {
                .Header = "BreadcrumbItem 3",
                .DropDownHeader = "DropDownItem 3"
            }
            Me.breadcrumb.Items.Add(item3)
            ' << radbreadcrumb-getting-started-block_4-vb

            ' >> radbreadcrumb-getting-started-block_5-vb
            Me.breadcrumb.Items.Remove(item2)
            ' << radbreadcrumb-getting-started-block_5-vb

            ' >> radbreadcrumb-getting-started-block_7-vb
            Me.breadcrumb.IsLinearMode = True
            ' << radbreadcrumb-getting-started-block_7-vb

            ' >> radbreadcrumb-getting-started-block_9-vb
            Me.breadcrumb.HistorySize = 15
            ' << radbreadcrumb-getting-started-block_9-vb
        End Sub
    End Class
End Namespace
