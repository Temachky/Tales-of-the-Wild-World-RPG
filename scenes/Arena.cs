using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using MonoGame.Extended;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Collisions;

namespace Rog
{
    public class Arena : Screen
    {
        ContentManager Content;
        Sprite stone;
        Game game;
        public Arena(Game game, ContentManager Content)
        {
            this.Content = Content;
        }

        public override void LoadContent()
        {
            stone = new Sprite(Content.Load<Texture2D>("stone"), new RectangleF());    
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            if(Keyboard.GetState().IsKeyDown(Keys.Escape))
               game.Exit();
        }

        public override void Draw(GameTime gameTime)
        {
        
        }
    }
}