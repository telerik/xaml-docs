Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Media
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Selection
Imports Telerik.Windows.Documents.UI
Imports Direction = Telerik.Windows.Documents.Selection.Direction

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetSelectionAppearance()
            ' >> radrichtextbox-features-selection-block_3-vb
            Me.radRichTextBox.SelectionFill = New SolidColorBrush(Colors.Red)
            Me.radRichTextBox.SelectionFill.Opacity = 0.2
            Me.radRichTextBox.SelectionStroke = Brushes.DarkRed
            ' << radrichtextbox-features-selection-block_3-vb
        End Sub

        Private Sub SelectCurrentWord()
            ' >> radrichtextbox-features-selection-block_5-vb
            Dim startPosition As DocumentPosition = New DocumentPosition(Me.radRichTextBox.Document.CaretPosition)
            Dim endPosition As DocumentPosition = New DocumentPosition(startPosition)
            startPosition.MoveToCurrentWordStart()
            endPosition.MoveToCurrentWordEnd()
            Me.radRichTextBox.Document.Selection.SetSelectionStart(startPosition)
            Me.radRichTextBox.Document.Selection.AddSelectionEnd(endPosition)
            ' << radrichtextbox-features-selection-block_5-vb
        End Sub

        Private Sub DeleteSelectedParagraph()
            ' >> radrichtextbox-features-selection-block_7-vb
            Dim selectedText As String = Me.radRichTextBox.Document.Selection.GetSelectedText()

            If selectedText.Contains("Test") Then
                Me.radRichTextBox.Document.Selection.Clear()
                Dim currentParagraph As Paragraph = Me.radRichTextBox.Document.CaretPosition.GetCurrentParagraph()

                Me.radRichTextBox.Document.Selection.AddDocumentElementToSelection(currentParagraph)
                Me.radRichTextBox.Delete(True)
            End If
            ' << radrichtextbox-features-selection-block_7-vb
        End Sub

        Private Sub ConfigureSelectedTable(SetTableProperties As Action)
            ' >> radrichtextbox-features-selection-block_9-vb
            Dim selectionRange As SelectionRange = Me.radRichTextBox.Document.Selection.Ranges.First()
            If selectionRange.RangeType = SelectionRangeType.Table Then
                SetTableProperties()
            End If
            ' << radrichtextbox-features-selection-block_9-vb
        End Sub

        Private Sub SelectMatchingWords()
            ' >> radrichtextbox-features-selection-block_11-vb
            Dim position As DocumentPosition = New DocumentPosition(Me.radRichTextBox.Document)
            Do
                'GetCurrentSpan().Text returns the word at the position
                Dim word As String = position.GetCurrentSpanBox().Text
                If word.Contains("RadRichTextBox") Then
                    Dim wordEndPosition As DocumentPosition = New DocumentPosition(position)
                    wordEndPosition.MoveToCurrentWordEnd()
                    Me.radRichTextBox.Document.Selection.AddSelectionStart(position)
                    Me.radRichTextBox.Document.Selection.AddSelectionEnd(wordEndPosition)

                End If
            Loop While position.MoveToNextWordStart()
            ' << radrichtextbox-features-selection-block_11-vb
        End Sub

        ' >> radrichtextbox-features-selection-block_12-vb
        Public Class CustomSelectionHandler
            Inherits KeyboardSelectionHandler
            Public Sub New(document As RadDocument)
                MyBase.New(document)
            End Sub

            Public Overrides Sub MoveActiveEnd(unit As NavigationUnit, direction As Direction)
                MyBase.MoveActiveEnd(unit, direction)

                Dim document = Me.Document
                Dim position = document.CaretPosition
                ' update the document position
            End Sub
        End Class
        ' << radrichtextbox-features-selection-block_12-vb

        ' >> radrichtextbox-features-selection-block_13-vb
        Private Sub RadRichTextBox_Loaded(sender As Object, e As RoutedEventArgs)
            Dim documentPresenter = CType(Me.radRichTextBox.ActiveEditorPresenter, DocumentPresenterBase)
            documentPresenter.KeyboardSelectionHandler = New CustomSelectionHandler(Me.radRichTextBox.Document)
        End Sub
        ' << radrichtextbox-features-selection-block_13-vb

        ' >> radrichtextbox-features-selection-block_14-vb
        Public Class CustomMouseSelectionHandler
            Inherits MouseSelectionHandler
            Private currentDocument As RadDocument
            Private predefinedSingleClickWordsField As List(Of String)

            Friend ReadOnly Property PredefinedSingleClickWords As List(Of String)
                Get
                    If predefinedSingleClickWordsField Is Nothing Then
                        predefinedSingleClickWordsField = New List(Of String)()
                    End If
                    Return predefinedSingleClickWordsField
                End Get
            End Property

            Public Sub New(document As RadDocument, presenter As DocumentPresenterBase)
                MyBase.New(document, presenter)
                currentDocument = document
            End Sub

            Public Overrides Sub RegisterDocumentMouseUp(Optional source As SourceType = SourceType.Mouse, Optional position As Point? = Nothing)
                MyBase.RegisterDocumentMouseUp(source, position)
                TrySelectWordUnderMouse()
            End Sub

            Public Function TrySelectWordUnderMouse() As Boolean
                Dim position = currentDocument.CaretPosition
                Dim clickedInlineBox = position.GetCurrentInlineBox()

                If predefinedSingleClickWordsField.Any(Function(x) x.ToLower().Equals(clickedInlineBox.Text.ToLower())) Then
                    Dim startPosition As DocumentPosition = New DocumentPosition(position)
                    Dim endPosition As DocumentPosition = New DocumentPosition(startPosition)
                    startPosition.MoveToCurrentWordStart()
                    endPosition.MoveToCurrentWordEnd()
                    currentDocument.Selection.SetSelectionStart(startPosition)
                    currentDocument.Selection.AddSelectionEnd(endPosition)
                    Return True
                End If
                Return False
            End Function

            ' Below you can see other methods that can be overridden:

            Protected Overrides Sub RegisterDocumentMultipleMouseDown(ctrlPressed As Boolean, shiftPressed As Boolean, position As Point)
                MyBase.RegisterDocumentMultipleMouseDown(ctrlPressed, shiftPressed, position)
            End Sub

            Public Overrides Sub RegisterDocumentMouseRightButtonDown(originalSource As UIElement, Optional source As SourceType = SourceType.Mouse)
                MyBase.RegisterDocumentMouseRightButtonDown(originalSource, source)
            End Sub

            Public Overrides Sub RegisterDocumentMouseDown(ctrlPressed As Boolean, shiftPressed As Boolean, position As Point, Optional originalSource As UIElement = Nothing, Optional source As SourceType = SourceType.Mouse)
                MyBase.RegisterDocumentMouseDown(ctrlPressed, shiftPressed, position, originalSource, source)
            End Sub

            Public Overrides Sub RegisterDocumentMouseMove(position As Point, Optional source As SourceType = SourceType.Mouse)
                MyBase.RegisterDocumentMouseMove(position, source)
            End Sub

            Protected Overrides Sub RegisterDocumentSingleMouseDown(ctrlPressed As Boolean, shiftPressed As Boolean, position As Point, originalSource As UIElement)
                MyBase.RegisterDocumentSingleMouseDown(ctrlPressed, shiftPressed, position, originalSource)
            End Sub
        End Class
        ' << radrichtextbox-features-selection-block_14-vb

        Private NotInheritable Class MouseSelectionExample
            ' >> radrichtextbox-features-selection-block_15-vb
            Private Sub RadRichTextBox_Loaded(sender As Object, e As RoutedEventArgs)
                UpdateMouseSelectionHandler(CType(sender, RadRichTextBox))
            End Sub

            Private Sub RadRichTextBox_DocumentChanged(sender As Object, e As EventArgs)
                UpdateMouseSelectionHandler(CType(sender, RadRichTextBox))
            End Sub

            Private Sub UpdateMouseSelectionHandler(rtb As RadRichTextBox)
                Dim presenter = TryCast(rtb.ActiveEditorPresenter, DocumentPresenterBase)
                If presenter IsNot Nothing Then
                    Dim selectionHandler = New CustomMouseSelectionHandler(rtb.Document, presenter)
                    selectionHandler.PredefinedSingleClickWords.Add("Telerik")
                    selectionHandler.PredefinedSingleClickWords.Add("Microsoft")
                    selectionHandler.PredefinedSingleClickWords.Add("NET")
                    presenter.MouseSelectionHandler = selectionHandler
                End If
            End Sub
            ' << radrichtextbox-features-selection-block_15-vb
        End Class

    End Class
End Namespace
