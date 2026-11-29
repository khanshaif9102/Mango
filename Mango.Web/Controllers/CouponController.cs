using Mango.Web.Models;
using Mango.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;

        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDTO>? coupons = new();
            ResponseDto? responseDto = await _couponService.GetAllCouponsAsync();

            if (responseDto != null && responseDto.IsSuccess)
            {
                coupons = responseDto.GetResult<List<CouponDTO>>();
            }
            else
            {
                return View(new List<CouponDTO>());
            }

            return View(coupons);
        }

        public async Task<IActionResult> CouponCreate()
        {
            
            return View();
        }

        public async Task<IActionResult> CouponDelete(int couponId)
        {
            
            return View();
        }
    }
}
