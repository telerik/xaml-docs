Imports System.Windows
Imports Telerik.Windows.Cloud
Imports System
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.CloudUpload
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radcloudupload-getting-started-example_2_creating_a_dummy_storage_and_file_classes-vb
    Public Module DummyStorage
        Private _StorageFiles As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.CloudUpload.StorageFile)

        Public Property StorageFiles As ObservableCollection(Of StorageFile)
            Get
                Return _StorageFiles
            End Get
            Private Set(value As ObservableCollection(Of StorageFile))
                _StorageFiles = value
            End Set
        End Property

        Sub New()
            StorageFiles = New ObservableCollection(Of StorageFile)()
        End Sub
    End Module

    Public Class StorageFile
        Public Property Name As String
        Public Property Size As Long

        Public Sub New(name As String, size As Long)
            Me.Name = name
            Me.Size = size
        End Sub
    End Class
    ' << radcloudupload-getting-started-example_2_creating_a_dummy_storage_and_file_classes-vb

    ' >> radcloudupload-getting-started-example_3_implementing_a_dummy_iclouduploadprovider_that_uploads_files_to_the_storage-vb
    Public Class DummyProvider
        Implements ICloudUploadProvider
        Private random As Random = New Random()

        Public Function UploadFileAsync(fileName As String, fileStream As Stream, uploadProgressChanged As CloudUploadFileProgressChanged, cancellationToken As CancellationToken) As Task(Of Object) Implements ICloudUploadProvider.UploadFileAsync
            Return Task.Factory.StartNew(Function() UploadFile(fileName, fileStream, uploadProgressChanged, cancellationToken), cancellationToken)
        End Function

        Private Function UploadFile(fileName As String, fileStream As Stream, uploadProgressChanged As CloudUploadFileProgressChanged, cancellationToken As CancellationToken) As Object
            Dim fileLength = fileStream.Length
            Dim uploadIterations = random.Next(10, 40)
            Dim chunkSize As Integer = fileLength / uploadIterations

            For i = 0 To uploadIterations - 1
                cancellationToken.ThrowIfCancellationRequested()
                uploadProgressChanged(i * chunkSize)
                Thread.Sleep(random.Next(200, 900))
            Next

            uploadProgressChanged(fileLength)

            SyncLock StorageFiles
                Call StorageFiles.Add(New StorageFile(fileName, fileLength))
            End SyncLock
            Return fileName
        End Function
    End Class
    ' << radcloudupload-getting-started-example_3_implementing_a_dummy_iclouduploadprovider_that_uploads_files_to_the_storage-vb
End Namespace
