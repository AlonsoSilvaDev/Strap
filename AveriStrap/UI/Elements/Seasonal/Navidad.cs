// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AveriStrap.Utility;

namespace AveriStrap.UI.Elements.Seasonal
{
    internal static class Navidad
    {
        private static readonly Lazy<bool> EnFecha = new(() =>
        {
            using var flujo = typeof(Navidad).Assembly.GetManifestResourceStream("eventos.json");

            if (flujo is null)
                return false;

            using var lector = new StreamReader(flujo);
            return Eventos.Activo(lector.ReadToEnd(), "navidad", DateTime.Now);
        });

        public static bool Activa => App.Settings.Prop.SeasonalDecorations && EnFecha.Value;

        public static Bitmap Logo() =>
            new(AssetLoader.Open(new Uri("avares://AveriStrap/Resources/IconAveriStrapNavidad.png")));

        public static ArbolNavidad Arbol(double ancho = 60) => new()
        {
            Width = ancho,
            Height = ancho * 1.3,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(6, 0, 0, 6)
        };

        /// <summary>Los copos salen volando al sacudir la ventana.</summary>
        public static void ActivarSacudida(Window ventana, CapaNavidad capa)
        {
            var detector = new DetectorSacudida();

            ventana.PositionChanged += (_, e) =>
            {
                if (detector.Mover(e.Point.X, Environment.TickCount64))
                    capa.Sacudir();
            };
        }
    }
}
