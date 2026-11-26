using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Screens;
using MonoGame.Extended.ViewportAdapters;

namespace Rog;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private ScalingViewportAdapter _viewPortadapter;
    private int _virtualHeight = 500;
    private int _virtualWidth = 800;
    OrthographicCamera _camera;
    ScreenManager _screenManager;
    
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        //получение экрана
        _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
        _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
        //фуллскрин
        _graphics.HardwareModeSwitch = false;
        _graphics.IsFullScreen = true;
        _graphics.ApplyChanges();

        //виртуальный экран
        _viewPortadapter = new ScalingViewportAdapter(GraphicsDevice, _virtualWidth, _virtualHeight);
        //камера
        _camera = new OrthographicCamera(_viewPortadapter);
        //мэнэджмент сцен
        _screenManager = new ScreenManager();
        Components.Add(_screenManager);

        Global.InitSpriteBatch(GraphicsDevice);
        Global.InitContent(Content);
        Global.initCamera(_camera);
        Global.InitStartMapDrawCoor(950, 200);
        Global.InitDict();
        
    }

    protected override void Initialize()
    {
        // высвечиваем меню
        base.Initialize();
        _screenManager.ShowScreen(new Arena(this));
    }

    protected override void LoadContent()
    {
        
    }

    protected override void Update(GameTime gameTime)
    {  
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.AliceBlue);
       
    
        Global._spriteBatch.Begin(transformMatrix: Global._camera.GetViewMatrix());
        
        
        Global._spriteBatch.End();

        base.Draw(gameTime);
    }
}
