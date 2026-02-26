using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations
{
    public class ImageRepository : IImageRepository
    {
        private readonly PharmacyStoreDbContext _context;
        public ImageRepository(PharmacyStoreDbContext context)
        {
            _context = context;
        }

        public async Task<Image?> GetImageByIdAsync(int imageId)
        {
            return await _context.Images.FindAsync(imageId);
        }

        public async Task<Image> CreateImageAsync(int productId, string imageUrl, bool isMain = false)
        {
            // If this is main image, unset other main images for this product
            if (isMain)
            {
                var existingMainImages = await _context.Images
                    .Where(i => i.ProductId == productId && i.IsMain == true)
                    .ToListAsync();

                foreach (var img in existingMainImages)
                {
                    img.IsMain = false;
                }
            }

            var image = new Image
            {
                ProductId = productId,
                ImageUrl = imageUrl,
                IsMain = isMain
            };

            _context.Images.Add(image);
            await _context.SaveChangesAsync();
            return image;
        }

        public async Task<bool> DeleteImageByIdAsync(int imageId)
        {
            var image = await _context.Images.FindAsync(imageId);
            if (image == null)
                return false;
            // Delete from database
            _context.Images.Remove(image);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Image>> GetImagesByProductIdAsync(int productId)
        {
            return await _context.Images
                .Where(i => i.ProductId == productId)
                .OrderBy(i => i.IsMain == true ? 0 : 1)
                .ThenBy(i => i.ImageId)
                .ToListAsync();
        }

        public async Task<bool> SetMainImageAsync(int productId, int imageId)
        {
            var image = await _context.Images
                .FirstOrDefaultAsync(i => i.ImageId == imageId && i.ProductId == productId);

            if (image == null)
                return false;

            // Unset all other main images for this product
            var otherMainImages = await _context.Images
                .Where(i => i.ProductId == productId && i.IsMain == true && i.ImageId != imageId)
                .ToListAsync();

            foreach (var img in otherMainImages)
            {
                img.IsMain = false;
            }

            // Set this image as main
            image.IsMain = true;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
