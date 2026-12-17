using System;
using Mediator;

namespace Mushka.Application.Exhibitions.Commands;

public sealed record UpdateExhibitionCommand(Guid Id, ExhibitionDetails Exhibition) : ICommand;
