// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#pragma warning disable CA5394 // los copos no necesitan azar criptográfico

namespace AveriStrap.UI.Elements.Seasonal
{
    /// <summary>Nieve, guirnalda y trineo. No recibe clics.</summary>
    internal sealed class CapaNavidad : AnimacionNavidad
    {
        private sealed class Copo
        {
            public double X, Y, Radio, Velocidad, Fase, EmpujeX, EmpujeY;
        }

        private const double AnchoTramo = 6;

        private static readonly IBrush Nieve = Color("#E6FFFFFF");
        private static readonly IBrush[] Luces = [Color("#FF5A5F"), Color("#FFC94D"), Color("#4DD488"), Color("#5AB8FF")];
        private static readonly IBrush[] Halos = [Color("#40FF5A5F"), Color("#40FFC94D"), Color("#404DD488"), Color("#405AB8FF")];
        private static readonly Pen Cable = new(Color("#2F6B4A"), 1.5);

        private readonly Random _azar = new();
        private readonly List<Copo> _copos = [];
        private double[] _suelo = [];

        public bool ConTrineo { get; init; }

        /// <summary>Cantidad de copos respecto a lo normal.</summary>
        public double Densidad { get; init; } = 1;

        /// <summary>Tope de la nieve acumulada.</summary>
        public double AlturaMaxima { get; init; } = 16;

        /// <summary>Control sobre el que se posa un montoncito de nieve.</summary>
        public Control? Posadero { get; init; }

        public CapaNavidad() => IsHitTestVisible = false;

        public void Sacudir()
        {
            foreach (var copo in _copos)
            {
                copo.EmpujeX = (_azar.NextDouble() - 0.5) * 520;
                copo.EmpujeY = -_azar.NextDouble() * 320;
            }

            // la nieve acumulada también sale volando
            for (int i = 0; i < _suelo.Length; i++)
            {
                if (_suelo[i] > 2 && i % 2 == 0)
                {
                    var copo = Nuevo(i * AnchoTramo, Bounds.Height - _suelo[i]);
                    copo.EmpujeX = (_azar.NextDouble() - 0.5) * 420;
                    copo.EmpujeY = -80 - _azar.NextDouble() * 300;
                    _copos.Add(copo);
                }

                _suelo[i] = 0;
            }
        }

        private Copo Nuevo(double x, double y) => new()
        {
            X = x,
            Y = y,
            Radio = 1 + _azar.NextDouble() * 2.2,
            Velocidad = 18 + _azar.NextDouble() * 30,
            Fase = _azar.NextDouble() * Math.Tau
        };

        protected override void Avanzar(double paso)
        {
            double ancho = Bounds.Width, alto = Bounds.Height;

            if (ancho <= 0 || alto <= 0)
                return;

            int tramos = (int)(ancho / AnchoTramo) + 2;

            if (_suelo.Length != tramos)
                _suelo = new double[tramos];

            int deseados = (int)(Math.Clamp(ancho * alto / 5000, 25, 110) * Densidad);

            while (_copos.Count < deseados)
                _copos.Add(Nuevo(_azar.NextDouble() * ancho, _azar.NextDouble() * alto));

            double freno = Math.Pow(0.15, paso);

            for (int i = _copos.Count - 1; i >= 0; i--)
            {
                var copo = _copos[i];

                copo.X += (Math.Sin(Segundos + copo.Fase) * 12 + copo.EmpujeX) * paso;
                copo.Y += (copo.Velocidad + copo.EmpujeY) * paso;
                copo.EmpujeX *= freno;
                copo.EmpujeY *= freno;
                copo.X = (copo.X + ancho) % ancho;

                int tramo = Math.Clamp((int)(copo.X / AnchoTramo), 0, tramos - 1);

                if (copo.Y < alto - _suelo[tramo])
                    continue;

                for (int j = Math.Max(0, tramo - 2); j <= Math.Min(tramos - 1, tramo + 2); j++)
                    _suelo[j] = Math.Min(AlturaMaxima, _suelo[j] + copo.Radio * (j == tramo ? 0.5 : 0.25));

                if (_copos.Count > deseados)
                {
                    _copos.RemoveAt(i);
                }
                else
                {
                    copo.Y = -5;
                    copo.X = _azar.NextDouble() * ancho;
                }
            }
        }

        public override void Render(DrawingContext context)
        {
            if (App.Settings.Prop.DisableAnimations)
            {
                // sin nieve ni trineo: solo las luces y el montoncito, quietos
                DibujarPosadero(context);
                DibujarGuirnalda(context);
                return;
            }

            foreach (var copo in _copos)
                context.DrawEllipse(Nieve, null, new Point(copo.X, copo.Y), copo.Radio, copo.Radio);

            DibujarSuelo(context);
            DibujarPosadero(context);
            DibujarGuirnalda(context);

            if (ConTrineo)
                DibujarTrineo(context);
        }

