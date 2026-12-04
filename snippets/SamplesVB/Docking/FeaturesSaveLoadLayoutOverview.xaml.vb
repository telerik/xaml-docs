Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports System.IO.IsolatedStorage

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesSaveLoadLayoutOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-save-load-layout-overview-block_3-vb
        Private Function SaveLayout() As String
            Dim xml As String
            ' Save your layout for example in the isolated storage.
            Using storage As IsolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication()
                Using isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Create)
                    Me.radDocking.SaveLayout(isoStream)
                    isoStream.Seek(0, SeekOrigin.Begin)
                    Dim reader As StreamReader = New StreamReader(isoStream)
                    xml = reader.ReadToEnd()
                End Using
            End Using
            ' Return the generated XML
            Return xml
        End Function
        ' << raddocking-features-save-load-layout-overview-block_3-vb

        ' >> raddocking-features-save-load-layout-overview-block_5-vb
        Private Sub LoadLayout()
            ' Load your layout from the isolated storage.
            Using storage As IsolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication()
                Using isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Open)
                    Me.radDocking.LoadLayout(isoStream)
                End Using
            End Using
        End Sub
        ' << raddocking-features-save-load-layout-overview-block_5-vb

        ' >> raddocking-features-save-load-layout-overview-block_7-vb
        Public Sub SaveLayout(destination As Stream, raiseEventsIfNoSerializationTag As Boolean)

        End Sub
        ' << raddocking-features-save-load-layout-overview-block_7-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Docking.SaveLoadLayoutOverviewExample4
    Public Class FeaturesSaveLoadLayoutOverviewAssemblyStore
        Private radDocking As RadDocking = New RadDocking()

        ' >> raddocking-features-save-load-layout-overview-block_4-vb
        Private Function SaveLayout() As String
            Dim xml As String
            ' Save your layout for example in the isolated storage.
            Using storage As IsolatedStorageFile = IsolatedStorageFile.GetUserStoreForAssembly()
                Using isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Create)
                    radDocking.SaveLayout(isoStream)
                    isoStream.Seek(0, SeekOrigin.Begin)
                    Dim reader As StreamReader = New StreamReader(isoStream)
                    xml = reader.ReadToEnd()
                End Using
            End Using
            ' Return the generated XML
            Return xml
        End Function
        ' << raddocking-features-save-load-layout-overview-block_4-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Docking.SaveLoadLayoutOverviewExample6
    Public Class FeaturesSaveLoadLayoutOverviewAssemblyLoad
        Private radDocking As RadDocking = New RadDocking()

        ' >> raddocking-features-save-load-layout-overview-block_6-vb
        Private Sub LoadLayout()
            ' Load your layout from the isolated storage.
            Using storage As IsolatedStorageFile = IsolatedStorageFile.GetUserStoreForAssembly()
                Using isoStream = storage.OpenFile("RadDocking_Layout.xml", FileMode.Open)
                    radDocking.LoadLayout(isoStream)
                End Using
            End Using
        End Sub
        ' << raddocking-features-save-load-layout-overview-block_6-vb
    End Class
End Namespace
