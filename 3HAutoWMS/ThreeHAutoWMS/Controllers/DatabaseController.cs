using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ThreeHAutoWMS.Data;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Controllers;

[Authorize(Roles = "Admin")]
public class DatabaseController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public DatabaseController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? sql = null)
    {
        var isPostgres = _db.Database.IsNpgsql();
        var provider = isPostgres ? "PostgreSQL" : "SQL Server";
        ViewData["PageTitle"] = $"Quản Trị Cơ Sở Dữ Liệu {provider} (3HAutoWMS)";
        ViewData["PageSubtitle"] = $"Theo dõi kết nối {provider}, thống kê bảng dữ liệu và thực thi truy vấn SQL trực tiếp";

        var defaultQuery = isPostgres
            ? "SELECT \"Id\", \"Code\", \"Name\", \"Category\", \"Location\", \"Qty\", \"MinQty\", \"Unit\", \"CostPrice\" FROM \"Inventory\";"
            : "SELECT Id, Code, Name, Category, Location, Qty, MinQty, Unit, CostPrice FROM Inventory;";

        var query = string.IsNullOrWhiteSpace(sql) ? defaultQuery : sql;

        var vm = await BuildConsoleViewModelAsync(query);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExecuteQuery(string sqlQuery)
    {
        var provider = _db.Database.IsNpgsql() ? "PostgreSQL" : "SQL Server";
        ViewData["PageTitle"] = $"Quản Trị Cơ Sở Dữ Liệu {provider} (3HAutoWMS)";
        ViewData["PageSubtitle"] = $"Theo dõi kết nối {provider}, thống kê bảng dữ liệu và thực thi truy vấn SQL trực tiếp";

        var vm = await BuildConsoleViewModelAsync(sqlQuery);
        return View("Index", vm);
    }

    [HttpGet]
    public IActionResult DownloadSqlScript()
    {
        var path = Path.Combine(_env.ContentRootPath, "Data", "database_3hauto_sqlserver.sql");
        if (!System.IO.File.Exists(path))
        {
            TempData["ToastError"] = "Không tìm thấy file script SQL Server.";
            return RedirectToAction(nameof(Index));
        }

        var bytes = System.IO.File.ReadAllBytes(path);
        return File(bytes, "application/sql", "database_3hauto_sqlserver.sql");
    }

    private async Task<DatabaseConsoleViewModel> BuildConsoleViewModelAsync(string sql)
    {
        var isPostgres = _db.Database.IsNpgsql();
        var conn = _db.Database.GetDbConnection();

        string serverName;
        string databaseName;
        if (isPostgres)
        {
            var pgBuilder = new NpgsqlConnectionStringBuilder(conn.ConnectionString);
            serverName = pgBuilder.Host ?? "PostgreSQL Cloud";
            databaseName = pgBuilder.Database ?? "3HAutoWMS";
        }
        else
        {
            var sqlBuilder = new SqlConnectionStringBuilder(conn.ConnectionString);
            serverName = sqlBuilder.DataSource;
            databaseName = sqlBuilder.InitialCatalog;
        }

        var vm = new DatabaseConsoleViewModel
        {
            IsPostgreSql = isPostgres,
            ServerName = serverName,
            DatabaseName = databaseName,
            SqlQuery = sql ?? string.Empty
        };

        try
        {
            vm.IsConnected = await _db.Database.CanConnectAsync();
            vm.InventoryCount = await _db.InventoryItems.CountAsync();
            vm.TransactionCount = await _db.Transactions.CountAsync();
            vm.SupplierCount = await _db.Suppliers.CountAsync();
            vm.UserCount = await _db.Users.CountAsync();

            if (!string.IsNullOrWhiteSpace(sql))
            {
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                await using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.CommandType = CommandType.Text;

                var trimmed = sql.TrimStart();
                var isSelect = trimmed.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
                               || trimmed.StartsWith("WITH", StringComparison.OrdinalIgnoreCase)
                               || trimmed.StartsWith("EXEC", StringComparison.OrdinalIgnoreCase)
                               || trimmed.StartsWith("SHOW", StringComparison.OrdinalIgnoreCase)
                               || trimmed.StartsWith("EXPLAIN", StringComparison.OrdinalIgnoreCase);

                if (isSelect)
                {
                    await using var reader = await cmd.ExecuteReaderAsync();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        vm.Columns.Add(reader.GetName(i));
                    }

                    while (await reader.ReadAsync())
                    {
                        var row = new List<string?>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row.Add(reader.IsDBNull(i) ? null : reader.GetValue(i)?.ToString());
                        }
                        vm.Rows.Add(row);
                    }

                    vm.SummaryMessage = $"Kết quả truy vấn {vm.ProviderLabel}: {vm.Rows.Count} bản ghi.";
                }
                else
                {
                    var affected = await cmd.ExecuteNonQueryAsync();
                    vm.SummaryMessage = $"Đã thực thi câu lệnh {vm.ProviderLabel} thành công ({affected} dòng bị ảnh hưởng).";

                    // Cập nhật lại số lượng bảng sau khi thay đổi dữ liệu
                    vm.InventoryCount = await _db.InventoryItems.CountAsync();
                    vm.TransactionCount = await _db.Transactions.CountAsync();
                    vm.SupplierCount = await _db.Suppliers.CountAsync();
                    vm.UserCount = await _db.Users.CountAsync();
                }
            }
        }
        catch (Exception ex)
        {
            vm.ErrorMessage = $"Lỗi {vm.ProviderLabel}: " + ex.Message;
            vm.SummaryMessage = string.Empty;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                await conn.CloseAsync();
            }
        }

        return vm;
    }
}

