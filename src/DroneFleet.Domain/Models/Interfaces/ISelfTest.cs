using DroneFleet.Domain.Common;

namespace DroneFleet.Domain.Models.Interfaces;

public interface ISelfTest
{
    /// <summary>
    /// Runs a self-test on the drone's systems.
    /// </summary>
    /// <returns>An operation result describing the outcome of the test.</returns>
    Result RunSelfTest();
}
