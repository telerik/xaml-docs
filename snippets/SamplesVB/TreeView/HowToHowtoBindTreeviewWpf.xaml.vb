Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToHowtoBindTreeviewWpf
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radtreeview-how-to-howto-bind-treeview-wpf-block_8-vb
        Public Enum Category
            Amphibians
            Bears
            Canines
            Spiders
            Primates
            BigCats
        End Enum
        ' << radtreeview-how-to-howto-bind-treeview-wpf-block_8-vb
        Friend Class Wrapeer

            ' >> radtreeview-how-to-howto-bind-treeview-wpf-block_10-vb
            Public Class Animal
                Public Sub New(name As String, category As Category)
                    Me.Name = name
                    Me.Category = category
                End Sub
                Public Property Name As String
                Public Property Category As Category
                Public ReadOnly Property AnimalList As IEnumerable(Of Animal)
                    Get
                        Dim lAnimalList As List(Of Animal) = New List(Of Animal)()
                        lAnimalList.Add(New Animal("California Newt", Category.Amphibians))
                        lAnimalList.Add(New Animal("Giant Panda", Category.Bears))
                        lAnimalList.Add(New Animal("Coyote", Category.Canines))
                        lAnimalList.Add(New Animal("Golden Silk Spader", Category.Spiders))
                        lAnimalList.Add(New Animal("Mandrill", Category.Primates))
                        lAnimalList.Add(New Animal("Black Bear", Category.Bears))
                        lAnimalList.Add(New Animal("Jaguar", Category.BigCats))
                        lAnimalList.Add(New Animal("Bornean Gibbon", Category.Primates))
                        lAnimalList.Add(New Animal("African Wildcat", Category.BigCats))
                        lAnimalList.Add(New Animal("Artic Fox", Category.Canines))
                        lAnimalList.Add(New Animal("Tomato Frog", Category.Amphibians))
                        lAnimalList.Add(New Animal("Grizzly Bear", Category.Bears))
                        lAnimalList.Add(New Animal("Dingo", Category.Canines))
                        lAnimalList.Add(New Animal("Gorilla", Category.Primates))
                        lAnimalList.Add(New Animal("Green Tree Frog", Category.Amphibians))
                        lAnimalList.Add(New Animal("Bald Vakari", Category.Primates))
                        lAnimalList.Add(New Animal("Polar Bear", Category.Bears))
                        lAnimalList.Add(New Animal("Black Widow Spider", Category.Spiders))
                        lAnimalList.Add(New Animal("Bat-Eared Fox", Category.Canines))
                        lAnimalList.Add(New Animal("Cheetah", Category.BigCats))
                        Return lAnimalList.AsEnumerable()
                    End Get
                End Property
            End Class
        End Class
        ' << radtreeview-how-to-howto-bind-treeview-wpf-block_10-vb
    End Class
    ' >> radtreeview-how-to-howto-bind-treeview-wpf-block_6-vb
    Public Class Animal
        Public Sub New(name As String, category As Category)
            Me.Name = name
            Me.Category = category
        End Sub
        Public Sub New()
        End Sub
        Public Property Name As String
        Public Property Category As Category
    End Class
    ' << radtreeview-how-to-howto-bind-treeview-wpf-block_6-vb
End Namespace
