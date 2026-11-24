using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using MonoGame.Extended;
using Microsoft.Xna.Framework.Input;
using System.Runtime.Intrinsics.X86;

namespace Rog
{
    public class Arena : Screen
    {
        Sprite grass_tile;
        Game game;
        int LastWheelValue;
        public Arena(Game game)
        {
            
            this.game = game;
            LastWheelValue = 0;
        }

        public override void LoadContent()
        {
            
            grass_tile = new Sprite(Global.Content.Load<Texture2D>("grass_tile"), new RectangleF(0,0,150,75));    
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {   KeyboardState KeyState = Keyboard.GetState();
            MouseState Mousest = Mouse.GetState();

            if(KeyState.IsKeyDown(Keys.Escape))
                game.Exit();

            if(KeyState.IsKeyDown(Keys.P))
            {
                Map map = new Map();
                map.GenerateMap();
            }
            // метод концентрации камеры на мыши
            if(Mousest.LeftButton == ButtonState.Pressed)
            {   Vector2 MouseLastPos = Global._camera.Center; 
                Vector2 MousePos = new Vector2(Mousest.X, Mousest.Y);

                MouseLastPos.X = MathHelper.Lerp(MouseLastPos.X, MousePos.X, 0.05f);
                MouseLastPos.Y = MathHelper.Lerp(MouseLastPos.Y, MousePos.Y, 0.05f);

                Global._camera.LookAt(MouseLastPos);
            }

            int DeltaWheel = Mousest.ScrollWheelValue - LastWheelValue;

            if(DeltaWheel > 0)
                Global._camera.ZoomIn(0.1f);
            if(DeltaWheel < 0)
                Global._camera.ZoomOut(0.1f);

            LastWheelValue = Mousest.ScrollWheelValue;       
        }

        public override void Draw(GameTime gameTime)
        {
            Global._spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Global._camera.GetViewMatrix());

            int x = 950;
            int y = 200;
            int RowGrassTile = 950;
            // цикл отрисовки колонок (6 колонов)
            for(byte i = 0;i < 6; i++)
            {   
                // рисуем колонки вниз (10 тайлов в одной колонке)
                for(byte p = 0;p < 10; p++ ){
                // вначале риусем верхний тайл 
                // затем смещаем на на 75 в право и на 25 вниз
                 Global._spriteBatch.Draw(grass_tile.texture, new Rectangle(x, y, (int) grass_tile.pos.Width, (int) grass_tile.pos.Height) ,Color.White);
                 x += 75;
                 y += 25;
                }
                
                // указываем где будет верхний тайл следущей колонки по оси x 
                RowGrassTile -= 75;
                x = RowGrassTile;
                // указываем где будет следущий верхний тайл колонки по оси y
                y -= 225;
            }

            Global._spriteBatch.End();
        }
    }
}
