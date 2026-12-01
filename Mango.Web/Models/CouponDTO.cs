using System.ComponentModel.DataAnnotations;

namespace Mango.Web.Models
{
    public class CouponDTO
    {
        public int CouponId { get; set; }
        [Required, StringLength(100)]
        public string CouponCode { get; set; } = string.Empty;
        [Required,Range(0.01,10000)]
        public double DiscountAmount { get; set; }
        public int MinAmount { get; set; }
    }
}
