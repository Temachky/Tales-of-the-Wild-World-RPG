using System.Data;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Particles.Modifiers.Interpolators;
using MonoGame.Extended.Screens;
using MonoGame.Extended.ViewportAdapters;

namespace MyMonoGameGame
{ 
    // стартовое меню
    class StartMenu : GameScreen
    {
        //отрисовка
        SpriteBatch _spriteBatch;
        // камера
        OrthographicCamera _camera;
        // виртуальный экран
        ScalingViewportAdapter _adapter;
        Sprite logo;
        Sprite play;
        Sprite exit;

        public StartMenu(Game game, OrthographicCamera _camera, ScalingViewportAdapter adapter) : base(game)
        {
            this._camera = _camera;
            _adapter = adapter;
        }
        public override void LoadContent()
        { 
        
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        //погрудаем кнопки
            base.LoadContent();
            logo = new Sprite(Content.Load<Texture2D>("logo"), new RectangleF(290,100, 200, 50));
             play = new Sprite(Content.Load<Texture2D>("play"), new RectangleF(335, 200, 100, 50));
              exit = new Sprite(Content.Load<Texture2D>("exit"), new RectangleF(335, 300, 100, 50));
    
        }
        public override void Draw(GameTime gameTime)
        {
          GraphicsDevice.Clear(Color.Gray);

        _spriteBatch.Begin(transformMatrix: _adapter.GetScaleMatrix(), samplerState: SamplerState.PointClamp);
    
    //рисуем кнопки
          _spriteBatch.Draw(logo.texture, new Vector2(logo.pos.X, logo.pos.Y), Color.White);
           _spriteBatch.Draw(play.texture, new Vector2(play.pos.X, play.pos.Y), Color.White);
            _spriteBatch.Draw(exit.texture, new Vector2(exit.pos.X, exit.pos.Y), Color.White);

        _spriteBatch.End();

        
        }
        public override void Update(GameTime gameTime)
        {

            //переводим координаты мыши с виртуального экрана на нормальный
            if(Mouse.GetState().LeftButton == ButtonState.Pressed) {
                Point point = new Point(Mouse.GetState().X, Mouse.GetState().Y);
                Point posi = _adapter.PointToScreen(point);

             //проверяем нажимает ли мышь на кнопку
                if(exit.pos.Intersects((new RectangleF(posi.X, posi.Y ,10,10))))
                Game.Exit();
            
            
                if(play.pos.Intersects((new RectangleF(posi.X, posi.Y ,10,10))))
                ScreenManager.ShowScreen(new Scene(Game, _camera));
            }
        }
    }
 }