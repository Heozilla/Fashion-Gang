using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using BCrypt.Net;
using System.Collections.Concurrent;
using FashionGang.API.Data;
using FashionGang.API.Models;

namespace FashionGang.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FashionGangDbContext _context;
        private readonly IConfiguration _configuration;

        // In-memory thread-safe store for Password Reset tokens (valid for 15 minutes)
        private static readonly ConcurrentDictionary<string, ResetTokenInfo> ResetTokens = new();

        private class ResetTokenInfo
        {
            public string Email { get; set; } = null!;
            public string Token { get; set; } = null!;
            public DateTime Expiration { get; set; }
        }

        public AuthController(FashionGangDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // 1. REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.MatKhau))
            {
                return BadRequest(new { message = "Email và mật khẩu không được để trống." });
            }

            var emailLower = model.Email.Trim().ToLower();
            var existingUser = await _context.TaiKhoans.AnyAsync(u => u.Email.ToLower() == emailLower);
            if (existingUser)
            {
                return BadRequest(new { message = "Email này đã được sử dụng." });
            }

            // Hash password with BCrypt
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.MatKhau);

            var newUser = new TaiKhoan
            {
                HoTen = model.HoTen ?? "Người dùng",
                Email = emailLower,
                MatKhau = hashedPassword,
                SoDienThoai = model.SoDienThoai,
                VaiTro = "KhachHang", // Default Role matching DB check constraint
                TrangThai = true,
                NgayTao = DateTime.UtcNow
            };

            _context.TaiKhoans.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đăng ký tài khoản thành công!" });
        }

        // 2. LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.MatKhau))
            {
                return BadRequest(new { message = "Email và mật khẩu không được để trống." });
            }

            var emailLower = model.Email.Trim().ToLower();
            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.Email.ToLower() == emailLower);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.MatKhau, user.MatKhau))
            {
                return Unauthorized(new { message = "Email hoặc mật khẩu không chính xác." });
            }

            if (!user.TrangThai)
            {
                return Unauthorized(new { message = "Tài khoản của bạn đã bị khóa." });
            }

            // Update NgayCapNhat or tracking if needed
            user.NgayCapNhat = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Generate JWT Token
            string token = GenerateJwtToken(user, model.RememberMe);

            // Set cookie option
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // Set to true if running strictly on HTTPS
                SameSite = SameSiteMode.Lax,
                Path = "/"
            };

            if (model.RememberMe)
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(30);
            }
            else
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddHours(1);
            }

            // Append JWT cookie
            Response.Cookies.Append("token", token, cookieOptions);

            return Ok(new
            {
                message = "Đăng nhập thành công!",
                token,
                user = new
                {
                    id = user.TaiKhoanId,
                    hoTen = user.HoTen,
                    email = user.Email,
                    vaiTro = user.VaiTro,
                    anhDaiDien = user.AnhDaiDien
                }
            });
        }

        // 3. SOCIAL LOGIN (OAuth 2.0 via Frontend Firebase Proxy)
        [HttpPost("social-login")]
        public async Task<IActionResult> SocialLogin([FromBody] SocialLoginRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                return BadRequest(new { message = "Email không hợp lệ từ nhà cung cấp dịch vụ." });
            }

            var emailLower = model.Email.Trim().ToLower();
            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.Email.ToLower() == emailLower);

            if (user == null)
            {
                // Create user automatically
                user = new TaiKhoan
                {
                    HoTen = model.HoTen ?? "User Social",
                    Email = emailLower,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString("N")), // Random secure hash
                    SoDienThoai = null,
                    VaiTro = "KhachHang", // Default Role matching DB check constraint
                    TrangThai = true,
                    AnhDaiDien = model.AnhDaiDien,
                    NgayTao = DateTime.UtcNow
                };

                _context.TaiKhoans.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                // Update avatar if changed
                if (!string.IsNullOrEmpty(model.AnhDaiDien) && user.AnhDaiDien != model.AnhDaiDien)
                {
                    user.AnhDaiDien = model.AnhDaiDien;
                    await _context.SaveChangesAsync();
                }
            }

            if (!user.TrangThai)
            {
                return Unauthorized(new { message = "Tài khoản của bạn đã bị khóa." });
            }

            string token = GenerateJwtToken(user, model.RememberMe);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            };

            if (model.RememberMe)
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(30);
            }
            else
            {
                cookieOptions.Expires = DateTimeOffset.UtcNow.AddHours(1);
            }

            Response.Cookies.Append("token", token, cookieOptions);

            return Ok(new
            {
                message = "Đăng nhập thành công!",
                token,
                user = new
                {
                    id = user.TaiKhoanId,
                    hoTen = user.HoTen,
                    email = user.Email,
                    vaiTro = user.VaiTro,
                    anhDaiDien = user.AnhDaiDien
                }
            });
        }

        // 4. FORGOT PASSWORD (Request recovery link)
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                return BadRequest(new { message = "Vui lòng nhập Email." });
            }

            var emailLower = model.Email.Trim().ToLower();
            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.Email.ToLower() == emailLower);

            // For security reasons, don't expose if the email exists. Always return OK.
            if (user != null)
            {
                // Generate secure reset token
                string token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
                var expiration = DateTime.UtcNow.AddMinutes(15);

                // Save to dictionary
                var resetInfo = new ResetTokenInfo
                {
                    Email = emailLower,
                    Token = token,
                    Expiration = expiration
                };

                // Clear any existing tokens for this email first
                var existingKeys = ResetTokens.Where(kv => kv.Value.Email == emailLower).Select(kv => kv.Key).ToList();
                foreach (var k in existingKeys)
                {
                    ResetTokens.TryRemove(k, out _);
                }

                ResetTokens.TryAdd(token, resetInfo);

                // Construct recovery link pointing to frontend
                string resetLink = $"{model.ClientUri}/reset-password?token={token}&email={Uri.EscapeDataString(emailLower)}";

                // Send email
                await SendResetEmailAsync(emailLower, resetLink);
            }

            return Ok(new { message = "Yêu cầu đặt lại mật khẩu đã được xử lý. Vui lòng kiểm tra email của bạn." });
        }

        // 5. RESET PASSWORD
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Token) || string.IsNullOrWhiteSpace(model.NewPassword))
            {
                return BadRequest(new { message = "Thông tin đặt lại mật khẩu không hợp lệ." });
            }

            var emailLower = model.Email.Trim().ToLower();
            
            // Validate token
            if (!ResetTokens.TryGetValue(model.Token, out var info))
            {
                return BadRequest(new { message = "Mã xác thực không hợp lệ hoặc đã hết hạn." });
            }

            if (info.Email != emailLower || info.Expiration < DateTime.UtcNow)
            {
                ResetTokens.TryRemove(model.Token, out _);
                return BadRequest(new { message = "Mã xác thực đã hết hạn hoặc không khớp." });
            }

            // Update user password
            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.Email.ToLower() == emailLower);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản người dùng." });
            }

            user.MatKhau = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            user.NgayCapNhat = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Evict token
            ResetTokens.TryRemove(model.Token, out _);

            return Ok(new { message = "Mật khẩu của bạn đã được đặt lại thành công." });
        }

        // 6. GET CURRENT USER PROFILE
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized(new { message = "Chưa đăng nhập." });
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
            {
                return BadRequest(new { message = "Mã định danh người dùng không hợp lệ." });
            }

            var user = await _context.TaiKhoans.FindAsync(userId);
            if (user == null || !user.TrangThai)
            {
                return Unauthorized(new { message = "Tài khoản không tồn tại hoặc đã bị khóa." });
            }

            return Ok(new
            {
                id = user.TaiKhoanId,
                hoTen = user.HoTen,
                email = user.Email,
                vaiTro = user.VaiTro,
                anhDaiDien = user.AnhDaiDien
            });
        }

        // 7. LOGOUT
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("token", new CookieOptions
            {
                Path = "/"
            });
            return Ok(new { message = "Đăng xuất thành công." });
        }

        #region Helpers

        private string GenerateJwtToken(TaiKhoan user, bool rememberMe)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var secretKey = jwtSettings.GetValue<string>("SecretKey");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.TaiKhoanId.ToString()),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.VaiTro)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings.GetValue<string>("Issuer"),
                audience: jwtSettings.GetValue<string>("Audience"),
                claims: claims,
                expires: rememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task SendResetEmailAsync(string email, string resetLink)
        {
            var smtpSettings = _configuration.GetSection("Smtp");
            string host = smtpSettings.GetValue<string>("Host") ?? "";
            int port = smtpSettings.GetValue<int>("Port");
            string senderEmail = smtpSettings.GetValue<string>("SenderEmail") ?? "no-reply@fashiongang.com";
            string senderName = smtpSettings.GetValue<string>("SenderName") ?? "FashionGang Support";
            string username = smtpSettings.GetValue<string>("Username") ?? "";
            string password = smtpSettings.GetValue<string>("Password") ?? "";
            bool enableSsl = smtpSettings.GetValue<bool>("EnableSsl");

            string mailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 5px;'>
                    <h2 style='color: #111; border-bottom: 2px solid #ff6310; padding-bottom: 10px;'>Yêu cầu đặt lại mật khẩu - FASHIONGANG</h2>
                    <p>Xin chào,</p>
                    <p>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản FashionGang liên kết với email này. Vui lòng click vào nút bên dưới để tiến hành đặt lại mật khẩu mới:</p>
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='{resetLink}' style='background-color: #ff6310; color: white; padding: 12px 25px; text-decoration: none; font-weight: bold; border-radius: 3px; display: inline-block;'>Đặt lại mật khẩu</a>
                    </div>
                    <p>Liên kết này có hiệu lực trong vòng <strong>15 phút</strong>. Nếu bạn không yêu cầu đặt lại mật khẩu, bạn có thể bỏ qua email này.</p>
                    <hr style='border: none; border-top: 1px solid #eee; margin-top: 30px;' />
                    <p style='font-size: 12px; color: #888;'>Đây là email tự động từ hệ thống FashionGang. Vui lòng không phản hồi lại email này.</p>
                </div>";

            // Print reset link in backend logs (crucial for local development/debugging)
            Console.WriteLine("==================================================");
            Console.WriteLine($"[EMAIL SENT] To: {email}");
            Console.WriteLine($"[SUBJECT] Đặt lại mật khẩu tài khoản FashionGang");
            Console.WriteLine($"[LINK] {resetLink}");
            Console.WriteLine("==================================================");

            // Write to local log file as backup
            try
            {
                string logPath = Path.Combine(Directory.GetCurrentDirectory(), "email_logs.txt");
                await System.IO.File.AppendAllTextAsync(logPath, $"[{DateTime.Now}] To: {email} | Link: {resetLink}\n");
            }
            catch { }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return;
            }

            try
            {
                using var client = new System.Net.Mail.SmtpClient(host, port);
                client.EnableSsl = enableSsl;
                client.Credentials = new System.Net.NetworkCredential(username, password);

                var mailMessage = new System.Net.Mail.MailMessage
                {
                    From = new System.Net.Mail.MailAddress(senderEmail, senderName),
                    Subject = "Đặt lại mật khẩu tài khoản FashionGang",
                    Body = mailBody,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SMTP ERROR] Failed to send email to {email}: {ex.Message}");
            }
        }

        #endregion
    }

    #region Request Payloads

    public class RegisterRequest
    {
        public string HoTen { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
        public string? SoDienThoai { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
        public bool RememberMe { get; set; }
    }

    public class SocialLoginRequest
    {
        public string Email { get; set; } = null!;
        public string? HoTen { get; set; }
        public string? AnhDaiDien { get; set; }
        public bool RememberMe { get; set; }
    }

    public class ForgotPasswordRequest
    {
        public string Email { get; set; } = null!;
        public string ClientUri { get; set; } = "http://localhost:5173"; // default client uri
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; } = null!;
        public string Token { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }

    #endregion
}
