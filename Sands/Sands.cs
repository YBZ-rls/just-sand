using GeoLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RenderLib;
using RenderLib.Interfaces;
using SandsSimulation;
using SandsSimulation.Interfaces;
using System;
using System.Threading.Tasks;

namespace Sands
{
    public class Sands : Game
    {
        private GraphicsDeviceManager _graphics;

        private SpriteBatch _spriteBatch;
        private ISurface _surface;
        private IShapesRenderer _shapesRenderer;
        private ISpritesRenderer _spritesRenderer;
        private IScreen _screen;
        private ICustomKeyboard _keyboard;
        private ICustomMouse _mouse;
        private int _defaultWindowWidth = 640;
        private int _defaultWindowHeight = 480;

        public Sands()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.AllowAltF4 = false;
            Window.AllowUserResizing = true;
        }

        protected override void Initialize()
        {
            base.Initialize();
            _graphics.PreferredBackBufferWidth = _defaultWindowWidth;
            _graphics.PreferredBackBufferHeight = _defaultWindowHeight;
            _keyboard = CustomKeyboard.Instance;
            _mouse = CustomMouse.Instance;
            _surface = SandsSimulationFactory.CreateSurface(_defaultWindowWidth, _defaultWindowHeight);
            _graphics.ApplyChanges();

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _screen = new Screen(new RenderTarget2D(GraphicsDevice, _defaultWindowWidth, _defaultWindowHeight));
            _shapesRenderer = new ShapesRenderer(GraphicsDevice);
            _spritesRenderer = new SpritesRenderer(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            _mouse.Update();
            _keyboard.Update();
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || _keyboard.IsKeyClicked(Keys.Escape))
                Exit();
            try
            {
                float mouseX = _mouse.GetScreenPosition(_screen).Value.X;
                float mouseY = _mouse.GetScreenPosition(_screen).Value.Y;
                if (mouseX >= 0 && mouseX <= _defaultWindowWidth && mouseY >= 0 && mouseY <= _defaultWindowHeight)
                {
                    if (_mouse.IsLeftButtonDown())
                    {
                        _surface.AddGrain(ShapesFactory.CreateGrain(mouseX, mouseY));
                        _surface.AddGrain(ShapesFactory.CreateGrain(mouseX-1, mouseY));
                        _surface.AddGrain(ShapesFactory.CreateGrain(mouseX+1, mouseY));
                        _surface.AddGrain(ShapesFactory.CreateGrain(mouseX, mouseY-1));
                        _surface.AddGrain(ShapesFactory.CreateGrain(mouseX, mouseY+1));
                    }
                    if (_mouse.IsRightButtonClicked())
                        _surface.Clear();
                }
                
            } catch (ArgumentException)
            {

            }
            _surface.Update();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            _screen.Set();
            GraphicsDevice.Clear(Color.White);
            _shapesRenderer.Begin();
            for (int t = 0; t < _surface.Grains.Count; t++)
            {
                
                _shapesRenderer.DrawShape(_surface.Grains[t]);
                
            }
            _shapesRenderer.End();
            _shapesRenderer.End();
            _screen.UnSet();
            _screen.Present(_spritesRenderer);
            base.Draw(gameTime);
        }
    }
}
