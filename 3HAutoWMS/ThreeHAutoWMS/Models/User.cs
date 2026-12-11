using System.ComponentModel.DataAnnotations;

namespace ThreeHAutoWMS.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Role { get; set; } = "Thủ kho / Admin";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

