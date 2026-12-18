using System;
using Mushka.Api.Suppliers.Models;
using Mushka.Application.Suppliers.Commands;

namespace Mushka.Api.Suppliers.Converters;

public interface ISupplierRequestConverter
{
    CreateSupplierCommand ToCreateCommand(CreateSupplierRequestModel request);

    UpdateSupplierCommand ToUpdateCommand(Guid id, UpdateSupplierRequestModel request);
}
