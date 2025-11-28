using MegaSoft.Models;

namespace MegaSoft.Data.Services
{
    public static class ImageUploader
    {
        public static async Task<(bool success, string? errorMessage)> ImageUploadAsync(
            ComponentBase entity,
            IFormFile? image,
            string? existingPath,
            IFileService fileService)
        {
            if (image is null)
            {
                entity.ImagePath = existingPath ?? entity.ImagePath;
                return (true, null);
            }

            var (isSuccess, pathOrError) = fileService.SaveImage(image);

            if (isSuccess == 1)
            {
                if (!string.IsNullOrEmpty(existingPath))
                    fileService.DeleteImage(existingPath);

                entity.ImagePath = $"/uploads/{pathOrError}";
                return (true, null);
            }

            // Ошибка при сохранении
            return (false, pathOrError);
        }
    }
}
