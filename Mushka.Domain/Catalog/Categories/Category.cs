using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.Catalog.Categories;

public class Category : AggregateRoot
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsSizeRequired { get; set; }

    public bool IsAdditional { get; set; }

    public Category(
        Guid id,
        string name,
        int order,
        bool isSizeRequired,
        bool isAdditional)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);

        Id = id;
        Name = name;
        Order = order;
        IsSizeRequired = isSizeRequired;
        IsAdditional = isAdditional;
    }

#pragma warning disable CS8618
    private Category()
#pragma warning restore CS8618
    {
    }
}
