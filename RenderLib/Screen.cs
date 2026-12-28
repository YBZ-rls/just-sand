using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using RenderLib.Interfaces;

namespace RenderLib;

public class Screen : IScreen
{
    public int Height { get; private set; }

    public int Width { get; private set; }

    private RenderTarget2D _renderTarget;

    public Screen(RenderTarget2D renderTarget)
    {
        Height = renderTarget.Height;
        Width = renderTarget.Width;

        _renderTarget = renderTarget;
    }

    public Rectangle CalculateDestinationRectangle()
    {
        bool isVertical = false;

        int currHeight = _renderTarget.GraphicsDevice.Viewport.Height;
        int currWidth = _renderTarget.GraphicsDevice.Viewport.Width;
        float aspectRatio = ((float)Width / (float)Height);

        int x = 0;
        int y = 0;

        float currAspectRatio = (float)currWidth / (float)currHeight;
        if (currAspectRatio < aspectRatio)
            isVertical = true;

        int boxHeight = currHeight;
        int boxWidth = currWidth;

        if (isVertical)
        {
            boxHeight = (int)((float)currWidth / aspectRatio);
            y = (currHeight - boxHeight) / 2;
        }
        else
        {
            boxWidth = (int)((float)currHeight * aspectRatio);
            x = (currWidth - boxWidth) / 2;
        }

        if (boxHeight > currHeight)
            boxHeight = currHeight;
        if (boxWidth > currWidth)
            boxWidth = currWidth;
        if (x < 0)
            x = 0;
        if (y < 0)
            y = 0;

        Rectangle rec = new Rectangle(x, y, boxWidth, boxHeight);
        return rec;
    }

    public void Dispose()
    {
        _renderTarget.Dispose();
    }

    public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
    {
        spritesRenderer.Begin(textureFiltering);
        spritesRenderer.Draw(_renderTarget, this.CalculateDestinationRectangle(), Color.White);
        spritesRenderer.End();
    }

    public void Set()
    {
        // if (_renderTarget.GraphicsDevice.GetRenderTargets() is null)
        _renderTarget.GraphicsDevice.SetRenderTarget(_renderTarget);
    }

    public void UnSet()
    {
        // if ( _renderTarget.GraphicsDevice.GetRenderTargets() is not null)
        _renderTarget.GraphicsDevice.SetRenderTarget(null);
    }
}

