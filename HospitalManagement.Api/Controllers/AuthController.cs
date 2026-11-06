using HospitalManagement.Application.Features.Auth;
using HospitalManagement.Application.Features.Auth.LogIn;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register-patient")]
        public async Task<ActionResult> Register(RegisterPatientCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        [HttpPost("login")]
        public async Task<ActionResult> LogIn(LogInCommand command)
        {
        
            var authResult = await  _mediator.Send(command);

            // 2. إعداد خيارات الكوكيز (HttpOnly للأمان)
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,        // منع الوصول للتوكن عبر JavaScript
                Secure = true,          // يجب أن يكون true في الإنتاج (HTTPS)
                SameSite = SameSiteMode.None, // حماية ضد CSRF
                Expires = DateTime.UtcNow.AddHours(1),
                Path = "/"
                // مدة صلاحية الكوكي
            };

            // 3. إضافة التوكن إلى الكوكيز
            Response.Cookies.Append("jwt_token", authResult.Token, cookieOptions);

            
            return Ok(new
            {
                authResult.Id,
                authResult.profileId,
                authResult.Name,
                authResult.Role,
               
            });
        } 

        [HttpPost("logout")]
        public async Task<ActionResult> LogOut()
        {
            Response.Cookies.Delete("jwt_token");
            return Ok(new { message = "Logged out successfully" });
        }
    }
}
