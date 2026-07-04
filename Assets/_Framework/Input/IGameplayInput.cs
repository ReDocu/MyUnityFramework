using System;
using UnityEngine;

namespace Framework.Input
{
    /// <summary>
    /// Abstraction over gameplay input so consumers depend on an interface, not on a
    /// concrete backend or the Input System directly (mirrors the SO <c>InputReader</c>
    /// pattern from unity-multiplayer / third-person-combat — the corpus' cleanest input layer).
    /// Swap the implementation for AI, replays, or tests without touching gameplay code.
    /// </summary>
    public interface IGameplayInput
    {
        /// <summary>Current movement axis (WASD / left stick), range roughly [-1,1] per axis.</summary>
        Vector2 MoveInput { get; }

        /// <summary>Current look/aim delta (mouse delta / right stick).</summary>
        Vector2 LookInput { get; }

        /// <summary>True while the sprint control is held.</summary>
        bool IsSprinting { get; }

        /// <summary>True while the crouch control is held.</summary>
        bool IsCrouching { get; }

        event Action JumpPerformed;
        event Action JumpCanceled;
        event Action AttackPerformed;
        event Action AttackCanceled;
        event Action InteractPerformed;
        event Action PreviousPerformed;
        event Action NextPerformed;

        /// <summary>Enable the gameplay action map and start dispatching events.</summary>
        void Enable();

        /// <summary>Disable the gameplay action map and stop dispatching events.</summary>
        void Disable();
    }
}
