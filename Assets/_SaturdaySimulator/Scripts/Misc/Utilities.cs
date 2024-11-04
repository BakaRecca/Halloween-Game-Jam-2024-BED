using UnityEngine;

namespace SaturdaySimulator
{
    public abstract class Utilities
    {
        /// <summary>
        /// Calculates acceleration from a distance over time
        /// </summary>
        /// <param name="maxSpeed">Max speed per second</param>
        /// <param name="time">Time before reaching our max speed in seconds</param>
        /// <returns>Acceleration</returns>
        public static float SpeedOverTime(float maxSpeed, float time)
        {
            return maxSpeed / time;
        }
    }

    public static class Extensions
    {
        public static float TimeLeft(this AudioSource source)
        {
            // A handy extension method to get the remaining time left of the current AudioClip
            // Checks for null and returns 0 if no clip is available
            // Don't need to check if the AudioSource.isPlaying,
            // because its "time" (playback position in seconds) variable starts and defaults to 0
            return source.clip == null ? 0f : source.clip.length - source.time;
        }
    }
}