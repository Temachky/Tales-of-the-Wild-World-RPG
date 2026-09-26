using System;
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
        Sprite stationSlolb;
        Sprite stationPlate;
        Sprite stationObjects;
        Sprite boundRight;
        Sprite boundDown;
        Sprite boundLeft;
        Sprite boundUp;
        List<Sprite> walls = new List<Sprite>();     
        Sprite grisha1;
        Sprite grisha2;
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

            boundDown = new Sprite(null, new RectangleF(-600,300,1000,100));
            boundRight = new Sprite(null, new RectangleF(300,-200,100,500));
            boundUp = new Sprite(null, new RectangleF(-600,-200,1000,100));
            boundLeft = new Sprite(null, new RectangleF(-600,-200,100,500));
        
            player = new Player(new RectangleF(0, 0, 0, 0), game, new RectangleF(0, 0, 10, 20));
              grisha1 = new Sprite(Content.Load<Texture2D>("box"), new RectangleF(100,100,50,50));
                grisha2 = new Sprite(Content.Load<Texture2D>("box"), new RectangleF(-100,-100,50,50));
            base.LoadContent();
            player.LoadPlayer();
            walls.Add(grisha1);
            walls.Add(boundDown);
            walls.Add(boundRight);
            walls.Add(boundLeft);
            walls.Add(boundUp);
            walls.Add(grisha2);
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
            _spriteBatch.Draw(pixel, (Rectangle)boundDown.pos , Color.White * 0.4f);
            _spriteBatch.Draw(pixel, (Rectangle)boundRight.pos, Color.White * 0.4f);
            _spriteBatch.Draw(pixel, (Rectangle)boundLeft.pos, Color.White * 0.4f);
            _spriteBatch.Draw(pixel, (Rectangle)boundUp.pos, Color.White * 0.4f);
            _spriteBatch.Draw(grisha1.texture, (Rectangle)grisha1.pos, Color.White);
            _spriteBatch.Draw(grisha2.texture, (Rectangle)grisha2.pos, Color.White);

            player.DrawLogic(_spriteBatch, _camera);
            
            _spriteBatch.End();
        }

    }
}