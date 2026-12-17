using Mediator;

namespace Mushka.Application.Exhibitions.Commands;

public sealed record CreateExhibitionCommand(ExhibitionDetails Exhibition) : ICommand;
