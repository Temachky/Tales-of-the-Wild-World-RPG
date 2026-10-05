using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Screens;

namespace MyMonoGameGame
{
    class Train : GameScreen
    {
        Sprite[] bounds = new Sprite[0];
        Player player;
        OrthographicCamera _camera;
        SpriteBatch _spriteBatch;
        Game game;
        public Train(Game game, OrthographicCamera camera) : base(game)
        {
            _camera = camera;
            this.game = game;
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            
            player = new Player(new RectangleF(0, 0, 0, 0), game, new RectangleF(0, 0, 10, 20));
            player.LoadPlayer();
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
           if(Keyboard.GetState().IsKeyDown(Keys.LeftShift))
             ScreenManager.CloseScreen();

           player.Move();
           player.UpdateLogic(gameTime, bounds);
           _camera.LookAt(new Vector2(player.pos.X, player.pos.Y));
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Gray);

            _spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix(), samplerState: SamplerState.PointClamp);
            player.DrawLogic(_spriteBatch);
            _spriteBatch.End();
            
        }
    }
}