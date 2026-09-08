
using System;
using System.Net.Mime;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Animations;
using MonoGame.Extended.Graphics;

namespace MyMonoGameGame
{
    public class Player
    {
        // максимальная скорость котрую можно развить
        float maxspeed = 3F;
        // шаг интерполяции
        float lerp = 0.1f;
        // еще одна скорость
        float targetSpeedX;
        float targetSpeedY;
        SpriteSheet _spriteSheet;
        AnimationController idleController;
        // скорость (горизонтальная и вертикальная)
     Vector2 velocity = new(0,0);
     public Texture2D texture;
     public RectangleF pos;
     ContentManager Content;
       public Player(Texture2D tex, RectangleF pos, Game game)
        {
            this.texture = tex;
            this.pos = pos;
            Content = new ContentManager(game.Services);
            Content.RootDirectory = "Content";
        }   

        public void LoadPlayer()
        {
            Texture2DAtlas atlasIdle = Content.Load<Texture2DAtlas>("PlayerSanyaIdleJ");
            _spriteSheet = new SpriteSheet("PlayerSanyaIdleAnimation", atlasIdle);

            _spriteSheet.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("sprite1",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite2",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite3",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite4",TimeSpan.FromSeconds(0.1f));

            });
        
            SpriteSheetAnimation idleAnimtion = _spriteSheet.GetAnimation("idle");
            idleController = new AnimationController(idleAnimtion);
        }
// движение
        public void Move()
        {
            // всегда ставим скорость на ноль
           targetSpeedX = 0F;
           targetSpeedY = 0F;

          if(Keyboard.GetState().IsKeyDown(Keys.D))
        // разгоняем до максимумы (вправо)
           targetSpeedX = maxspeed;
          else if(Keyboard.GetState().IsKeyDown(Keys.A))
        // разгоняем до максимума (влево)
           targetSpeedX = -maxspeed;
          if(Keyboard.GetState().IsKeyDown(Keys.S))
           targetSpeedY = maxspeed;            
          else if(Keyboard.GetState().IsKeyDown(Keys.W)) 
           targetSpeedY = -maxspeed;
        
        // текущая скорость с помощью интерполяции (нынешняя скорость, макс скорость, шаг интерполяции) интерполяция всегда плавно подгоняет speed к targetspeed
         velocity.X = MathHelper.Lerp(velocity.X, targetSpeedX, lerp);
         velocity.Y = MathHelper.Lerp(velocity.Y, targetSpeedY, lerp);
        //  меняем позици. в зависимости от скорости
         pos.X += velocity.X;
         pos.Y += velocity.Y;
      
        }
        public void UpdateLogic(GameTime gametime)
        {
            idleController.Update(gametime);
        }
        public void DrawLogic(SpriteBatch _spriteBatch, OrthographicCamera _camera)
        {
            Texture2DRegion CurrentFrame = _spriteSheet.TextureAtlas[idleController.CurrentFrame];

            _spriteBatch.Draw(CurrentFrame.Texture, Vector2.Zero, CurrentFrame.Bounds, Color.White, 0F, new Vector2(CurrentFrame.Width / 2, CurrentFrame.Height), Vector2.One, SpriteEffects.None, 0F);
            
            
        }
    }
}