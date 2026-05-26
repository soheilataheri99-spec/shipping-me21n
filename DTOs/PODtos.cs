using System.ComponentModel.DataAnnotations;

namespace ShippingAPI.DTOs;

// ── Request DTOs ──────────────────────────────────────────

public record CreatePORequest(
    int VendorId,
    DateTime DueDate,
    List<CreatePOItemRequest> Items,
    string? Notes
);

public record CreatePOItemRequest(
    int MaterialId,
    [Range(0.0001, double.MaxValue)] decimal Quantity,
    [Range(0, double.MaxValue)] decimal UnitPrice
);

public record UpdatePOStatusRequest(string Status);

// ── Response DTOs ─────────────────────────────────────────

public record VendorDto(int Id, string Name, string Email, string Phone, string Address);

public record MaterialDto(int Id, string Name, string Unit);

public record POItemDto(
    int Id,
    MaterialDto Material,
    decimal Quantity,
    decimal UnitPrice,
    decimal TotalPrice
);

public record PurchaseOrderDto(
    int Id,
    string PONumber,
    DateTime Date,
    DateTime DueDate,
    string Status,
    VendorDto Vendor,
    List<POItemDto> Items,
    decimal TotalAmount,
    string? Notes
);

public record PurchaseOrderSummaryDto(
    int Id,
    string PONumber,
    DateTime Date,
    DateTime DueDate,
    string Status,
    string VendorName,
    decimal TotalAmount
);
