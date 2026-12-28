using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using RenderLib.Interfaces;

namespace RenderLib;

public sealed class CustomMouse : ICustomMouse
{
    private static CustomMouse _mouse = null;
    private MouseState _prevState;
    private MouseState _currState;

    public static CustomMouse Instance
    {
        get
        {
            if (_mouse == null)
            {
                _mouse = new CustomMouse();
            }
            return _mouse;
        }
    }

    private CustomMouse()
    {
        _prevState = Mouse.GetState();
        _currState = Mouse.GetState();
    }

    public Point WindowPosition
    {
        get { return _currState.Position; }
    }

    public Vector2? GetScreenPosition(IScreen screen)
    {
        Rectangle rect = screen.CalculateDestinationRectangle();
        float screenWidth = screen.Width;
        float screenHeight = screen.Height;
        float scaledScreenWidth = rect.Width;
        float scaledScreenHeight = rect.Height;
        float screenCoordX = WindowPosition.X;
        float screenCoordY = WindowPosition.Y;

        if (rect.X > 0)
            screenCoordX = (screenCoordX - (float)rect.X);
        else if (rect.Y > 0)
            screenCoordY = (screenCoordY - (float)rect.Y);

        int x = (int)(screenWidth * (screenCoordX / scaledScreenWidth));
        int y = (int)(screenHeight * (screenCoordY / scaledScreenHeight));

        return new Vector2(x, y);
    }

    public bool IsLeftButtonClicked()
    {
        return (int)_prevState.LeftButton == 1 && (int)_currState.LeftButton == 0;
    }

    public bool IsLeftButtonDown()
    {
        return (int)_currState.LeftButton == 1;
    }

    public bool IsLeftButtonUp()
    {
        return (int)_currState.LeftButton == 0;
    }

    public bool IsMiddleButtonClicked()
    {
        return (int)_prevState.MiddleButton == 1 && (int)_currState.MiddleButton == 0;
    }

    public bool IsMiddleButtonDown()
    {
        return (int)_currState.MiddleButton == 1;
    }

    public bool IsRightButtonClicked()
    {
        return (int)_prevState.RightButton == 1 && (int)_currState.RightButton == 0;
    }

    public bool IsRightButtonDown()
    {
        return (int)_currState.RightButton == 1;
    }

    public void Update()
    {
        _prevState = _currState;
        _currState = Mouse.GetState();
    }
}
