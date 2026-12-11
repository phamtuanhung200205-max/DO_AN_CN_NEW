using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeHAutoWMS.Models;

public class WarehouseTransaction
{
    [Key]
    [StringLength(50)]
    [Display(Name = "Mã phiếu")]
    public string Id { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    [Display(Name = "Loại phiếu")]
    public string Type { get; set; } = "IN"; // "IN" hoặc "OUT"

    [Required]
    [StringLength(50)]
    [Display(Name = "Mã SKU")]
    public string ProductId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Mã OEM")]
    public string ProductCode { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    [Display(Name = "Tên vật tư")]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    [Display(Name = "Số lượng")]
    public int Qty { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Đơn vị tính")]
    public string Unit { get; set; } = "Cái";

    [Required(ErrorMessage = "Vui lòng nhập đối tác / bộ phận")]
    [StringLength(250)]
    [Display(Name = "Đối tác / Bộ phận")]
    public string Partner { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên người lập phiếu")]
    [StringLength(150)]
    [Display(Name = "Người lập phiếu")]
    public string Operator { get; set; } = "Thủ kho 3H AUTO";

    [Required]
    [StringLength(50)]
    [Display(Name = "Thời gian")]
    public string Time { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(ProductId))]
    public InventoryItem? Product { get; set; }
}

