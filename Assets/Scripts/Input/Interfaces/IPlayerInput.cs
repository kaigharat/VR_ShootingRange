
using UnityEngine;

namespace Simbott.InputSystem
{
    public interface IPlayerInput
    {
        Vector2 Move { get; }
        Vector2 Look { get; }

        bool PrimaryPressed { get; }
        bool PrimaryHeld { get; }

        bool GripPressed { get; }
        bool SecondaryGripPressed { get; }

        bool ReloadPressed { get; }
        bool PausePressed { get; }
        bool ChamberPressed { get; }

    }
}
