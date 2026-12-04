Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class AppearanceCustomizingSelectedTabContent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-appearance-customizing-selected-tab-content-block_1-vb
        Public Class TabInfo
            Public Property Header As String
            Public Property Content As String
        End Class
        ' << radtabcontrol-appearance-customizing-selected-tab-content-block_1-vb

        ' >> radtabcontrol-appearance-customizing-selected-tab-content-block_2-vb
        Public Sub SetDataContext()
            DataContext = New ObservableCollection(Of TabInfo)() From {
   New TabInfo() With {
        .Header = "Home",
        .Content = "Home content"
    },
   New TabInfo() With {
        .Header = "Insert",
        .Content = "Insert content"
    },
   New TabInfo() With {
        .Header = "Settings",
        .Content = "Settings content"
    }
}
        End Sub
        ' << radtabcontrol-appearance-customizing-selected-tab-content-block_2-vb

    End Class
End Namespace
