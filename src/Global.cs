using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Rog
{
    static class Global
    {
        static public Vector2 startMapDrawCoor;
        static public OrthographicCamera _camera;
        static public List<Map> maps = new List<Map>();
        static public SpriteBatch _spriteBatch;
        static public ContentManager Content;
        static public Dictionary<int, string> DigitToNameTile;
        static public SpriteFont font;
        public enum DamageTypes
        {
            MELLE,
            ARCHER,
            MUSIC,
            MAGIC   
        };
        public static void InitSpriteBatch(GraphicsDevice graphicks)
        {
            _spriteBatch = new SpriteBatch(graphicks);
        }
        public static void InitContent(ContentManager Conten)
        {
            Content = Conten;
        }
        public static void initCamera(OrthographicCamera camera)
        {
            _camera = camera;
            _camera.Zoom = 0.25F;
            _camera.MinimumZoom = 0.1f;
            _camera.MaximumZoom = 10F;
        }
        public static void InitStartMapDrawCoor(int x, int y)
        {
            startMapDrawCoor = new Vector2(x, y);
        }
        public static void InitDict()
        {
            DigitToNameTile = new Dictionary<int, string>();
            DigitToNameTile.Add(0, "grass_tile");
            DigitToNameTile.Add(1, "stone_tile");
            DigitToNameTile.Add(2, "path_tile");
        }
        public static void InitFont()
        {
            font = Global.Content.Load<SpriteFont>("Fonts/rpgFont");
        }
    }
}