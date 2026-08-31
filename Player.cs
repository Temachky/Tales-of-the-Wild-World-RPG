
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyMonoGameGame
{
    public class Player
    {

     public Texture2D texture;
     public Rectangle pos;

       public Player(Texture2D tex, Rectangle pos)
        {
            this.texture = tex;
            this.pos = pos;
        }   

        public void Move()
        {
          if(Keyboard.GetState().IsKeyDown(Keys.D))
          pos.X += 3;     
          if(Keyboard.GetState().IsKeyDown(Keys.A))
          pos.X -= 3;
          if(Keyboard.GetState().IsKeyDown(Keys.S))
          pos.Y += 3;
          if(Keyboard.GetState().IsKeyDown(Keys.W))
          pos.Y -= 3;
      
        }
    }
}