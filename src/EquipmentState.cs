using Microsoft.Xna.Framework.Input;

namespace Rog
{
    public static class EquipmentState
    {
        public static MouseState Mstate;
        public static KeyboardState Kstate;

        public static void UpdateState()
        {
            Mstate = Mouse.GetState();
            Kstate = Keyboard.GetState();
        }

        public static bool IsRightClick()
        {
            return Mstate.RightButton == ButtonState.Pressed ? true : false;
        }

        public static bool IsLeftClick()
        {
            return Mstate.LeftButton == ButtonState.Pressed ? true : false;
        }
    }
}