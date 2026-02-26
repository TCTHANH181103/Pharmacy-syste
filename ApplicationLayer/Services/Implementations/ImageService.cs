using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


namespace ApplicationLayer.Services.Implementations
{
    public class ImageService : IImageService
    {
        private readonly Cloudinary _cloudinary;
        private readonly IImageRepository _imageDao;

        public ImageService(IOptions<CloudinarySettings> config, IImageRepository imageDao)
        {
            _imageDao = imageDao;
            var account = new Account(
                config.Value.CloudName,
                config.Value.ApiKey,
                config.Value.ApiSecret
            );
            _cloudinary = new Cloudinary(account);
        }

        // Changed: Accepts Stream, fileName, and contentType instead of IFormFile
        public async Task<string> UploadImageAsync(Stream fileStream, string fileName, string contentType, string folder = "products")
        {
            if (fileStream == null || fileStream.Length == 0)
                throw new ArgumentException("File không hợp lệ");

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
                throw new ArgumentException("Định dạng file không được hỗ trợ. Chỉ chấp nhận: jpg, jpeg, png, gif, webp");

            // Validate file size (max 10MB)
            if (fileStream.Length > 10 * 1024 * 1024)
                throw new ArgumentException("Kích thước file quá lớn. Tối đa 10MB");

            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(fileName, fileStream),
                Folder = folder,
                Transformation = new Transformation()
                    .Width(800)
                    .Height(800)
                    .Crop("limit")
                    .Quality("auto")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl.ToString();
        }

        public async Task<string> UploadAvatarAsync(Stream fileStream, string fileName, string contentType)
        {
            return await UploadImageAsync(
                fileStream,
                fileName,
                contentType,
                folder: "avatars");
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            try
            {
                // Extract public ID from Cloudinary URL
                var publicId = ExtractPublicIdFromUrl(imageUrl);
                if (string.IsNullOrEmpty(publicId))
                    return false;

                var deleteParams = new DeletionParams(publicId);
                var result = await _cloudinary.DestroyAsync(deleteParams);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Image> CreateImageAsync(int productId, string imageUrl, bool isMain = false)
        {
            return await _imageDao.CreateImageAsync(productId, imageUrl, isMain);
        }

        public async Task<bool> DeleteImageAsync(int imageId)
        {
            var image = _imageDao.GetImageByIdAsync(imageId);
            if (image == null)
                return false;

            // Delete from Cloudinary first
            var imageResult = await image;
            var deletedFromCloudinary = await DeleteImageAsync(imageResult?.ImageUrl ?? string.Empty);

            // Delete from database
            await _imageDao.DeleteImageByIdAsync(imageId);

            return deletedFromCloudinary;
        }

        public async Task<List<Image>> GetImagesByProductIdAsync(int productId)
        {
            return await _imageDao.GetImagesByProductIdAsync(productId);
        }

        public async Task<bool> SetMainImageAsync(int productId, int imageId)
        {
            return await _imageDao.SetMainImageAsync(productId, imageId);
        }

        private string? ExtractPublicIdFromUrl(string imageUrl)
        {
            try
            {
                var uri = new Uri(imageUrl);
                var segments = uri.Segments;
                var folderAndFile = string.Join("", segments.Skip(1)).Split('.')[0];
                return folderAndFile;
            }
            catch
            {
                return null;
            }
        }

    }
}
