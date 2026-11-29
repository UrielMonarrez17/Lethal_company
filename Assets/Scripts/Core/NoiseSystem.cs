using System;
using UnityEngine;

/// <summary>
/// Spatial sound event bus used by sound-sensitive enemies (Eyeless Dog)
/// and explicitly ignored by deaf enemies (Thumper).
/// </summary>
public static class NoiseSystem
{
    public struct NoiseEvent
    {
        public Vector3 Position;
        public float Radius;
        public float Loudness;
        public GameObject Source;
        public float Timestamp;
    }

    public static event Action<NoiseEvent> OnNoiseEmitted;

    public static void EmitNoise(Vector3 position, float radius, float loudness, GameObject source = null)
    {
        if (radius <= 0f || loudness <= 0f) return;

        var evt = new NoiseEvent
        {
            Position = position,
            Radius = radius,
            Loudness = loudness,
            Source = source,
            Timestamp = Time.time
        };

        OnNoiseEmitted?.Invoke(evt);
    }
}
