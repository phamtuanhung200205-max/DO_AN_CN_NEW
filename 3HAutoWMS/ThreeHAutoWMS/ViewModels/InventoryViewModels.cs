using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using ThreeHAutoWMS.Models;

namespace ThreeHAutoWMS.ViewModels;

public class InventoryIndexViewModel
{
    public List<InventoryItem> Items { get; set; } = new();
    public string SelectedCategory { get; set; } = "all";
    public string SelectedStatus { get; set; } = "all";
    public string SelectedZone { get; set; } = "all";
    public string SearchQuery { get; set; } = string.Empty;
    public string ViewMode { get; set; } = "table";
}

public class InventoryFormViewModel
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên thiết bị / phụ tùng")]
    [StringLength(300)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mã OEM / Part Number")]
    [StringLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = "Giảm Xóc & Treo";

    [Required(ErrorMessage = "Vui lòng nhập thương hiệu / hãng")]
    public string Brand { get; set; } = string.Empty;

    public string? CarModel { get; set; }

    [Required]
    public string Zone { get; set; } = "Khu A";

    [Required(ErrorMessage = "Vui lòng nhập mã kệ - ngăn")]
    public string Location { get; set; } = "Kệ A1-01";

    [Range(0, int.MaxValue)]
    public int Qty { get; set; } = 15;

    [Range(0, int.MaxValue)]
    public int MinQty { get; set; } = 5;

    [Required]
    public string Unit { get; set; } = "Cái";

    [Range(0, double.MaxValue)]
    public decimal CostPrice { get; set; } = 950000;

    public string Icon { get; set; } = "fa-gears";
    public string? ImageUrl { get; set; }
    public string? ExistingImage { get; set; }
    public bool ClearImage { get; set; }
    public IFormFile? ImageFile { get; set; }
}

