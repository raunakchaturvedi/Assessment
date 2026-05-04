namespace Assessment.Models
{
    public class BaseBillingType
    {
        public int FlatRateBilling {  get; set;}

        public int UsageBasedBilling { get; set;}

        public int TieredBilling { get; set;}
    }
}
