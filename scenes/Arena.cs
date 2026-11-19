using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using MonoGame.Extended;
using Microsoft.Xna.Framework.Input;

namespace Rog
{
    public class Arena : Screen
    {
        ContentManager Content;
        SpriteBatch _spriteBatch;
        Sprite grass_tile;
        Game game;
        public Arena(Game game, ContentManager Content, SpriteBatch spritebatch)
        {
            this.game = game;
            this.Content = Content;
            this._spriteBatch = spritebatch;
        }

        public override void LoadContent()
        {
            
            grass_tile = new Sprite(Content.Load<Texture2D>("grass_tile"), new RectangleF(0,0,150,75));    
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {   KeyboardState KeyState = Keyboard.GetState();
            if(KeyState.IsKeyDown(Keys.Escape))
                game.Exit();

            if (KeyState.IsKeyDown(Keys.P))
            {
                Map map = new Map();
                map.GenerateMap();
            }
                          
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            int x = 950;
            int y = 200;
            int RowGrassTile = 950;

            for(byte i = 0;i < 6; i++)
            {
                for(byte p = 0;p < 10; p++ ){
                 _spriteBatch.Draw(grass_tile.texture, new Rectangle(x, y, (int) grass_tile.pos.Width, (int) grass_tile.pos.Height) ,Color.White);
                 x += 75;
                 y += 25;
                }
                
                RowGrassTile -= 75;
                x = RowGrassTile;
                y -= 225;
            }

            _spriteBatch.End();
        }
    }
}