
using UnityEngine;

namespace Simbott.InputSystem
{
    public class DesktopPlayerInput : MonoBehaviour, IPlayerInput
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }

        public bool PrimaryPressed { get; private set; }
        public bool PrimaryHeld { get; private set; }

        public bool GripPressed { get; private set; }
        public bool SecondaryGripPressed { get; private set; }

        public bool ReloadPressed { get; private set; }
        public bool PausePressed { get; private set; }
        public bool ChamberPressed { get; private set; }
        private void Update()
        {
            ReadMovement();
            ReadButtons();
        }

        private void ReadMovement()
        {
            Move = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

            Look = new Vector2(
                Input.GetAxisRaw("Mouse X"),
                Input.GetAxisRaw("Mouse Y")
            );
        }

        private void ReadButtons()
        {
            PrimaryPressed = Input.GetMouseButtonDown(0);
            PrimaryHeld = Input.GetMouseButton(0);

            GripPressed = Input.GetKeyDown(KeyCode.Q);
            ChamberPressed = Input.GetKeyDown(KeyCode.T);

            SecondaryGripPressed =
                Input.GetKeyDown(KeyCode.E);

            ReloadPressed = Input.GetKeyDown(KeyCode.R);

            PausePressed = Input.GetKeyDown(KeyCode.Escape);
        }
    }
}
