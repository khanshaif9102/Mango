using AutoMapper;
using Azure;
using Mango.CouponAPI.Data;
using Mango.CouponAPI.Models;
using Mango.CouponAPI.Models.Dto;
using Mango.Services.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/coupons")]
[ApiController]
public class CouponApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private ResponseDto _response;
    private IMapper _mapper;
    public CouponApiController(ApplicationDbContext context, IMapper mapper)
    {
        _db = context;
        _mapper = mapper;
        _response = new ResponseDto();
    }

    // GET: api/Coupon
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseDto>>> GetAllCoupon()
    {
        try
        {
            IEnumerable<Coupon> coupons = await _db.Coupons.ToListAsync();
            _response.Result = _mapper.Map<IEnumerable<CouponDTO>>(coupons);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest();
        return Ok(_response);


    }

    // GET: api/Coupon/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseDto>> GetCouponById(int id)
    {
        try
        {
            var obj = await _db.Coupons.FindAsync(id);

            _response.Result = _mapper.Map<CouponDTO>(obj);

            if(obj == null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon Not Found";
                return NotFound(_response);
            }
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest();
        return Ok(_response);

    }
    // GET: api/Coupon/5
    [HttpGet("GetByCode/{code}")]
    public async Task<ActionResult<ResponseDto>> GetCouponByCode(string code)
    {
        try
        {
            var obj = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponCode.ToLower() == code.ToLower());

            _response.Result = _mapper.Map<CouponDTO>(obj);

            if(obj == null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon Not Found";
                return NotFound(_response);
            }
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest();
        return Ok(_response);

    }
    
    [HttpPost]
    public async Task<ActionResult<ResponseDto>> CreateCoupon([FromBody] CouponDTO coupon)
    {
        try
        {
            Coupon obj = _mapper.Map<Coupon>(coupon);

            if(obj.CouponId > 0)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon id must be empty for creating a coupon";
                return BadRequest(_response);
            }

            _db.Coupons.Add(obj);
            await _db.SaveChangesAsync();
            _response.Result = obj;
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest();
        return Ok(_response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCoupon([FromBody] CouponDTO coupon)
    {

        try
        {
            Coupon obj = _mapper.Map<Coupon>(coupon);
            if (obj.CouponId == 0)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Invalid Coupon Id";
                return BadRequest(_response);
            }
            _db.Coupons.Update(obj);
            await _db.SaveChangesAsync();
            _response.Result = obj;
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest();
        return Ok(_response);

    }
    // DELETE: api/Coupon/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCoupon(int? id)
    {
        try
        {
            var coupon = await _db.Coupons.FindAsync(id);
            if (coupon == null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon not found";
                return NotFound(_response);
            }
            _db.Coupons.Remove(coupon);
            await _db.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest();
        return Ok(_response);
    }
}
