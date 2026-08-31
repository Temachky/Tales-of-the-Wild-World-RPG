using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Screens;

namespace MyMonoGameGame
{
    public class Scene : GameScreen
    {
        Player grisha1;
        Player grisha2;
        Player player;
        SpriteBatch _spriteBatch;
        OrthographicCamera _camera;
        
        public Scene(Game game, OrthographicCamera _camera) : base(game)
        {
            this._camera = _camera;
        }
        public override void LoadContent()
        { 
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            player = new Player(Content.Load<Texture2D>("warrior"), new Rectangle(0,0,100,100));
              grisha1 = new Player(Content.Load<Texture2D>("box"), new Rectangle(100,100,100,100));
                grisha2 = new Player(Content.Load<Texture2D>("box"), new Rectangle(-100,-100,100,100));
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
           player.Move();
           _camera.LookAt(player.pos.Location.ToVector2());
           if(Keyboard.GetState().IsKeyDown(Keys.RightShift))
                ScreenManager.CloseScreen();
            
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix());
            
            _spriteBatch.Draw(player.texture, player.pos, Color.White);
            _spriteBatch.Draw(grisha1.texture, grisha1.pos, Color.White);
            _spriteBatch.Draw(grisha2.texture, grisha2.pos, Color.White);
            
            _spriteBatch.End();
        }

    }
}