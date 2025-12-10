namespace Umbrella.Crm.Models.Customers
{
    public class SearchCustomerModel
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public int SceneType { get; set; } = 1;

        public string? Name { get; set; }

        public string? Mobile { get; set; }

        public int? IndustryId { get; set; }

        public int? Level { get; set; }

        public int? Source { get; set; }
    }
}
