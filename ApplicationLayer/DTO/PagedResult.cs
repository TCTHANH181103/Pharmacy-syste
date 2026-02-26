namespace ApplicationLayer.DTO
{
	public class PagedResult<T>
	{
		public required List<T> Items { get; set; }
		public int PageNumber { get; set; }
		public int PageSize { get; set; }
		public int TotalItems { get; set; }

		public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling((double)TotalItems / PageSize);
	}
}


