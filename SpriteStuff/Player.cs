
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
        // еще одна скорость
        float targetSpeedX;
        float targetSpeedY;
        // скорость (горизонтальная и вертикальная)
        Vector2 velocity = new(0,0);
        public RectangleF pos;
        ContentManager Content;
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
            
        }   
         public void Move()
        {
            // всегда ставим скорость на ноль
           targetSpeedX = 0F;
           targetSpeedY = 0F;

           var KeyBoardState = Keyboard.GetState();
         
          if(KeyBoardState.IsKeyDown(Keys.D)){
        // разгоняем до максимумы (вправо)
           targetSpeedX = maxspeed;
          
          }
          else if(KeyBoardState.IsKeyDown(Keys.A)){
        // разгоняем до максимума (влево)
           targetSpeedX = -maxspeed;
          }

           if(KeyBoardState.IsKeyDown(Keys.S)){
           targetSpeedY = maxspeed;
          }  
           else if(KeyBoardState.IsKeyDown(Keys.W)){ 
           targetSpeedY = -maxspeed;
          } 

        // текущая скорость с помощью интерполяции (нынешняя скорость, макс скорость, шаг интерполяции) интерполяция всегда плавно подгоняет speed к targetspeed
         velocity.X = MathHelper.Lerp(velocity.X, targetSpeedX, 0.1f);
         velocity.Y = MathHelper.Lerp(velocity.Y, targetSpeedY, 0.1f);
        
        //  меняем позици. в зависимости от скорости
         pos.X += velocity.X;
         pos.Y += velocity.Y;
        }
        
        public void UpdateLogic(GameTime gametime, Sprite[] bounds)
        {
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
        
 
        }
    }
}