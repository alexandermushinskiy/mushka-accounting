using System;
using Mushka.Api.Exhibitions.Models;
using Mushka.Application.Exhibitions.Commands;

namespace Mushka.Api.Exhibitions.Converters;

public interface IExhibitionRequestConverter
{
    CreateExhibitionCommand ToCreateCommand(ExhibitionRequestModel request);

    UpdateExhibitionCommand ToUpdateCommand(Guid id, ExhibitionRequestModel request);
}
