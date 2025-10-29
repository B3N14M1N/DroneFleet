using DroneFleet.Domain.Common;

namespace DroneFleet.Domain.Models.Interfaces;

public interface INavigable
{
    /// <summary>
    /// Sets the drone's next waypoint using latitude and longitude.
    /// </summary>
    /// <param name="lat">Latitude of the waypoint.</param>
    /// <param name="lon">Longitude of the waypoint.</param>
    /// <returns>A result describing whether the waypoint assignment succeeded.</returns>
    Result SetWaypoint(double lat, double lon);

    /// <summary>
    /// Gets the current waypoint coordinates, if set.
    /// </summary>
    (double lat, double lon)? CurrentWaypoint { get; }
}
