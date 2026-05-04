
using System.ComponentModel.DataAnnotations;

namespace Assessment.Models
{
    public class Tenant
    {
        
        public int Id { get; set; } 
        public String TenantName { get ; set; }

        public Subscription subscription { get; set; }

        public Plan plan { get; set;}

        public Invoice invoice { get; set; }

        public Amount amount { get; set; }



    }
}
