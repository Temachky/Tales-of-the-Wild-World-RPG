using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using Microsoft.Xna.Framework.Input;

namespace Rog
{
    public class Arena : Screen
    {
        Game game;
        int LastWheelValue;
        Map map;
        MouseState state;
        public Arena(Game game)
        {
            map = new Map();
            this.game = game;
            LastWheelValue = 0;
        }

        public override void LoadContent()
        {
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState KeyState = Keyboard.GetState();
            state = Mouse.GetState();

            if (KeyState.IsKeyDown(Keys.Escape))
                game.Exit();

            // метод концентрации камеры на мыши и зум
            if (state.RightButton == ButtonState.Pressed)
            {
                Vector2 MouseLastPos = Global._camera.Center;
                Vector2 MousePos = new Vector2(state.X, state.Y);

                MouseLastPos.X = MathHelper.Lerp(MouseLastPos.X, MousePos.X, 0.05f);
                MouseLastPos.Y = MathHelper.Lerp(MouseLastPos.Y, MousePos.Y, 0.05f);

                Global._camera.LookAt(MouseLastPos);
            }

            int DeltaWheel = state.ScrollWheelValue - LastWheelValue;

            if (DeltaWheel > 0)
                Global._camera.ZoomIn(0.1f);
            if (DeltaWheel < 0)
                Global._camera.ZoomOut(0.1f);

            LastWheelValue = state.ScrollWheelValue;
            //конец настройки камеры

            map.MapUpdateLogic(950, 200, Global._camera.ScreenToWorld(state.Position.ToVector2()));

        }

        public override void Draw(GameTime gameTime)
        {
            Global._spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Global._camera.GetViewMatrix());

            map.AllDrawLogic();

            Global._spriteBatch.End();

            Global._spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            Global._spriteBatch.DrawString(Global.font, $"coordinates: {map.turnManager.players[0].sprite.pos.X}, {map.turnManager.players[0].sprite.pos.Y}", new Vector2(10, 10), Color.Red);

            Global._spriteBatch.End();
        }
    }
}