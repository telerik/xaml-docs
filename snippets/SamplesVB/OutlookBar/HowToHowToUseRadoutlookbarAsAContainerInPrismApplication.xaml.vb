Imports Telerik.Windows.Controls
Imports Prism.Modularity
Imports Prism.Navigation.Regions

Namespace WpfApplication.SamplesCS.OutlookBar
    Public Partial Class HowToHowToUseRadoutlookbarAsAContainerInPrismApplication
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_2-vb
        Public Sub InitializeMethod()
            ' Register views here.
            Me.regionManager.RegisterViewWithRegion("OutlookBarRegion", Function() New ModuleAView().OutlookBarItem)
        End Sub
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_2-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_3-vb
        Private Sub Application_Startup(sender As Object, e As StartupEventArgs)
            Dim bootstrapper As Bootstrapper = New Bootstrapper()
            bootstrapper.Run()
        End Sub
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_3-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_4-vb
        Public Class ModuleA
            Inherits IModule
            Private container As IUnityContainer
            Private regionManager As IRegionManager

            Public Sub New(regionManager As IRegionManager, container As IUnityContainer)
                Me.regionManager = regionManager
                Me.container = container
            End Sub

            Public Sub Initialize()
                ' Register views here.
            End Sub
        End Class
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_4-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_6-vb
        Public Sub Initialized()
            ' Register views here.
            Me.regionManager.RegisterViewWithRegion("OutlookBarRegion", Function() New ModuleAView())
        End Sub
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_6-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_7-vb
        Protected Overrides Function GetModuleCatalog() As IModuleCatalog
            Dim catalog As ModuleCatalog = New ModuleCatalog()
            catalog.AddModule(GetType(ModuleA.ModuleA))
            Return catalog
        End Function
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_7-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_8-vb
        Public Sub New()
            InitializeComponent()
            ItemHeader = "ModuleA"
        End Sub

        Public Property ItemHeader As String
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_8-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_10-vb
        Public Sub New()
            Me.InitializeComponent()
            ItemHeader = "ModuleA"
            Telerik.Windows.Controls.TextSearch.SetText(Me, "ModuleA")
        End Sub
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_10-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_13-vb
        Public Sub New()
            InitializeComponent()
        End Sub
        Public ReadOnly Property OutlookBarItemProp As RadOutlookBarItem
            Get
                Return Me.outlookBarItem1
            End Get
        End Property
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_13-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_14-vb
        Public Sub Initialize()
            ' Register views here.
            Me.regionManager.RegisterViewWithRegion("OutlookBarRegion", Function() New ModuleAView().OutlookBarItem)
        End Sub
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_14-vb

        ' >> radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_15-vb
        Public Sub New()
            InitializeComponent()
            Me.LayoutRoot.Children.Clear()
        End Sub

        Public ReadOnly Property OutlookBarItem As RadOutlookBarItem
            Get
                Return Me.outlookBarItem1
            End Get
        End Property
        ' << radoutlookbar-how-to-how-to-use-radoutlookbar-as-a-container-in-prism-application-block_15-vb

    End Class
End Namespace
