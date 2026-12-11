using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeHAutoWMS.Models;

public class InventoryItem
{
    [Key]
    [StringLength(50)]
    [Display(Name = "Mã SKU")]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mã OEM / Part Number")]
    [StringLength(100)]
    [Display(Name = "Mã OEM")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên thiết bị / phụ tùng")]
    [StringLength(300)]
    [Display(Name = "Tên thiết bị / phụ tùng")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Phân nhóm")]
    public string Category { get; set; } = "Giảm Xóc & Treo";

    [Required(ErrorMessage = "Vui lòng nhập thương hiệu / hãng")]
    [StringLength(100)]
    [Display(Name = "Thương hiệu")]
    public string Brand { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Dòng xe tương thích")]
    public string? CarModel { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Khu vực kho")]
    public string Zone { get; set; } = "Khu A";

    [Required(ErrorMessage = "Vui lòng nhập vị trí kệ")]
    [StringLength(50)]
    [Display(Name = "Vị trí kệ")]
    public string Location { get; set; } = "Kệ A1-01";

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn không được âm")]
    [Display(Name = "Số lượng tồn")]
    public int Qty { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Định mức tối thiểu không được âm")]
    [Display(Name = "Tồn tối thiểu")]
    public int MinQty { get; set; } = 5;

    [Required]
    [StringLength(50)]
    [Display(Name = "Đơn vị tính")]
    public string Unit { get; set; } = "Cái";

    [Range(0, double.MaxValue, ErrorMessage = "Giá vốn không hợp lệ")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá vốn nhập")]
    public decimal CostPrice { get; set; }

    [StringLength(100)]
    public string Icon { get; set; } = "fa-gears";

    [StringLength(1000)]
    public string? Image { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<WarehouseTransaction> Transactions { get; set; } = new List<WarehouseTransaction>();

    [NotMapped]
    public string StockStatusKey => Qty <= 0 ? "out" : (Qty <= MinQty ? "low" : "ok");

    [NotMapped]
    public string StockStatusLabel => Qty <= 0 ? "Hết hàng" : (Qty <= MinQty ? "Sắp hết" : "Đủ định mức");

    [NotMapped]
    public string StockBadgeClass => Qty <= 0
        ? "bg-red-100 text-red-700 border-red-200"
        : (Qty <= MinQty
            ? "bg-amber-100 text-amber-800 border-amber-200"
            : "bg-emerald-100 text-emerald-700 border-emerald-200");

    [NotMapped]
    public string StockDotClass => Qty <= 0
        ? "bg-red-500"
        : (Qty <= MinQty ? "bg-amber-500" : "bg-emerald-500");

    [NotMapped]
    public decimal TotalValue => Qty * CostPrice;
}

