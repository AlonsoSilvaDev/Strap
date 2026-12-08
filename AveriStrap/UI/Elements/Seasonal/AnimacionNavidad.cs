// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System.Diagnostics;

namespace AveriStrap.UI.Elements.Seasonal
{
    /// <summary>Control que se redibuja solo mientras su ventana está a la vista.</summary>
    internal abstract class AnimacionNavidad : Control
    {
        private readonly DispatcherTimer _reloj = new() { Interval = TimeSpan.FromMilliseconds(33) };
        private readonly Stopwatch _tiempo = Stopwatch.StartNew();
        private double _anterior;

        /// <summary>Con «Desactivar animaciones» los adornos se quedan quietos.</summary>
        private static bool Quieto => App.Settings.Prop.DisableAnimations;

        protected double Segundos => Quieto ? 0 : _tiempo.Elapsed.TotalSeconds;

        protected AnimacionNavidad()
        {
            _reloj.Tick += (_, _) =>
            {
                double ahora = Segundos;
                double paso = Math.Min(ahora - _anterior, 0.1);
                _anterior = ahora;

                if (TopLevel.GetTopLevel(this) is Window { IsVisible: true, WindowState: not Avalonia.Controls.WindowState.Minimized })
                {
                    // quieto solo se redibuja de vez en cuando, para el progreso de carga y los clics
                    _reloj.Interval = TimeSpan.FromMilliseconds(Quieto ? 500 : 33);

                    if (!Quieto)
                        Avanzar(paso);

                    InvalidateVisual();
                }
            };
        }

        protected virtual void Avanzar(double paso) { }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            _reloj.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            _reloj.Stop();
        }

        protected static SolidColorBrush Color(string hex) => new(Avalonia.Media.Color.Parse(hex));
    }
}
