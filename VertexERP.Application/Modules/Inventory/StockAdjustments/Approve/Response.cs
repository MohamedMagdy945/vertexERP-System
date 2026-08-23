using VertexERP.Domain.Modules.Inventory.Enums;

namespace VertexERP.Application.Modules.Inventory.StockAdjustments.Approve;
public sealed record Response(
    Guid Id,
    Guid WarehouseId,
    Guid ProductId,
    decimal Quantity,
    StockAdjustmentStatus Status);