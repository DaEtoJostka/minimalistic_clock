using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using Microsoft.Maui.Dispatching; // для MainThread
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Clock
{
    public partial class MainPage : ContentPage
    {
        private ClockDrawable _clockDrawable;

        public MainPage()
        {
            InitializeComponent();

            _clockDrawable = new ClockDrawable(() =>
            {
                // Вызов перерисовки GraphicsView
                Dispatcher.Dispatch(() =>
                {
                    ClockView.Invalidate(); 
                });
            });

            ClockView.Drawable = _clockDrawable;
        }
    }
}