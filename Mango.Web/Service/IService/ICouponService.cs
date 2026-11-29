using Mango.Web.Models;

namespace Mango.Web.Service.IService
{
    public interface ICouponService
    {
        Task<ResponseDto?> GetAllCouponsAsync();
        Task<ResponseDto?> GetCouponById(int id);
        Task<ResponseDto?> GetCouponByCode(string code);
        Task<ResponseDto?> CreateCouponAsync(CouponDTO couponDto);
        Task<ResponseDto?> UpdateCouponAsync(CouponDTO couponDto);
        Task<ResponseDto?> DeleteCouponAsync(int id);
    }
}
