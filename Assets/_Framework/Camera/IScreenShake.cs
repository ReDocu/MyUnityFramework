namespace Framework.Camera
{
    /// <summary>
    /// Abstraction over camera shake so callers (weapons, impacts, explosions) are impl-agnostic.
    /// The shipped implementation is a Core-only Perlin shake; a Cinemachine-Impulse variant can
    /// implement this later behind a package define without changing callers.
    /// </summary>
    public interface IScreenShake
    {
        bool IsShaking { get; }

        /// <summary>Shake with explicit parameters.</summary>
        void Shake(float amplitude, float frequency, float duration);

        /// <summary>Stop immediately and restore the rest pose.</summary>
        void StopShake();
    }
}
