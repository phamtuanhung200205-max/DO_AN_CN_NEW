using System.ComponentModel.DataAnnotations;

namespace ThreeHAutoWMS.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tài khoản")]
    [Display(Name = "Tài khoản")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
    public string? ErrorMessage { get; set; }
}

