using static ImageGalleryMauiApp.Shared.Pages.Gallery;

namespace ImageGalleryMauiApp.Shared.Services
{
    public interface IFormFactor
    {
        public string GetFormFactor();
        public string GetPlatform();
        public List<ImageItem> GetFolderData();
    }
}
