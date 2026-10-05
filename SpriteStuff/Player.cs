
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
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
        // скорость (горизонтальная и вертикальная)
        Vector2 velocity = new(0,0);
        public RectangleF pos;
        ContentManager Content;
        private AnimatedSprite _player;
        public RectangleF bounds;
       public Player(RectangleF pos, Game game, RectangleF bounds)
        {
            this.bounds = bounds;
            this.pos = pos;
            Content = new ContentManager(game.Services);
            Content.RootDirectory = "Content";
        }   

        public void LoadPlayer()
        {
            // регестрируем анимации
            Texture2DAtlas atlas = Content.Load<Texture2DAtlas>("PlayerAnimtions");
            SpriteSheet _spriteSheet = new SpriteSheet("PlayerAnimtions-texture", atlas);

            _spriteSheet.DefineAnimation("idle", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("idle1", TimeSpan.FromSeconds(0.1))
                .AddFrame("idle2", TimeSpan.FromSeconds(0.1))
                .AddFrame("idle3", TimeSpan.FromSeconds(0.1))
                .AddFrame("idle4", TimeSpan.FromSeconds(0.1))
                .AddFrame("idle3", TimeSpan.FromSeconds(0.1))
                .AddFrame("idle2", TimeSpan.FromSeconds(0.1));
            });

             _spriteSheet.DefineAnimation("backward", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("runBackward1", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward2", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward5", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runBackward2", TimeSpan.FromSeconds(0.1));
            });

             _spriteSheet.DefineAnimation("forward", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("runForward1", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward2", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward5", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runForward2", TimeSpan.FromSeconds(0.1));
            });

             _spriteSheet.DefineAnimation("south", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("runSouth1", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth2", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth5", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runSouth2", TimeSpan.FromSeconds(0.1));
            });

             _spriteSheet.DefineAnimation("west", builder =>
            {
                builder.IsLooping(true)
                .AddFrame("runWest1", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest2", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest5", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest4", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest3", TimeSpan.FromSeconds(0.1))
                .AddFrame("runWest2", TimeSpan.FromSeconds(0.1));

                _player = new AnimatedSprite(_spriteSheet, "idle");
                _player.Origin = new Vector2(_player.Size.X / 2, _player.Size.Y / 2);
            });
        }   
         public void Move()
        {
            // всегда ставим скорость на ноль
           targetSpeedX = 0F;
           targetSpeedY = 0F;

           string NextAnimation = _player.CurrentAnimation;

           var KeyBoardState = Keyboard.GetState();
         
          if(KeyBoardState.IsKeyDown(Keys.D)){
        // разгоняем до максимумы (вправо)
           targetSpeedX = maxspeed;
           NextAnimation = "south";
          }
          else if(KeyBoardState.IsKeyDown(Keys.A)){
        // разгоняем до максимума (влево)
           targetSpeedX = -maxspeed;
           NextAnimation = "west";
          }

           if(KeyBoardState.IsKeyDown(Keys.S)){
           targetSpeedY = maxspeed;
           NextAnimation = "forward";
          }  
           else if(KeyBoardState.IsKeyDown(Keys.W)){ 
           targetSpeedY = -maxspeed;
           NextAnimation = "backward";
          } 

          if(targetSpeedX == 0 && targetSpeedY == 0)
          NextAnimation = "idle";

          if(_player.CurrentAnimation != NextAnimation)
          _player.SetAnimation(NextAnimation);

        // текущая скорость с помощью интерполяции (нынешняя скорость, макс скорость, шаг интерполяции) интерполяция всегда плавно подгоняет speed к targetspeed
         velocity.X = MathHelper.Lerp(velocity.X, targetSpeedX, lerp);
         velocity.Y = MathHelper.Lerp(velocity.Y, targetSpeedY, lerp);
        
        //  меняем позици. в зависимости от скорости
         pos.X += velocity.X;
         pos.Y += velocity.Y;
        }
        
        public void UpdateLogic(GameTime gametime, Sprite[] bounds)
        {
              _player.Update(gametime);
            // подгоняем хитбокс по позицию игрока
              this.bounds.X = pos.X - 5;
              this.bounds.Y = pos.Y + 4;
            // collisionss
              foreach (Sprite sprite in bounds) {
             RectangleF intersection = RectangleF.Intersect(sprite.pos, this.bounds);

             if (intersection.Width > 0 && intersection.Height > 0) 
             {
                 if (intersection.Width < intersection.Height) 
                 {
                     if (pos.X < sprite.pos.X)
                         pos.X -= intersection.Width;
                     else
                         pos.X += intersection.Width;
                 }
                 else 
                 {
                     if (pos.Y < sprite.pos.Y)
                         pos.Y -= intersection.Height;
                     else
                         pos.Y += intersection.Height;
                 }
            }
         }

        }

        public void DrawLogic(SpriteBatch _spriteBatch)
        {           
            _spriteBatch.Draw(_player, new Vector2(pos.X, pos.Y), 0f, Vector2.One);
 
        }
    }
}