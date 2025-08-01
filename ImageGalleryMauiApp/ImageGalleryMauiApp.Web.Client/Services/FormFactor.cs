using ImageGalleryMauiApp.Shared.Pages;
using ImageGalleryMauiApp.Shared.Services;
using static ImageGalleryMauiApp.Shared.Pages.Gallery;

namespace ImageGalleryMauiApp.Web.Client.Services
{
    public class FormFactor : IFormFactor
    {
       
        public string GetFormFactor()
        {
            return "WebAssembly";
        }

        public string GetPlatform()
        {
            return Environment.OSVersion.ToString();
        }
        List<Gallery.ImageItem> IFormFactor.GetFolderData()
        {
            return new()
                {
                    new ImageItem { Url = "https://picsum.photos/800/600?random=1", Alt = "Gallery image 1" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=2", Alt = "Gallery image 2" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=3", Alt = "Gallery image 3" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=4", Alt = "Gallery image 4" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=5", Alt = "Gallery image 5" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=6", Alt = "Gallery image 6" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=7", Alt = "Gallery image 7" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=8", Alt = "Gallery image 8" },
                    new ImageItem { Url = "https://picsum.photos/800/600?random=9", Alt = "Gallery image 9" }
                };
        }
    }
}
