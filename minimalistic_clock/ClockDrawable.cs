using Microsoft.Maui.Graphics;
using System;
using Microsoft.Maui.Dispatching;

namespace Clock
{
    public class ClockDrawable : IDrawable
    {
        private DateTime _currentTime;
        private Action _invalidateCallback;
        private IDispatcherTimer _timer;

        public ClockDrawable(Action invalidateCallback)
        {
            _invalidateCallback = invalidateCallback;
            _timer = Application.Current?.Dispatcher.CreateTimer()!;
            _timer.Interval = TimeSpan.FromMilliseconds(1000);
            _timer.Tick += (s, e) =>
            {
                _currentTime = DateTime.Now;
                _invalidateCallback?.Invoke();
            };
            _timer.Start();
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var centerX = dirtyRect.Center.X;
            var centerY = dirtyRect.Center.Y;
            var radius = Math.Min(dirtyRect.Width, dirtyRect.Height) / 2 * 0.9;

            // Тонкая рамка
            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 1;
            canvas.DrawCircle(centerX, centerY, (float)radius);

            // Центральная точка
            canvas.FillColor = Colors.Black;
            canvas.FillCircle(centerX, centerY, 3);

            // Упрощённые метки
            double tickRadiusInner = radius * 0.92;
            double tickRadiusOuter = radius;

            for (int i = 0; i < 12; i++)
            {
                double angleDeg = i * 30;
                double angleRad = Math.PI * (angleDeg - 90) / 180;

                double x1 = centerX + Math.Cos(angleRad) * tickRadiusInner;
                double y1 = centerY + Math.Sin(angleRad) * tickRadiusInner;

                double x2 = centerX + Math.Cos(angleRad) * tickRadiusOuter;
                double y2 = centerY + Math.Sin(angleRad) * tickRadiusOuter;

                canvas.StrokeColor = Colors.Black;
                canvas.StrokeSize = 2;
                canvas.DrawLine((float)x1, (float)y1, (float)x2, (float)y2);
            }

            var now = _currentTime;

            // Углы стрелок
            double hourAngle = (now.Hour % 12 + now.Minute / 60.0) * 30;
            double minuteAngle = (now.Minute + now.Second / 60.0) * 6;
            double secondAngle = now.Second * 6;

            canvas.StrokeLineCap = LineCap.Round;

            // Рисуем стрелки
            DrawHand(canvas, centerX, centerY, radius * 0.5, hourAngle, Colors.Black, 3);
            DrawHand(canvas, centerX, centerY, radius * 0.75, minuteAngle, Colors.Black, 2);
            DrawHand(canvas, centerX, centerY, radius * 0.85, secondAngle, Colors.Red, 1);
        }

        private void DrawHand(ICanvas canvas, double cx, double cy, double length, double angleDegrees, Color color, float strokeSize)
        {
            double angleRadians = Math.PI * (angleDegrees - 90) / 180;
            var x = cx + Math.Cos(angleRadians) * length;
            var y = cy + Math.Sin(angleRadians) * length;

            canvas.StrokeColor = color;
            canvas.StrokeSize = strokeSize;
            canvas.DrawLine((float)cx, (float)cy, (float)x, (float)y);
        }
    }
}