        private void DibujarSuelo(DrawingContext context)
        {
            if (_suelo.Length == 0)
                return;

            var forma = new StreamGeometry();

            using (var g = forma.Open())
            {
                g.BeginFigure(new Point(0, Bounds.Height), true);

                for (int i = 0; i < _suelo.Length; i++)
                    g.LineTo(new Point(i * AnchoTramo, Bounds.Height - _suelo[i]));

                g.LineTo(new Point(Bounds.Width, Bounds.Height));
                g.EndFigure(true);
            }

            context.DrawGeometry(Nieve, null, forma);
        }

        private void DibujarPosadero(DrawingContext context)
        {
            if (Posadero is null || Posadero.TranslatePoint(default, this) is not { } esquina)
                return;

            // deja libres las puntas redondeadas del botón
            for (double x = 24; x < Posadero.Bounds.Width - 24; x += 9)
            {
                double alto = 2.5 + Math.Abs(Math.Sin(x * 0.13)) * 2.5;
                context.DrawEllipse(Nieve, null, new Point(esquina.X + x, esquina.Y), 7, alto);
            }
        }

        private void DibujarGuirnalda(DrawingContext context)
        {
            const double vano = 90;
            double vaiven = Math.Sin(Segundos * 1.6) * 2.5;
            int bombilla = 0;

            for (double inicio = 0; inicio < Bounds.Width; inicio += vano)
            {
                var a = new Point(inicio, 1);
                var b = new Point(inicio + vano, 1);
                var control = new Point(inicio + vano / 2 + vaiven * 2, 20 + vaiven);

                var cable = new StreamGeometry();

                using (var g = cable.Open())
                {
                    g.BeginFigure(a, false);
                    g.QuadraticBezierTo(control, b);
                    g.EndFigure(false);
                }

                context.DrawGeometry(null, Cable, cable);

                for (double t = 0.2; t < 0.9; t += 0.3)
                {
                    double u = 1 - t;
                    var p = new Point(
                        u * u * a.X + 2 * u * t * control.X + t * t * b.X,
                        u * u * a.Y + 2 * u * t * control.Y + t * t * b.Y + 4);

                    int color = bombilla % Luces.Length;
                    double brillo = (Math.Sin(Segundos * 3 + bombilla * 1.7) + 1) / 2;

                    context.DrawEllipse(Halos[color], null, p, 4 + brillo * 4, 4 + brillo * 4);
                    context.DrawEllipse(Luces[color], null, p, 2.6, 3.6);
                    bombilla++;
                }
            }
        }

        private void DibujarTrineo(DrawingContext context)
        {
            const double cada = 14, dura = 5;
            double t = (Segundos - 2 + cada) % cada;

            if (Segundos < 2 || t > dura)
                return;

            double x = -120 + (Bounds.Width + 240) * (t / dura);
            double y = 48 + Math.Sin(Segundos * 3) * 5;

            var rojo = Color("#D62839");
            var reno = Color("#B07B4F");
            var oro = new Pen(Color("#FFC94D"), 1.5);

            context.DrawRectangle(rojo, null, new Rect(x, y, 28, 12), 5, 5);
            context.DrawEllipse(rojo, null, new Point(x + 12, y - 5), 6, 7);
            context.DrawEllipse(Color("#F2C9A5"), null, new Point(x + 13, y - 13), 4, 4);
            context.DrawEllipse(rojo, null, new Point(x + 12, y - 17), 4, 3);
            context.DrawEllipse(Brushes.White, null, new Point(x + 8, y - 18), 2, 2);
            context.DrawLine(oro, new Point(x - 4, y + 16), new Point(x + 32, y + 16));
            context.DrawLine(oro, new Point(x + 28, y + 5), new Point(x + 72, y + 2));

            foreach (double dx in new[] { 48.0, 76.0 })
            {
                double salto = Math.Sin(Segundos * 9 + dx) * 2;
                context.DrawEllipse(reno, null, new Point(x + dx, y + 3 + salto), 9, 5);
                context.DrawEllipse(reno, null, new Point(x + dx + 10, y - 3 + salto), 4, 3.5);
                context.DrawLine(new Pen(reno, 1.5), new Point(x + dx - 5, y + 6 + salto), new Point(x + dx - 9, y + 13));
                context.DrawLine(new Pen(reno, 1.5), new Point(x + dx + 5, y + 6 + salto), new Point(x + dx + 9, y + 13));
                context.DrawLine(oro, new Point(x + dx + 10, y - 6 + salto), new Point(x + dx + 13, y - 12 + salto));
            }

            context.DrawEllipse(rojo, null, new Point(x + 90, y - 3 + Math.Sin(Segundos * 9 + 76) * 2), 2, 2);
        }
    }
}
