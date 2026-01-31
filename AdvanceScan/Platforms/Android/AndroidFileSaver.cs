

using Android.Content;
using Android.OS;
using Android.Provider;
using Microsoft.Maui.ApplicationModel;
using System.IO;
using Microsoft.Maui.Storage;
using AndroidEnvironment = Android.OS.Environment;


namespace AdvanceScan.Platforms.Android
{
    public class AndroidFileSaver
    {
        public static async Task SaveTextFileToDownloadsAsync(string fileName, string content)
        {
            var context = Platform.AppContext;

            var values = new ContentValues();
            values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
            values.Put(MediaStore.IMediaColumns.MimeType, "text/plain");
            values.Put(MediaStore.IMediaColumns.RelativePath, AndroidEnvironment.DirectoryDownloads);

            var uri = context.ContentResolver.Insert(MediaStore.Downloads.ExternalContentUri, values);

            if (uri != null)
            {
                using var stream = context.ContentResolver.OpenOutputStream(uri);
                using var writer = new StreamWriter(stream);
                await writer.WriteAsync(content);
            }
        }

        public static async Task SaveCsvFileToDownloadsAsync(string fileName, string content)
        {
            var context = Platform.AppContext;

            var values = new ContentValues();
            values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
            values.Put(MediaStore.IMediaColumns.MimeType, "text/csv");
            values.Put(MediaStore.IMediaColumns.RelativePath, AndroidEnvironment.DirectoryDownloads);

            var uri = context.ContentResolver.Insert(MediaStore.Downloads.ExternalContentUri, values);

            if (uri != null)
            {
                using var stream = context.ContentResolver.OpenOutputStream(uri);
                using var writer = new StreamWriter(stream);
                await writer.WriteAsync(content);
            }
        }
    }
}

