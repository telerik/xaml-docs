Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class AppearanceCustomizingTabitems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-appearance-customizing-tabitems-block_4-vb
        Public Class TabInfo
            Public Property Header As String
            Public Property Content As String
        End Class
        ' << radtabcontrol-appearance-customizing-tabitems-block_4-vb

        ' >> radtabcontrol-appearance-customizing-tabitems-block_5-vb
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
        ' << radtabcontrol-appearance-customizing-tabitems-block_5-vb

    End Class
End Namespace
