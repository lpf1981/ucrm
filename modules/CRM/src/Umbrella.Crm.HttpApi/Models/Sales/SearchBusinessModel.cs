namespace Umbrella.Crm.Models.Sales
{
    public class SearchBusinessModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public int? SceneType { get; set; }
        public string? Name { get; set; }
    }
}
