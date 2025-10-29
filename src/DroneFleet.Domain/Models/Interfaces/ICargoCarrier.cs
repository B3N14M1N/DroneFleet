using DroneFleet.Domain.Common;

namespace DroneFleet.Domain.Models.Interfaces;

public interface ICargoCarrier
{
    /// <summary>
    /// Gets the maximum cargo capacity in kilograms.
    /// </summary>
    double CapacityKg { get; }

    /// <summary>
    /// Gets the current cargo load in kilograms.
    /// </summary>
    double CurrentLoadKg { get; }

    /// <summary>
    /// Updates the cargo load carried by the drone.
    /// </summary>
    /// <param name="kilograms">The desired cargo load in kilograms.</param>
    /// <returns>A result describing the outcome of the update.</returns>
    Result UpdateLoad(double kilograms);

    /// <summary>
    /// Clears the cargo when supported by the aircraft.
    /// </summary>
    /// <returns>A result describing whether the unload succeeded.</returns>
    Result UnloadAll();
}
