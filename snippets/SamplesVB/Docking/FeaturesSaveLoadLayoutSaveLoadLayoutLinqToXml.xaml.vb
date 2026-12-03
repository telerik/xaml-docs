Imports System.Windows
Imports System.IO
Imports System.Xml.Linq

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesSaveLoadLayoutSaveLoadLayoutLinqToXml
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_2-vb
        Private dockingLayout As XElement

        Private Sub OnSaveLayoutButtonClick(sender As Object, e As RoutedEventArgs)
            dockingLayout = GetXLayoutAsElement()
        End Sub

        Private Function GetXLayoutAsElement() As XElement
            Dim destinationStream = New MemoryStream()
            Me.radDocking.SaveLayout(destinationStream)
            destinationStream.Seek(0, SeekOrigin.Begin)

            Return XElement.Load(destinationStream)
        End Function
        ' << raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_2-vb

        ' >> raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_3-vb
        Private Sub OnLoadLayoutButtonClick(sender As Object, e As RoutedEventArgs)
            Dim sourceAsStream As MemoryStream = New MemoryStream()
            dockingLayout.Save(sourceAsStream)
            sourceAsStream.Seek(0, SeekOrigin.Begin)
            Me.radDocking.LoadLayout(sourceAsStream)
        End Sub
        ' << raddocking-features-save-load-layout-save-load-layout-linq-to-xml-block_3-vb
    End Class
End Namespace
