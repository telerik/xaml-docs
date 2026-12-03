Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Docking
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesPanesPanesource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Docking.PanesourceExample1
    ' >> raddocking-features-panes-panesource-block_1-vb
    Public Class ViewModel
        Inherits ViewModelBase
        Private panesField As ObservableCollection(Of RadPane)

        Public Sub New()

        End Sub

        Public Property Panes As ObservableCollection(Of RadPane)
            Get
                Return panesField
            End Get

            Set(value As ObservableCollection(Of RadPane))
                If panesField IsNot value Then
                    panesField = value
                    OnPropertyChanged(Function() Panes)
                End If
            End Set
        End Property
    End Class
    ' << raddocking-features-panes-panesource-block_1-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking.PanesourceExample2
    ' >> raddocking-features-panes-panesource-block_2-vb
    Public Class ViewModel
        Inherits ViewModelBase
        Private panesField As ObservableCollection(Of RadPane)

        Public Sub New()
            Panes = New ObservableCollection(Of RadPane)() From {
    New RadPane() With {
    .Header = "Pane 1"
},
    New RadPane() With {
    .Header = "Pane 2"
},
    New RadPane() With {
    .Header = "Pane 3"
}
}
        End Sub

        Public Property Panes As ObservableCollection(Of RadPane)
            Get
                Return panesField
            End Get

            Set(value As ObservableCollection(Of RadPane))
                If panesField IsNot value Then
                    panesField = value
                    OnPropertyChanged(Function() Panes)
                End If
            End Set
        End Property
    End Class
    ' << raddocking-features-panes-panesource-block_2-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking.PanesourceExample4
    ' >> raddocking-features-panes-panesource-block_4-vb
    Public Class ViewModel
        Inherits ViewModelBase
        Private panesField As ObservableCollection(Of RadPane)

        Public Sub New()
            Panes = New ObservableCollection(Of RadPane)() From {
    New RadPane() With {
    .Header = "Bottom Pane 1",
    .Tag = "Bottom"
},
    New RadPane() With {
    .Header = "Bottom Pane 2",
    .Tag = "Bottom"
},
    New RadPane() With {
    .Header = "Left Pane",
    .Tag = "Left"
}
}
        End Sub

        Public Property Panes As ObservableCollection(Of RadPane)
            Get
                Return panesField
            End Get

            Set(value As ObservableCollection(Of RadPane))
                If panesField IsNot value Then
                    panesField = value
                    OnPropertyChanged(Function() Panes)
                End If
            End Set
        End Property
    End Class
    ' << raddocking-features-panes-panesource-block_4-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking.PanesourceExample6
    ' >> raddocking-features-panes-panesource-block_6-vb
    Public Class CustomDockingPanesFactory
        Inherits DockingPanesFactory

    End Class
    ' << raddocking-features-panes-panesource-block_6-vb
End Namespace

Namespace WpfApplication.SamplesCS.Docking
    ' >> raddocking-features-panes-panesource-block_7-vb
    Public Class CustomDockingPanesFactory
        Inherits DockingPanesFactory
        Protected Overrides Sub AddPane(radDocking As RadDocking, pane As RadPane)
            Dim tag = pane.Tag.ToString()
            Dim paneGroup = TryCast(radDocking.SplitItems.ToList().FirstOrDefault(Function(i) i.Control.Name.Contains(tag)), RadPaneGroup)

            If paneGroup IsNot Nothing Then
                paneGroup.Items.Add(pane)
            Else
                MyBase.AddPane(radDocking, pane)
            End If
        End Sub
    End Class
    ' << raddocking-features-panes-panesource-block_7-vb
End Namespace
