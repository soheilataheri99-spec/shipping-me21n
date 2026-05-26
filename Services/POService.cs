using Microsoft.EntityFrameworkCore;
using ShippingAPI.Data;
using ShippingAPI.DTOs;
using ShippingAPI.Models;

namespace ShippingAPI.Services;

public interface IPOService
{
    Task<PurchaseOrderDto> CreateAsync(CreatePORequest request);
    Task<PurchaseOrderDto?> GetByIdAsync(int id);
    Task<List<PurchaseOrderSummaryDto>> GetAllAsync(string? status);
    Task<PurchaseOrderDto?> UpdateStatusAsync(int id, string newStatus);
}

public class POService : IPOService
{
    private readonly AppDbContext _db;

    public POService(AppDbContext db) => _db = db;

    // ── Create ────────────────────────────────────────────
    public async Task<PurchaseOrderDto> CreateAsync(CreatePORequest request)
    {
        var vendor = await _db.Vendors.FindAsync(request.VendorId)
            ?? throw new KeyNotFoundException($"Vendor {request.VendorId} not found");

        var po = new PurchaseOrder
        {
            PONumber  = await GeneratePONumberAsync(),
            Date      = DateTime.UtcNow,
            DueDate   = request.DueDate,
            VendorId  = request.VendorId,
            Status    = POStatus.Draft,
            Notes     = request.Notes,
        };

        foreach (var itemReq in request.Items)
        {
            var material = await _db.Materials.FindAsync(itemReq.MaterialId)
                ?? throw new KeyNotFoundException($"Material {itemReq.MaterialId} not found");

            po.Items.Add(new POItem
            {
                MaterialId = itemReq.MaterialId,
                Quantity   = itemReq.Quantity,
                UnitPrice  = itemReq.UnitPrice,
            });
        }

        _db.PurchaseOrders.Add(po);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(po.Id) ?? throw new Exception("Failed to retrieve created PO");
    }

    // ── Get by ID ─────────────────────────────────────────
    public async Task<PurchaseOrderDto?> GetByIdAsync(int id)
    {
        var po = await _db.PurchaseOrders
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Material)
            .FirstOrDefaultAsync(p => p.Id == id);

        return po == null ? null : MapToDto(po);
    }

    // ── Get All ───────────────────────────────────────────
    public async Task<List<PurchaseOrderSummaryDto>> GetAllAsync(string? status)
    {
        var query = _db.PurchaseOrders
            .Include(p => p.Vendor)
            .Include(p => p.Items)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) &&
            Enum.TryParse<POStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(p => p.Status == parsedStatus);
        }

        var list = await query.OrderByDescending(p => p.Date).ToListAsync();

        return list.Select(p => new PurchaseOrderSummaryDto(
            p.Id,
            p.PONumber,
            p.Date,
            p.DueDate,
            p.Status.ToString(),
            p.Vendor.Name,
            p.Items.Sum(i => i.Quantity * i.UnitPrice)
        )).ToList();
    }

    // ── Update Status ─────────────────────────────────────
    public async Task<PurchaseOrderDto?> UpdateStatusAsync(int id, string newStatus)
    {
        var po = await _db.PurchaseOrders
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Material)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (po == null) return null;

        if (!Enum.TryParse<POStatus>(newStatus, true, out var parsed))
            throw new ArgumentException($"Invalid status: {newStatus}");

        ValidateTransition(po.Status, parsed);
        po.Status = parsed;
        await _db.SaveChangesAsync();

        return MapToDto(po);
    }

    // ── Helpers ───────────────────────────────────────────
    private async Task<string> GeneratePONumberAsync()
    {
        var year  = DateTime.UtcNow.Year;
        var count = await _db.PurchaseOrders.CountAsync(p => p.Date.Year == year);
        return $"PO-{year}-{(count + 1):D4}";
    }

    private static void ValidateTransition(POStatus current, POStatus next)
    {
        var allowed = new Dictionary<POStatus, POStatus[]>
        {
            [POStatus.Draft]     = [POStatus.Confirmed, POStatus.Cancelled],
            [POStatus.Confirmed] = [POStatus.Shipped,   POStatus.Cancelled],
            [POStatus.Shipped]   = [POStatus.Received],
            [POStatus.Received]  = [],
            [POStatus.Cancelled] = [],
        };

        if (!allowed[current].Contains(next))
            throw new InvalidOperationException(
                $"Cannot transition from {current} to {next}");
    }

    private static PurchaseOrderDto MapToDto(PurchaseOrder po) => new(
        po.Id,
        po.PONumber,
        po.Date,
        po.DueDate,
        po.Status.ToString(),
        new VendorDto(po.Vendor.Id, po.Vendor.Name, po.Vendor.Email, po.Vendor.Phone, po.Vendor.Address),
        po.Items.Select(i => new POItemDto(
            i.Id,
            new MaterialDto(i.Material.Id, i.Material.Name, i.Material.Unit),
            i.Quantity,
            i.UnitPrice,
            i.Quantity * i.UnitPrice
        )).ToList(),
        po.Items.Sum(i => i.Quantity * i.UnitPrice),
        po.Notes
    );
}
