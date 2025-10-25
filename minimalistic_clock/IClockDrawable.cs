using System.Drawing;

namespace Clock
{
    public interface IClockDrawable
    {
        void Draw(ICanvas canvas, RectangleF dirtyRect);
        void Draw(ICanvas canvas, RectF dirtyRect);
    }
}