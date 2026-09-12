
using System;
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
        bool IsNotMoving = true;
        bool IsMovingSouth = false;
        // максимальная скорость котрую можно развить
        float maxspeed = 3F;
        // шаг интерполяции
        float lerp = 0.1f;
        // еще одна скорость
        float targetSpeedX;
        float targetSpeedY;
        SpriteSheet _spriteSheet;
        SpriteSheet _spriteSheetRun;
        AnimationController idleController;
        AnimationController southController;
        // скорость (горизонтальная и вертикальная)
     Vector2 velocity = new(0,0);
     public RectangleF pos;
     ContentManager Content;
       public Player(RectangleF pos, Game game)
        {
            this.pos = pos;
            Content = new ContentManager(game.Services);
            Content.RootDirectory = "Content";
        }   

        public void LoadPlayer()
        {
            Texture2DAtlas atlasSouth = Content.Load<Texture2DAtlas>("PlayerSanyaSouthJ");
            _spriteSheetRun = new SpriteSheet("PlayerSanyaIdleAnimation", atlasSouth);

            _spriteSheetRun.DefineAnimation("south", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("sprite_1",TimeSpan.FromSeconds(0.3f))
                .AddFrame("sprite_2",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite_3",TimeSpan.FromSeconds(0.1f))
                //.AddFrame("sprite_4",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite_5",TimeSpan.FromSeconds(0.1f))
                //.AddFrame("sprite_4",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite_3",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite_2",TimeSpan.FromSeconds(0.1f));

            });

            SpriteSheetAnimation southAnimtion = _spriteSheetRun.GetAnimation("south");
            southController = new AnimationController(southAnimtion);

            Texture2DAtlas atlasIdle = Content.Load<Texture2DAtlas>("PlayerSanyaIdleJ");
            _spriteSheet = new SpriteSheet("PlayerSanyaIdleAnimation", atlasIdle);

            _spriteSheet.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("sprite1",TimeSpan.FromSeconds(0.3f))
                .AddFrame("sprite2",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite3",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite4",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite3",TimeSpan.FromSeconds(0.1f))
                .AddFrame("sprite2",TimeSpan.FromSeconds(0.1f));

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
         
          if(Keyboard.GetState().IsKeyDown(Keys.D)){
        // разгоняем до максимумы (вправо)
           targetSpeedX = maxspeed;
          }
          else if(Keyboard.GetState().IsKeyDown(Keys.A)){
        // разгоняем до максимума (влево)
           targetSpeedX = -maxspeed;
          } 
           if(Keyboard.GetState().IsKeyDown(Keys.S)){
           targetSpeedY = maxspeed;
          }  
           else if(Keyboard.GetState().IsKeyDown(Keys.W)){ 
           targetSpeedY = -maxspeed;
          } 
        
           if (targetSpeedX == 0F && targetSpeedY == 0F)
             {
            IsNotMoving = true;
            IsMovingSouth = false; 
            }
            else
            {
           IsNotMoving = false;
        
            if (targetSpeedX > 0)
            {
            IsMovingSouth = true;
            }
            else
            {
            IsMovingSouth = false; 
            }
            }
          
        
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
            southController.Update(gametime);
        }
        public void DrawLogic(SpriteBatch _spriteBatch, OrthographicCamera _camera)
        {  if(IsNotMoving) {
            Texture2DRegion CurrentFrame = _spriteSheet.TextureAtlas[idleController.CurrentFrame];

            _spriteBatch.Draw(CurrentFrame.Texture, new Vector2(pos.X, pos.Y), CurrentFrame.Bounds, Color.White, 0F, new Vector2(CurrentFrame.Width / 2, CurrentFrame.Height), Vector2.One, SpriteEffects.None, 0F);
            
            }

            if(IsMovingSouth)
            {
                Texture2DRegion CurrentFrame = _spriteSheetRun.TextureAtlas[southController.CurrentFrame];

                  _spriteBatch.Draw(CurrentFrame.Texture, new Vector2(pos.X, pos.Y), CurrentFrame.Bounds, Color.White, 0F, new Vector2(CurrentFrame.Width / 2, CurrentFrame.Height), Vector2.One, SpriteEffects.None, 0F);
            

            }
        }
    }
}