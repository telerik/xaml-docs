Imports System
Imports WpfApplication.SamplesCS.TreeView.PopulatingWithDataDatabindingToAdonetServiceModel

Namespace WpfApplication.SamplesCS.TreeView






    Public Class NorthwindDataSource
        Friend Shared Sub BeginLoadingProducts(category As Categories)
            Throw New NotImplementedException()
        End Sub

        Friend Sub BeginLoadingProducts(category As PopulatingWithDataDatabindingToWcfServiceModel.Categories)
            Throw New NotImplementedException()
        End Sub
    End Class





    Public Class ServiceFacade
        Public Shared ReadOnly Property Instance As ServiceFacade = New ServiceFacade()

        Public Property Drives As Object
    End Class

    Public Class File
    End Class

    Public Class Directory
    End Class

    Public Class Drive
    End Class









End Namespace
