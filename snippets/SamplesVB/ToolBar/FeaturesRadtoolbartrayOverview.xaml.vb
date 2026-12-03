Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ToolBar2
    Public Partial Class FeaturesRadtoolbartrayOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radtoolbar-features-radtoolbartray-overview-block_5-vb
    Public Class ToolBarButtonViewModel
        Public Property Content As String
    End Class

    Public Class ToolBarModel
        Public Sub New()
            ItemModels = New ObservableCollection(Of ToolBarButtonViewModel)()
        End Sub

        Public Property ItemModels As ObservableCollection(Of ToolBarButtonViewModel)

        Public Property Band As Integer

        Public Property BandIndex As Integer
    End Class

    Public Class MainViewModel
        Private toolBarModelsField As ObservableCollection(Of ToolBarModel)

        Public ReadOnly Property ToolBarModels As ObservableCollection(Of ToolBarModel)
            Get
                If toolBarModelsField Is Nothing Then
                    toolBarModelsField = CreateToolBarModels()
                End If

                Return toolBarModelsField
            End Get
        End Property

        Private Function CreateToolBarModels() As ObservableCollection(Of ToolBarModel)
            Return New ObservableCollection(Of ToolBarModel)() From {
                                                New ToolBarModel() With {
        .BandIndex = 1,
                                                        .ItemModels = New ObservableCollection(Of ToolBarButtonViewModel)() From {
            New ToolBarButtonViewModel() With {
.Content = "Button 1"
},
            New ToolBarButtonViewModel() With {
.Content = "Button 2"
},
            New ToolBarButtonViewModel() With {
.Content = "Button 2"
}
        }
    },
                                                New ToolBarModel() With {
        .BandIndex = 0,
                                                        .ItemModels = New ObservableCollection(Of ToolBarButtonViewModel)() From {
            New ToolBarButtonViewModel() With {
.Content = "Button 4"
},
            New ToolBarButtonViewModel() With {
.Content = "Button 5"
},
            New ToolBarButtonViewModel() With {
.Content = "Button 6"
}
        }
    },
                                                New ToolBarModel() With {
        .Band = 2,
                                                        .ItemModels = New ObservableCollection(Of ToolBarButtonViewModel)() From {
            New ToolBarButtonViewModel() With {
.Content = "Button 7"
},
            New ToolBarButtonViewModel() With {
.Content = "Button 8"
}
        }
    },
                                                New ToolBarModel() With {
        .Band = 1,
                                                        .ItemModels = New ObservableCollection(Of ToolBarButtonViewModel)() From {
            New ToolBarButtonViewModel() With {
.Content = "Button 9"
},
            New ToolBarButtonViewModel() With {
.Content = "Button 10"
}
        }
    }
}
        End Function
    End Class
    ' << radtoolbar-features-radtoolbartray-overview-block_5-vb


End Namespace
