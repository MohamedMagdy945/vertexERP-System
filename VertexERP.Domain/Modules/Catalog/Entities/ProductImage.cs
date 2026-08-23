using VertexERP.Domain.Common;

namespace VertexERP.Domain.Modules.Catalog.Entities;

public sealed class ProductImage : Entity
{
    public string Url { get; private set; } = default!;
    public string? AltText { get; private set; }
    public bool IsPrimary { get; private set; }
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = default!;
    private ProductImage() { }

    public ProductImage(string url, bool isPrimary = false, string? altText = null)
    {
        Url = url;
        IsPrimary = isPrimary;
        AltText = altText;
    }

    public ProductImage(string url, Guid productId, bool isPrimary = false, string? altText = null) : this(url, isPrimary, altText)
    {
        ProductId = productId;
    }

    public void Update(string url, string? altText)
    {
        Url = url;
        AltText = altText;

        MarkAsUpdated();
    }

    public void SetAsPrimary()
    {
        IsPrimary = true;

        MarkAsUpdated();
    }

    public void RemoveAsPrimary()
    {
        IsPrimary = false;

        MarkAsUpdated();
    }
}