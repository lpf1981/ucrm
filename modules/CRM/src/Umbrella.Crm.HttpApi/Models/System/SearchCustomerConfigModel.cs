namespace Umbrella.Crm.Models.System
{
    public class SearchCustomerConfigModel
    {
        public int DataType { get; set; }
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;
    }
}
