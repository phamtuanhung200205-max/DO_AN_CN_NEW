using System.ComponentModel.DataAnnotations;

namespace ThreeHAutoWMS.Models;

public class Supplier
{
    [Key]
    [Required(ErrorMessage = "Vui lòng nhập mã nhà cung cấp")]
    [StringLength(50)]
    [Display(Name = "Mã NCC")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp")]
    [StringLength(200)]
    [Display(Name = "Tên nhà cung cấp")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nhóm hàng cung ứng")]
    [StringLength(200)]
    [Display(Name = "Nhóm hàng cung ứng")]
    public string ProductGroup { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập xuất xứ")]
    [StringLength(100)]
    [Display(Name = "Xuất xứ")]
    public string Origin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại liên hệ")]
    [StringLength(50)]
    [Display(Name = "Điện thoại")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Trạng thái")]
    public string Status { get; set; } = "Đang cung ứng";
}

