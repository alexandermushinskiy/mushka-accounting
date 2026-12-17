using System;

namespace Mushka.Legacy.Domain.Extensibility.Entities
{
    public interface IEntity
    {
        Guid Id { get; set; }
    }
}