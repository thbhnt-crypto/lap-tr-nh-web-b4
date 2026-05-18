using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LapTrinhWebB4.Models;

public class User
{
    [DisplayName("Tên đăng nhập")]
    [Required(ErrorMessage = "Bắt buộc nhập tên đăng nhập")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập phải từ 3 đến 50 ký tự")]
    public string Username { get; set; } = string.Empty;

    [DisplayName("Địa chỉ Email")]
    [Required(ErrorMessage = "Bắt buộc nhập Email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [DisplayName("Mật khẩu")]
    [Required(ErrorMessage = "Bắt buộc nhập mật khẩu")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải ít nhất 6 ký tự")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DisplayName("Xác thực mật khẩu")]
    [Required(ErrorMessage = "Bắt buộc nhập xác thực mật khẩu")]
    [Compare("Password", ErrorMessage = "Mật khẩu và xác thực mật khẩu không trùng khớp")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}
