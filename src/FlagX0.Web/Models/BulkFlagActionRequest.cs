namespace FlagX0.Web.Models
{
	public class BulkFlagActionRequest
	{
		public List<int> FlagIds { get; set; } = [];
		public string Operation { get; set; } = "";
		public string? ReturnUrl { get; set; }
	}
}
