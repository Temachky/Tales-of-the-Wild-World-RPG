using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Screens;
using MonoGame.Extended.Serialization.Json;

namespace MyMonoGameGame
{
    // основная сцена игры
    public class Scene : GameScreen
    {
        // сюда спрайты
        Player grisha1;
        Player grisha2;
        Player player;
        SpriteBatch _spriteBatch;
        OrthographicCamera _camera;
        SpriteSheet _spriteSheet;
        
        public Scene(Game game, OrthographicCamera _camera) : base(game)
        {
            this._camera = _camera;
        }
        public override void LoadContent()
        { 
             
            // подсасывание контента
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            player = new Player(Content.Load<Texture2D>("warrior"), new RectangleF(0,0,100,100));
              grisha1 = new Player(Content.Load<Texture2D>("box"), new RectangleF(100,100,100,100));
                grisha2 = new Player(Content.Load<Texture2D>("box"), new RectangleF(-100,-100,100,100));
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            // движение, концентрация камеры на игроке, выход в меню
           player.Move();
           _camera.LookAt(new Vector2(player.pos.X, player.pos.Y));
           if(Keyboard.GetState().IsKeyDown(Keys.RightShift))
                ScreenManager.CloseScreen();
            
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix());
            //  отрисовка
            _spriteBatch.Draw(player.texture, new Vector2(player.pos.X, player.pos.Y), null, Color.White, 0F, Vector2.Zero, new Vector2(0.15f, 0.15f), SpriteEffects.None, 0F);
            _spriteBatch.Draw(grisha1.texture, (Rectangle)grisha1.pos, Color.White);
            _spriteBatch.Draw(grisha2.texture, (Rectangle)grisha2.pos, Color.White);
            
            _spriteBatch.End();
        }

    }
}