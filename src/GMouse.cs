using Microsoft.Xna.Framework.Input;

namespace Rog
{
    public static class GMouse
    {
        public static MouseState state;

        public static void UpdateMouseState()
        {
            state = Mouse.GetState();
        }

        public static bool IsRightClick()
        {
            return state.RightButton == ButtonState.Pressed ? true : false;
        }

        public static bool IsLeftClick()
        {
            return state.LeftButton == ButtonState.Pressed ? true : false;
        }
    }
}