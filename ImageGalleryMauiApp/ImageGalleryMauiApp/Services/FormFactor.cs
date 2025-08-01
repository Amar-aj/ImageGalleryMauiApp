using HeyRed.Mime;
using ImageGalleryMauiApp.Shared.Pages;
using ImageGalleryMauiApp.Shared.Services;

namespace ImageGalleryMauiApp.Services
{
    public class FormFactor : IFormFactor
    {

        public async Task<bool> CheckAndRequestStoragePermissionAsync()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.StorageRead>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.StorageRead>();
            }

            return status == PermissionStatus.Granted;
        }


        public List<Gallery.ImageItem> GetFolderData()
        {
            var images = new List<Gallery.ImageItem>();
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

#if ANDROID
    var downloadsPath = Android.OS.Environment
        .GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads)
        ?.AbsolutePath;

#elif WINDOWS
            var downloadsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
#else
    throw new NotSupportedException("This platform is not supported.");
#endif

            if (!string.IsNullOrWhiteSpace(downloadsPath) && Directory.Exists(downloadsPath))
            {
                var files = Directory.GetFiles(downloadsPath)
                    .Where(f => imageExtensions.Contains(Path.GetExtension(f).ToLower()));

                foreach (var file in files)
                {
                    var bytes = File.ReadAllBytes(file);
                    var base64 = Convert.ToBase64String(bytes);
                    var mime = MimeTypesMap.GetMimeType(file);

                    images.Add(new Gallery.ImageItem
                    {
                        Url = $"data:{mime};base64,{base64}",
                        Alt = Path.GetFileName(file)
                    });

                }
            }

            return images;
        }

        public static string GetMimeType(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };
        }

        public string GetFormFactor()
        {
            return DeviceInfo.Idiom.ToString();
        }

        public string GetPlatform()
        {
            return DeviceInfo.Platform.ToString() + " - " + DeviceInfo.VersionString;
        }
    }
}
