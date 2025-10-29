using DroneFleet.Domain.Common;

namespace DroneFleet.Domain.Models.Interfaces;

public interface IPhotoCapture
{
    /// <summary>
    /// Captures a photo using the drone's camera.
    /// </summary>
    /// <returns>A result describing the outcome of the capture.</returns>
    Result TakePhoto();

    /// <summary>
    /// Gets the total number of photos taken.
    /// </summary>
    int PhotoCount { get; }
}
