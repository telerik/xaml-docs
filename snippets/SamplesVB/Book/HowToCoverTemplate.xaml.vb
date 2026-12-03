Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Book
    Public Partial Class HowToCoverTemplate
        Inherits Window
        Private radBook1 As RadBook = New RadBook()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radbook-how-to-cover-template-block_5-vb
            radBook1.ItemsSource = Enumerable.Range(0, 10)
            ' << radbook-how-to-cover-template-block_5-vb
        End Sub

    End Class

    ' >> radbook-how-to-cover-template-block_2-vb
    ''' <summary>
    ''' DataTemplateSelector responsible for picking template for the back cover page and every consecutive left page.
    ''' </summary>
    Public Class LeftPageTemplateSelector
        Inherits DataTemplateSelector
        ''' <summary>
        ''' Gets or sets the back cover template.
        ''' </summary>
        ''' <value>The back cover template.</value>
        Public Property BackCoverTemplate As DataTemplate
        ''' <summary>
        ''' Gets or sets template for every left page in the book, except only in the case of a last page.
        ''' </summary>
        ''' <value>The left page template.</value>
        Public Property LeftPageTemplate As DataTemplate
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim page As RadBookItem = TryCast(container, RadBookItem)
            ' we need an instance of the book so that we can determine the whether the current page is the last page.
            Dim book As RadBook = TryCast(ItemsControl.ItemsControlFromItemContainer(container), RadBook)
            ' Using the index property, we can determine whether the page is last page or it is one of the inner left pages.
            If page.Index = book.Items.Count - 1 Then
                Return BackCoverTemplate
            Else
                Return LeftPageTemplate
            End If
        End Function
    End Class
    ''' <summary>
    ''' DataTemplateSelector responsible for picking template for the fron cover page and every consecutive right page.
    ''' </summary>
    Public Class RightPageTemplateSelector
        Inherits DataTemplateSelector
        ''' <summary>
        ''' Gets or sets the front cover template.
        ''' </summary>
        ''' <value>The front cover template.</value>
        Public Property FrontCoverTemplate As DataTemplate
        ''' <summary>
        ''' Gets or sets template for every right page in the book, except only in the case of a first page.
        ''' </summary>
        ''' <value>The right page template.</value>
        Public Property RightPageTemplate As DataTemplate
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim page As RadBookItem = TryCast(container, RadBookItem)
            ' Using the index property, we can determine whether the page is first page or it is one of the inner right pages.
            If page.Index = 0 Then
                Return FrontCoverTemplate
            Else
                Return RightPageTemplate
            End If
        End Function
    End Class
    ' << radbook-how-to-cover-template-block_2-vb
End Namespace
