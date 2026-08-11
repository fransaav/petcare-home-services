using System;

namespace PetCare.BuildingBlocks.Commands;

public interface ICommand
{
    Guid CommandId { get; }
    DateTime OccurredOn { get; }
}
