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
                TempData["error"] = responseDto?.ErrorMessage;
            }

            return View(coupons);
        }

        public async Task<IActionResult> CouponCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CouponCreate(CouponDTO model)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _couponService.CreateCouponAsync(model);

                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Coupon Created Successfully";
                    return RedirectToAction(nameof(CouponIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.ErrorMessage;
                }
            }
            return View(model);
        }

        public async Task<IActionResult> CouponDelete(int couponId)
        {
            ResponseDto? responseDto = await _couponService.GetCouponById(couponId);

            if (responseDto != null && responseDto.IsSuccess)
            {
                CouponDTO? model = responseDto.GetResult<CouponDTO>();
                return View(model);
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CouponDelete(CouponDTO couponDTO)
        {
            ResponseDto? responseDto = await _couponService.DeleteCouponAsync(couponDTO.CouponId);

            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Coupon Deleted Successfully";
                return RedirectToAction(nameof(CouponIndex));
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
            }

            return View(couponDTO);

        }
    }
}
