using ApplicationLayer.DTO;
using AutoMapper;
using DomainLayer.Entities;

namespace ApplicationLayer.Mapper
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Image, ImageDTO>().ReverseMap();

            CreateMap<Product, ProductDTO>()
               .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.CategoryName : null))
                .ForMember(d => d.Images, o => o.MapFrom(s => s.Images))
                .ReverseMap()
                .ForMember(d => d.Category, o => o.Ignore())    // tránh map ngược navigation
                .ForMember(d => d.Images, o => o.Ignore());

            CreateMap<Category, CategoryDTO>()
                 .ForMember(d => d.ParentCategoryName, o => o.MapFrom(s => s.ParentCategory != null ? s.ParentCategory.CategoryName : null))
                 .ForMember(d => d.ChildrenCount, o => o.MapFrom(s => s.InverseParentCategory != null ? s.InverseParentCategory.Count : 0))
                 .ForMember(d => d.ProductsCount, o => o.MapFrom(s => s.Products != null ? s.Products.Count : 0))
                 .ForMember(d => d.Children, opt => opt.MapFrom(s => s.InverseParentCategory))
                 .ReverseMap()
                 .ForMember(d => d.ParentCategory, o => o.Ignore())
                 .ForMember(d => d.InverseParentCategory, o => o.Ignore())
                 .ForMember(d => d.Products, o => o.Ignore());

            CreateMap<Voucher, VoucherDTO>()
                .ForMember(d => d.StartDate, o => o.MapFrom(s =>
                    s.StartDate.HasValue
                        ? (DateTime?)s.StartDate.Value.ToDateTime(TimeOnly.MinValue)
                        : null))
                .ForMember(d => d.EndDate, o => o.MapFrom(s =>
                    s.EndDate.HasValue
                        ? (DateTime?)s.EndDate.Value.ToDateTime(TimeOnly.MinValue)
                        : null))
                .ReverseMap()
                .ForMember(d => d.StartDate, o => o.Ignore())
                .ForMember(d => d.EndDate, o => o.Ignore());

            CreateMap<Banner, BannerDTO>();

            CreateMap<BannerDTO, Banner>()
                .ForMember(d => d.IsActive, opt => opt.MapFrom(s => s.IsActive));
           
            CreateMap<User, UserDTO>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Role.RoleName))
                .ReverseMap()
                .ForMember(d => d.PasswordHash, o => o.Ignore())
                .ForMember(d => d.Banners, o => o.Ignore())
                .ForMember(d => d.Cart, o => o.Ignore())
                .ForMember(d => d.ExternalLogins, o => o.Ignore())
                .ForMember(d => d.News, o => o.Ignore())
                .ForMember(d => d.Orders, o => o.Ignore())
                .ForMember(d => d.Role, o => o.Ignore())
                .ForMember(d => d.WishLists, o => o.Ignore());

            // ===== CartItem <-> CartItemDTO =====
            CreateMap<CartItem, CartItemDTO>()
                .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId ?? 0))
                .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.UnitPrice ?? 0m))
                .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.ProductName : ""))

                // Lấy ảnh chính nếu có, nếu không lấy ảnh đầu tiên, nếu không có thì null
                .ForMember(d => d.MainImageUrl, o => o.MapFrom(s =>
                    s.Product != null
                        ? (s.Product.Images
                            .Where(im => im.IsMain == true)
                            .Select(im => im.ImageUrl)
                            .FirstOrDefault()
                           ?? s.Product.Images
                                .Select(im => im.ImageUrl)
                                .FirstOrDefault())
                        : null
                ));


            CreateMap<CartItemDTO, CartItem>()
                .ForMember(e => e.Cart, o => o.Ignore())
                .ForMember(e => e.Product, o => o.Ignore())
                .ForMember(e => e.ProductId, o => o.MapFrom(d => (int?)d.ProductId))
                .ForMember(e => e.UnitPrice, o => o.MapFrom(d => (decimal?)d.UnitPrice));

            // ===== Cart <-> CartDTO =====
            CreateMap<Cart, CartDTO>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems));

            CreateMap<CartDTO, Cart>()
                .ForMember(e => e.User, o => o.Ignore())
                .ForMember(e => e.CartItems, o => o.Ignore()); // Items mapping xử lý thủ công khi cần

            // Entity -> DTO
            CreateMap<Order, OrderDTO>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.UserId ?? 0))
                .ForMember(d => d.OrderDate, o => o.MapFrom(s => s.OrderDate ?? DateTime.UtcNow))
                .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.TotalAmount ?? 0m))
                .ForMember(d => d.PaymentStatus, o => o.MapFrom(s => s.PaymentStatus ?? "PENDING"))
                .ForMember(d => d.DiscountAmount, o => o.MapFrom(s => s.DiscountAmount ?? 0m))
                .ForMember(d => d.Details, o => o.MapFrom(s => s.OrderDetails));

            CreateMap<OrderDetail, OrderDetailDTO>()
                .ForMember(d => d.OrderId, o => o.MapFrom(s => s.OrderId ?? 0))
                .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId ?? 0))
                .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity ?? 0))
                .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.UnitPrice ?? 0m));

            // DTO -> Entity (khi tạo đơn)
            CreateMap<OrderDTO, Order>()
                .ForMember(d => d.UserId, o => o.MapFrom(s => (int?)s.UserId))
                .ForMember(d => d.OrderDate, o => o.MapFrom(s => (DateTime?)s.OrderDate))
                .ForMember(d => d.TotalAmount, o => o.MapFrom(s => (decimal?)s.TotalAmount))
                .ForMember(d => d.PaymentStatus, o => o.MapFrom(s => s.PaymentStatus))
                .ForMember(d => d.DiscountAmount, o => o.MapFrom(s => (decimal?)s.DiscountAmount))
                .ForMember(d => d.OrderDetails, o => o.Ignore()); // thêm thủ công

            CreateMap<OrderDetailDTO, OrderDetail>()
                .ForMember(d => d.OrderId, o => o.MapFrom(s => (int?)s.OrderId))
                .ForMember(d => d.ProductId, o => o.MapFrom(s => (int?)s.ProductId))
                .ForMember(d => d.Quantity, o => o.MapFrom(s => (int?)s.Quantity))
                .ForMember(d => d.UnitPrice, o => o.MapFrom(s => (decimal?)s.UnitPrice));
        }
    }
}
