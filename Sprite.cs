
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyMonoGameGame
{
    public class Sprite
    {

     public Texture2D texture;
     public Rectangle pos;

       public Sprite(Texture2D tex, Rectangle pos)
        {
            this.texture = tex;
            this.pos = pos;
        }   

    }
}