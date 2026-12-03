Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports Telerik.Windows.Controls.SyntaxEditor.Taggers
Imports System.Windows.Shapes
Imports System.Windows.Media
Imports Telerik.Windows.SyntaxEditor.Core.Text
Imports Telerik.Windows.Controls.SyntaxEditor.UI.Margins
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesMargins
        Inherits Window
        Private bookmarksMarginField As BookmarksMargin
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-margins-block_4-vb
            bookmarksMarginField = New BookmarksMargin(Me.syntaxEditor)
            Me.syntaxEditor.Margins.ScrollableLeft.Insert(0, bookmarksMarginField)
            ' << radsyntaxeditor-features-margins-block_4-vb

            ' >> radsyntaxeditor-features-margins-block_5-vb
            Me.syntaxEditor.Document = New TextDocument()
            Me.syntaxEditor.Margins.ScrollableLeft.Clear()

            ' << radsyntaxeditor-features-margins-block_5-vb
        End Sub



        ' >> radsyntaxeditor-features-margins-block_3-vb
        ''' <summary>
        ''' A margin holding a collection of bookmarks to highlight lines of the RadSyntaxEditor control.
        ''' </summary>
        Public Class BookmarksMargin
            Inherits IndicatorsMargin(Of Shapes.Path)
            Private stringToGeometryConverter As TypeConverter
            Private bookmarkGeometry As Geometry

            Shared Sub New()
                Call BackgroundProperty.OverrideMetadata(GetType(BookmarksMargin), New FrameworkPropertyMetadata(New SolidColorBrush(Color.FromArgb(255, 200, 200, 200))))
            End Sub

            ''' <summary>
            ''' Initializes a new instance of the <seecref="BookmarksMargin"/> class.
            ''' </summary>
            ''' <paramname="syntaxEditor">The RadSyntaxEditor instance.</param>
            Public Sub New(syntaxEditor As RadSyntaxEditor)
                MyBase.New(syntaxEditor)
                IndicatorBrush = New SolidColorBrush(Color.FromArgb(255, 70, 70, 70))
                stringToGeometryConverter = TypeDescriptor.GetConverter(GetType(Geometry))
                Dim data = "M15,5H8C6.9,5,6,5.9,6,7v3h3v11l4-3l4,3V7C17,5.9,16.1,5,15,5z M9,9H7V7c0-0.6,0.4-1,1-1h1V9z"
                bookmarkGeometry = CType(stringToGeometryConverter.ConvertFrom(data), Geometry)
            End Sub

            ''' <summary>
            ''' Called when an indicator needs to be updated. This can happen when the indicator is
            ''' first created, when it is brought inside or outside of the viewport or when
            ''' the EditorFontSize property of the RadSyntaxEditor or the IndicatorBrush property
            ''' of the margin change.
            ''' </summary>
            ''' <paramname="path">The Path to update.</param>
            ''' <paramname="lineNumber">The line number the indicator is placed on.</param>
            Protected Overrides Sub UpdateIndicator(path As Shapes.Path, lineNumber As Integer)
                If path.Data IsNot bookmarkGeometry Then
                    path.Data = bookmarkGeometry
                End If

                If path.Stretch <> Stretch.UniformToFill Then
                    path.Stretch = Stretch.UniformToFill
                End If

                If path.Width <> Editor.EditorFontSize Then
                    path.Width = Editor.EditorFontSize
                End If

                If path.Height <> Editor.EditorFontSize Then
                    path.Height = Editor.EditorFontSize
                End If

                If path.Fill IsNot IndicatorBrush Then
                    path.Fill = IndicatorBrush
                End If
            End Sub
        End Class
        ' << radsyntaxeditor-features-margins-block_3-vb



    End Class
    Friend Class Wrapper55
        Private syntaxEditor1 As RadSyntaxEditor

        Public Property syntaxEditor As RadSyntaxEditor
            Get
                Return syntaxEditor1
            End Get
            Set(value As RadSyntaxEditor)
                syntaxEditor1 = value
            End Set
        End Property



        Public Partial Class MainWindow
            Inherits Window
            Private syntaxEditor As RadSyntaxEditor
            ' >> radsyntaxeditor-features-margins-block_2-vb
            Public Sub SetRadSyntaxEditor()
                Using reader As StreamReader = New StreamReader("../../Files/MainWindow.xaml.cs")
                    syntaxEditor.Document = New TextDocument(reader)
                End Using

                Dim foldingTagger = New CSharpFoldingTagger(syntaxEditor)
                syntaxEditor.TaggersRegistry.RegisterTagger(foldingTagger)

                syntaxEditor.Margins.Left.Add(New Rectangle() With {
                    .Fill = Brushes.Yellow,
                    .Width = 20
                })
                syntaxEditor.Margins.Right.Add(New Rectangle() With {
                    .Fill = Brushes.Green,
                    .Width = 20
                })
                syntaxEditor.Margins.Top.Add(New Rectangle() With {
                    .Fill = Brushes.Red,
                    .Height = 20
                })
                syntaxEditor.Margins.Bottom.Add(New Rectangle() With {
                    .Fill = Brushes.Brown,
                    .Height = 20
                })
                syntaxEditor.Margins.ScrollableLeft.Add(New Rectangle() With {
                    .Fill = Brushes.Brown,
                    .Width = 20
                })
                syntaxEditor.Margins.ScrollableRight.Add(New Rectangle() With {
                    .Fill = Brushes.Purple,
                    .Width = 20
                })
                syntaxEditor.Margins.ScrollableTop.Add(New Rectangle() With {
                    .Fill = Brushes.Pink,
                    .Height = 20
                })
                syntaxEditor.Margins.ScrollableBottom.Add(New Rectangle() With {
                    .Fill = Brushes.Black,
                    .Height = 20
                })
            End Sub
            ' << radsyntaxeditor-features-margins-block_2-vb
        End Class

    End Class
End Namespace
