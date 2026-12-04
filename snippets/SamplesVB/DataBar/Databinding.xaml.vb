Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.DataBar
    Public Partial Class Databinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatabar-databinding-example_1_creating_a_sample_model_containing_information_about_the_data_bars-vb
        Public Class Product
            Public Property Value1 As Integer
            Public Property Value2 As Integer

            Public Property Ints As IEnumerable(Of Integer)
            Public Property Items As IEnumerable(Of Item)
        End Class

        Public Class Item
            Public Property Val As Double
            Public Property Name As String
        End Class
        ' << raddatabar-databinding-example_1_creating_a_sample_model_containing_information_about_the_data_bars-vb

        Private Sub SetUpModel()
            ' >> raddatabar-databinding-example_2_setting_up_the_model-vb
            Dim items = New List(Of Item)() From {
    New Item With {
        .Val = 9,
        .Name = "nine"
    },
    New Item With {
        .Val = 10,
        .Name = "ten"
    },
    New Item With {
        .Val = 11,
        .Name = "eleven"
    },
    New Item With {
        .Val = 20,
        .Name = "twenty"
    },
    New Item With {
        .Val = 22,
        .Name = "twenty two"
    },
    New Item With {
        .Val = 90,
        .Name = "ninety"
    },
    New Item With {
        .Val = -9,
        .Name = "-nine"
    },
    New Item With {
        .Val = -10,
        .Name = "-ten"
    },
    New Item With {
        .Val = -11,
        .Name = "-eleven"
    },
    New Item With {
        .Val = -20,
        .Name = "-twenty"
    },
    New Item With {
        .Val = -100,
        .Name = "-hundred"
    }
}

            DataContext = New Product() With {
                .Value1 = 20,
                .Value2 = 30,
                .Ints = New List(Of Integer)() From {
                    5,
                    6,
                    7,
                    8,
                    9
                },
                .Items = items
            }
            ' << raddatabar-databinding-example_2_setting_up_the_model-vb
        End Sub
    End Class
End Namespace
