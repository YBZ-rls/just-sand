using Microsoft.Xna.Framework.Input;
using RenderLib.Interfaces;

namespace RenderLib;

public sealed class CustomKeyboard : ICustomKeyboard
{
    private static CustomKeyboard _keyboard = null;
    private KeyboardState _prevState;
    private KeyboardState _currState;

    public static CustomKeyboard Instance
    {
        get
        {
            if (_keyboard == null)
            {
                _keyboard = new CustomKeyboard();
            }
            return _keyboard;
        }
    }
    private CustomKeyboard()
    {
        _prevState = Keyboard.GetState();
        _currState = Keyboard.GetState();
    }
    public bool IsKeyClicked(Keys key)
    {
        return _prevState.IsKeyDown(key) && _currState.IsKeyUp(key);
    }

    public bool IsKeyDown(Keys key)
    {
        return _currState.IsKeyDown(key);
    }

    public void Update()
    {
        _prevState = _currState;
        _currState = Keyboard.GetState();
    }
}
