
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

namespace MyMonoGameGame
{

    // любой спрайт в игре наследуем от этого
    public class Sprite
    {

// текстура
     public Texture2D texture;
// позиция  
     public RectangleF pos;

       public Sprite(Texture2D tex, RectangleF pos)
        {
            this.texture = tex;
            this.pos = pos;
        }   

    }
}