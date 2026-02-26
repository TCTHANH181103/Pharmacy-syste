namespace ApplicationLayer.DTO
{

        public class NewsDTO
        {
            public int NewsId { get; set; }
            public string Title { get; set; } = string.Empty;
            public string? Summary { get; set; }
            public string Content { get; set; } = string.Empty;
            public string ThumbnailUrl { get; set; } = string.Empty;

            // Change to non-nullable bool for form binding
            public bool IsActive { get; set; } = false;
        }

}
