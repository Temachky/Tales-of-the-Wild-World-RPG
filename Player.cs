
using System;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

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
     public Texture2D texture;
     public RectangleF pos;

       public Player(Texture2D tex, RectangleF pos)
        {
            this.texture = tex;
            this.pos = pos;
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
    }
}