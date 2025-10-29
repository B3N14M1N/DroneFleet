using DroneFleet.Domain.Common;

namespace DroneFleet.Domain.Models.Interfaces;

public interface IFlightControl
{
    /// <summary>
    /// Initiates the drone's takeoff sequence.
    /// </summary>
    /// <returns>A result describing the outcome of the take-off.</returns>
    Result TakeOff();

    /// <summary>
    /// Initiates the drone's landing sequence.
    /// </summary>
    /// <returns>A result describing the outcome of the landing.</returns>
    Result Land();
}
