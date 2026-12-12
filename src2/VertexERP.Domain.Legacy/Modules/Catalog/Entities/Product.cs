using VertexERP.Domain.Common;

namespace VertexERP.Domain.Modules.Catalog.Entities;

public sealed class Product : Entity
{
    // Basic Information
    public string Name { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public string? Barcode { get; private set; } = default!;
    public string? Description { get; private set; } = default!;

    // Pricing
    public decimal CostPrice { get; private set; }
    public decimal SellingPrice { get; private set; }


    // Status
    public bool IsAvailable { get; private set; }

    // Navigation Collections
    private Product() { }

    public Product(string name, string code, decimal costPrice, decimal sellingPrice,
                     string? barcode = null, string? description = null)
    {
        Name = name;
        Code = code;
        Barcode = barcode;
        Description = description;

        CostPrice = costPrice;
        SellingPrice = sellingPrice;

        IsAvailable = true;
    }

    public void Update(string name, string code, decimal costPrice, decimal sellingPrice,
            Guid categoryId, Guid unitId, string? description)
    {
        Name = name;
        Code = code;
        Description = description;

        CostPrice = costPrice;
        SellingPrice = sellingPrice;



        MarkAsUpdated();
    }

    public void Activate()
    {
        IsAvailable = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsAvailable = false;
        MarkAsUpdated();
    }

}