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
            _camera.Zoom = 0.5F;
            _camera.MinimumZoom = 0.5F;
            _camera.MaximumZoom = 1.5F;
        }
        public static void InitStartMapDrawCoor(int x, int y)
        {
            startMapDrawCoor = new Vector2(x, y);
        }
    }
}