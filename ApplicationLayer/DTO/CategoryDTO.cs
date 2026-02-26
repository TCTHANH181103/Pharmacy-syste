using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class CategoryDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }

        // Thông tin hiển thị thêm (không bắt buộc)
        public int ChildrenCount { get; set; }
        public int ProductsCount { get; set; }

        // === THÊM: cho phép render menu con ===
        public List<CategoryDTO> Children { get; set; } = new();
    }
}
