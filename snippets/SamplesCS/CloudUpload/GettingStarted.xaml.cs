using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Cloud;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.CloudUpload
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }
    }

    // >> radcloudupload-getting-started-example_2_creating_a_dummy_storage_and_file_classes-cs
    public static class DummyStorage
    {
        public static ObservableCollection<StorageFile> StorageFiles { get; private set; }

        static DummyStorage()
        {
            StorageFiles = new ObservableCollection<StorageFile>();
        }
    }

    public class StorageFile
    {
        public string Name { get; set; }
        public long Size { get; set; }

        public StorageFile(string name, long size)
        {
            this.Name = name;
            this.Size = size;
        }
    }
    // << radcloudupload-getting-started-example_2_creating_a_dummy_storage_and_file_classes-cs

    // >> radcloudupload-getting-started-example_3_implementing_a_dummy_iclouduploadprovider_that_uploads_files_to_the_storage-cs
    public class DummyProvider : ICloudUploadProvider
    {
        Random random = new Random();

        public Task<object> UploadFileAsync(string fileName, Stream fileStream, CloudUploadFileProgressChanged uploadProgressChanged, CancellationToken cancellationToken)
        {
            return System.Threading.Tasks.Task.Factory.StartNew<object>(() => UploadFile(fileName, fileStream, uploadProgressChanged, cancellationToken), cancellationToken);
        }

        private object UploadFile(string fileName, Stream fileStream, CloudUploadFileProgressChanged uploadProgressChanged, CancellationToken cancellationToken)
        {
            var fileLength = fileStream.Length;
            int uploadIterations = this.random.Next(10, 40);
            int chunkSize = (int)(fileLength / uploadIterations);

            for (int i = 0; i < uploadIterations; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                uploadProgressChanged(i * chunkSize);
                Thread.Sleep(this.random.Next(200, 900));
            }

            uploadProgressChanged(fileLength);

            lock (DummyStorage.StorageFiles)
            {
                DummyStorage.StorageFiles.Add(new StorageFile(fileName, fileLength));
            }
            return fileName;
        }
    }
    // << radcloudupload-getting-started-example_3_implementing_a_dummy_iclouduploadprovider_that_uploads_files_to_the_storage-cs
}