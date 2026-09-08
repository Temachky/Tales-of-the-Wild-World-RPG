using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Animations;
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
        private AnimationController idleController;
        
        public Scene(Game game, OrthographicCamera _camera) : base(game)
        {
            this._camera = _camera;
        }
        public override void LoadContent()
        { 
            // загружаем json
            Texture2DAtlas atlas = Content.Load<Texture2DAtlas>("PlayerSanyaIdleJ");

            // загружаем кадры инимации, подлкючаем к нему json
            _spriteSheet = new SpriteSheet("PlayerSanyaIdleAnimation", atlas);
            // делаем анимацию
            _spriteSheet.DefineAnimation("idle", builder =>
            {
                 builder.IsLooping(true)
                 .AddFrame("sprite1", TimeSpan.FromSeconds(0.1)) 
                 .AddFrame("sprite2", TimeSpan.FromSeconds(0.1))
                 .AddFrame("sprite3", TimeSpan.FromSeconds(0.1))
                 .AddFrame("sprite4", TimeSpan.FromSeconds(0.1)); 
            });
            // делаем из заготовик полноценную анимацию
            SpriteSheetAnimation idleAnimation = _spriteSheet.GetAnimation("idle");
            // контроллер анимации
            idleController = new AnimationController(idleAnimation);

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

            // обновляем кадр
            idleController.Update(gameTime);
            
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
 
            // получаем текущий фрейм
            Texture2DRegion targetFrame = _spriteSheet.TextureAtlas[idleController.CurrentFrame];

            _spriteBatch.Begin(transformMatrix: _camera.GetViewMatrix(), samplerState: SamplerState.PointClamp);
            //  отрисовка
            _spriteBatch.Draw(player.texture, new Vector2(player.pos.X, player.pos.Y), null, Color.White, 0F, Vector2.Zero, new Vector2(0.15f, 0.15f), SpriteEffects.None, 0F);
            _spriteBatch.Draw(grisha1.texture, (Rectangle)grisha1.pos, Color.White);
            _spriteBatch.Draw(grisha2.texture, (Rectangle)grisha2.pos, Color.White);
            _spriteBatch.Draw(targetFrame.Texture, Vector2.Zero, targetFrame.Bounds, Color.White, 0F, new Vector2(targetFrame.Width / 2, targetFrame.Height), Vector2.One, SpriteEffects.None, 0F);
            
            _spriteBatch.End();
        }

    }
}