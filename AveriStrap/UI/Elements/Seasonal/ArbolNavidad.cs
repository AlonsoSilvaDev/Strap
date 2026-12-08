// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using AveriStrap.UI.ViewModels.Bootstrapper;

namespace AveriStrap.UI.Elements.Seasonal
{
    /// <summary>Árbol que se mece. Con un clic cambian las luces; al cargar se enciende con el progreso.</summary>
    internal sealed class ArbolNavidad : AnimacionNavidad
    {
        private static readonly string[][] Paletas =
        [
            ["#FF5A5F", "#FFC94D", "#5AB8FF"],
            ["#FFD97A", "#FFF1C1", "#FFB347"],
            ["#B98CFF", "#FF7AC8", "#7AE7FF"],
            ["#FFFFFF", "#9FD8FF", "#D6F0FF"]
        ];

        private int _paleta;

        public ArbolNavidad()
        {
            Width = 60;
            Height = 78;
            Cursor = new Cursor(StandardCursorType.Hand);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            _paleta = (_paleta + 1) % Paletas.Length;
            e.Handled = true;
        }

        /// <summary>De 0 a 1 en las pantallas de carga; 1 en el resto.</summary>
        private double Progreso() => DataContext switch
        {
            BootstrapperDialogViewModel { ProgressIndeterminate: false, ProgressMaximum: > 0 } carga
                => Math.Clamp((double)carga.ProgressValue / carga.ProgressMaximum, 0, 1),
            BootstrapperDialogViewModel => 0.15,
            _ => 1
        };

        public override void Render(DrawingContext context)
        {
            context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));

            double s = Math.Min(Bounds.Width / 60, Bounds.Height / 78);
            using var escala = context.PushTransform(Matrix.CreateScale(s, s));

            context.FillRectangle(Color("#8A5A3B"), new Rect(26, 66, 8, 10));

            var verdes = new[] { Color("#1F7A4D"), Color("#258C58"), Color("#2C9E63") };

            // de abajo arriba; cuanto más alto el piso, más se mece
            (double Punta, double Base, double Medio)[] pisos = [(36, 68, 28), (23, 52, 22), (10, 36, 16)];
            double[] vaivenes = new double[pisos.Length];

            for (int i = 0; i < pisos.Length; i++)
            {
                var (punta, base_, medio) = pisos[i];
                vaivenes[i] = Math.Sin(Segundos * 1.8) * (0.6 + i * 0.7);

                var forma = new StreamGeometry();

                using (var g = forma.Open())
                {
                    g.BeginFigure(new Point(30 + vaivenes[i], punta), true);
                    g.LineTo(new Point(30 + medio, base_));
                    g.LineTo(new Point(30 - medio, base_));
                    g.EndFigure(true);
                }

                context.DrawGeometry(verdes[i], null, forma);
            }

            // ordenadas de abajo arriba para que se enciendan en ese orden
            (double X, double Y, int Piso)[] luces =
            [
                (14, 64, 0), (30, 61, 0), (46, 64, 0), (21, 55, 0), (39, 53, 0),
                (17, 48, 1), (30, 45, 1), (42, 48, 1), (25, 38, 1),
                (35, 33, 2), (22, 31, 2), (30, 24, 2)
            ];

            double progreso = Progreso();
            int encendidas = (int)Math.Ceiling(progreso * luces.Length);
            var colores = Paletas[_paleta];

            for (int i = 0; i < luces.Length; i++)
            {
                var (x, y, piso) = luces[i];
                var centro = new Point(x + vaivenes[piso] / 2, y);

                if (i >= encendidas)
                {
                    context.DrawEllipse(Color("#5A6B63"), null, centro, 2, 2);
                    continue;
                }

                int color = (i + (int)(Segundos * 1.5)) % colores.Length;
                double brillo = (Math.Sin(Segundos * 4 + i * 2.1) + 1) / 2;

                using (context.PushOpacity(0.3))
                    context.DrawEllipse(Color(colores[color]), null, centro, 3 + brillo * 3, 3 + brillo * 3);

                context.DrawEllipse(Color(colores[color]), null, centro, 2.2, 2.2);
            }

            DibujarEstrella(context, new Point(30 + vaivenes[2], 9), progreso >= 1);
        }

        private void DibujarEstrella(DrawingContext context, Point centro, bool brilla)
        {
            var forma = new StreamGeometry();

            using (var g = forma.Open())
            {
                for (int i = 0; i < 10; i++)
                {
                    double angulo = -Math.PI / 2 + i * Math.PI / 5;
                    double radio = i % 2 == 0 ? 8 : 3.5;
                    var punto = new Point(centro.X + Math.Cos(angulo) * radio, centro.Y + Math.Sin(angulo) * radio);

                    if (i == 0)
                        g.BeginFigure(punto, true);
                    else
                        g.LineTo(punto);
                }

                g.EndFigure(true);
            }

            if (brilla)
            {
                double pulso = 9 + (Math.Sin(Segundos * 3) + 1) * 2;
                context.DrawEllipse(Color("#40FFD54A"), null, centro, pulso, pulso);
            }

            context.DrawGeometry(Color(brilla ? "#FFD54A" : "#8C8466"), null, forma);
        }
    }
}
