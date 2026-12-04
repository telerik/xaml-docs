Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Docking
Imports System.Linq
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesNavigator
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-navigator-example_2_handling_the_opening_event-vb
        Private Sub DockingNavigator_Opening(sender As Object, e As NavigatorOpeningEventArgs)
            Dim navigatorViewModel = TryCast(TryCast(sender, DockingNavigator).DataContext, NavigatorViewModel)

            ' Preventing a specific pane from being shown in the navigator
            Dim itemToRemove = navigatorViewModel.ItemModels.FirstOrDefault(Function(m) Equals(m.Header.ToString(), "Pane 1"))
            navigatorViewModel.ItemModels.Remove(itemToRemove)
        End Sub
        ' << raddocking-features-navigator-example_2_handling_the_opening_event-vb
    End Class
End Namespace
