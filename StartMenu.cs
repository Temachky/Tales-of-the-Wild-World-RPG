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
    class StartMenu : GameScreen
    {
        SpriteBatch _spriteBatch;
        OrthographicCamera _camera;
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
            base.LoadContent();
            logo = new Sprite(Content.Load<Texture2D>("logo"), new Rectangle(290,100, 200, 50));
             play = new Sprite(Content.Load<Texture2D>("play"), new Rectangle(335, 200, 100, 50));
              exit = new Sprite(Content.Load<Texture2D>("exit"), new Rectangle(335, 300, 100, 50));
    
        }
        public override void Draw(GameTime gameTime)
        {
          GraphicsDevice.Clear(Color.Gray);

        _spriteBatch.Begin(transformMatrix: _adapter.GetScaleMatrix(), samplerState: SamplerState.PointClamp);
    
          _spriteBatch.Draw(logo.texture, logo.pos, Color.White);
           _spriteBatch.Draw(play.texture, play.pos, Color.White);
            _spriteBatch.Draw(exit.texture, exit.pos, Color.White);

        _spriteBatch.End();

        
        }
        public override void Update(GameTime gameTime)
        {
            if(Mouse.GetState().LeftButton == ButtonState.Pressed) {
                Point point = new Point(Mouse.GetState().X, Mouse.GetState().Y);
                Point posi = _adapter.PointToScreen(point);

          
                if(exit.pos.Intersects((new Rectangle(posi.X, posi.Y ,10,10))))
                Game.Exit();
            
            
                if(play.pos.Intersects((new Rectangle(posi.X, posi.Y ,10,10))))
                ScreenManager.ShowScreen(new Scene(Game, _camera));
            }
        }
    }
 }