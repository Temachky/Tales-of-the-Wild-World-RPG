using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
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
        Sprite[] bounds = new Sprite[5];
        Sprite AnBackground;
        Sprite Background;
        Sprite stationSlolb, stationPlate, stationObjects; 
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
            // down
            bounds[0] = new Sprite(null, new RectangleF(-400,119,1000,100));
            // right
            bounds[1] = new Sprite(null, new RectangleF(490,-200,100,500));
            // up
            bounds[2] = new Sprite(null, new RectangleF(-400,-200,1000,100));
            // left 
            bounds[3] = new Sprite(null, new RectangleF(-96,-200,100,500));
            //house
            bounds[4] = new Sprite(null, new RectangleF(133,-75,197,115));

            stationObjects = new Sprite(Content.Load<Texture2D>("stationObjects"), new RectangleF(0, -117, 500, 250));
            stationPlate = new Sprite(Content.Load<Texture2D>("stationPlate"), new RectangleF(0, -117, 500, 250));
            stationSlolb = new Sprite(Content.Load<Texture2D>("stationStolb"), new RectangleF(0, -117, 500, 250));
        
            player = new Player(new RectangleF(0, 0, 0, 0), game, new RectangleF(0, 0, 10, 20));
           
            base.LoadContent();
            player.LoadPlayer();
        }
        public override void Update(GameTime gameTime)
        {
            // движение, концентрация камеры на игроке, выход в меню
           player.Move();
           if(Keyboard.GetState().IsKeyDown(Keys.Escape))
                ScreenManager.CloseScreen();

           if(Keyboard.GetState().IsKeyDown(Keys.RightShift))
                ScreenManager.ShowScreen(new Train(game, _camera));
                    
            player.UpdateLogic(gameTime, bounds);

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
            // задний фон
            for(int y = -355; y < 645; y += (int)Background.pos.Height)
            {
                for(int x = -500; x < 1000; x += (int)Background.pos.Width)
                {
                    _spriteBatch.Draw(Background.texture, new Rectangle(x,y,500,250), Color.White);
                }
            }

            _spriteBatch.Draw(stationPlate.texture, (Rectangle)stationPlate.pos, Color.White);
            _spriteBatch.Draw(stationObjects.texture, (Rectangle)stationObjects.pos, Color.White);
            _spriteBatch.Draw(stationSlolb.texture, (Rectangle)stationSlolb.pos, Color.White);

            // _spriteBatch.Draw(pixel, (Rectangle)bounds[4].pos, Color.White * 0.4f);

            player.DrawLogic(_spriteBatch);
            
            _spriteBatch.End();
        }

    }
}