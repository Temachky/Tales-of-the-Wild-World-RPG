using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Screens;

namespace MyMonoGameGame
{
    // основная сцена игры
    public class Scene : GameScreen
    {
        // сюда спрайты   
        Sprite Background;
        Sprite stationSlolb;
        Sprite stationPlate;
        Sprite stationObjects;
        Sprite boundRight;
        Sprite boundDown;
        Sprite boundLeft;
        Sprite boundUp;
        List<Sprite> walls = new List<Sprite>();     
        Player player;
        SpriteBatch _spriteBatch;
        OrthographicCamera _camera;
        Game game;
        
        public Scene(Game game, OrthographicCamera _camera) : base(game)
        {
            this._camera = _camera;
            this.game = game;

        }
        public override void LoadContent()
        { 

            // подсасывание контента
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            Background = new Sprite(Content.Load<Texture2D>("BackgroundStation"), new RectangleF(-400,-250,500,250));

            boundDown = new Sprite(null, new RectangleF(-400,132,1000,100));
            boundRight = new Sprite(null, new RectangleF(490,-200,100,500));
            boundUp = new Sprite(null, new RectangleF(-400,-200,1000,100));
            boundLeft = new Sprite(null, new RectangleF(-96,-200,100,500));

            stationObjects = new Sprite(Content.Load<Texture2D>("stationObjects"), new RectangleF(0, -105, 500, 250));
            stationPlate = new Sprite(Content.Load<Texture2D>("stationPlate"), new RectangleF(0, -105, 500, 250));
            stationSlolb = new Sprite(Content.Load<Texture2D>("stationStolb"), new RectangleF(0, -105, 500, 250));
        
            player = new Player(new RectangleF(0, 0, 0, 0), game, new RectangleF(0, 0, 10, 20));
           
            base.LoadContent();
            player.LoadPlayer();
            walls.Add(boundDown);
            walls.Add(boundRight);
            walls.Add(boundLeft);
            walls.Add(boundUp);
        }
        public override void Update(GameTime gameTime)
        {
            // движение, концентрация камеры на игроке, выход в меню
           player.Move();
           if(Keyboard.GetState().IsKeyDown(Keys.RightShift))
                ScreenManager.CloseScreen();
            player.UpdateLogic(gameTime);

        // проверка ударяется ли игрок со стеной
            foreach (Sprite sprite in walls) {
             RectangleF intersection = RectangleF.Intersect(sprite.pos, player.bounds);

            if (intersection.Width > 0 && intersection.Height > 0) 
             {
                 if (intersection.Width < intersection.Height) 
                 {
                     if (player.pos.X < sprite.pos.X)
                         player.pos.X -= intersection.Width;
                     else
                         player.pos.X += intersection.Width;
                 }
                 else 
                 {
                     if (player.pos.Y < sprite.pos.Y)
                         player.pos.Y -= intersection.Height;
                     else
                         player.pos.Y += intersection.Height;
                 }
            }
         }

         _camera.LookAt(new Vector2(player.pos.X, player.pos.Y));
        }

            public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Gray);

            Texture2D pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] {Color.White});

            _spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix(), samplerState: SamplerState.PointClamp);
            //  отрисовка
            // _spriteBatch.Draw(pixel, (Rectangle)boundDown.pos , Color.White * 0.4f);
            // _spriteBatch.Draw(pixel, (Rectangle)boundRight.pos, Color.White * 0.4f);
            // _spriteBatch.Draw(pixel, (Rectangle)boundLeft.pos, Color.White * 0.4f);
            // _spriteBatch.Draw(pixel, (Rectangle)boundUp.pos, Color.White * 0.4f);
            // задний фон
            for(bool IsEnd = false; IsEnd == true;)
            {
                int x = -400;
                int y = -250;
                
                for(;;){
                 _spriteBatch.Draw(Background.texture, new Rectangle(x, y, 500, 250), Color.White);
                  x += 500;

                 if (x >= 600)
                  { x = -400;
                   y += -y;}

                 if (y >= 500)
                  IsEnd = true;
                  break;

                }
            }

            _spriteBatch.Draw(stationPlate.texture, (Rectangle)stationPlate.pos, Color.White);
            _spriteBatch.Draw(stationObjects.texture, (Rectangle)stationObjects.pos, Color.White);
            _spriteBatch.Draw(stationSlolb.texture, (Rectangle)stationSlolb.pos, Color.White);

            player.DrawLogic(_spriteBatch, _camera);
            
            _spriteBatch.End();
        }

    }
}