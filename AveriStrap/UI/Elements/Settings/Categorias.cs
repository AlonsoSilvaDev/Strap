// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using FluentAvalonia.UI.Controls;
using LucideAvalonia;
using LucideAvalonia.Enum;

namespace AveriStrap.UI.Elements.Settings;

/// <summary>Orden, nombres y colores de las páginas de Configuración.</summary>
internal static class Categorias
{
    internal sealed record Pagina(string Tag, string Categoria, string Nombre, string Detalle, string Color, LucideIconNames Icono);

    private const string Jugar = "#6EE7A8", Personalizar = "#F9A8D4", Roblox = "#7DD3FC", Propio = "#C3A6FF";

    private static readonly Pagina[] Paginas =
    [
        new("quickplay", "Jugar", "Juego rápido", "Entra directo a un juego", Jugar, LucideIconNames.Gamepad2),
        new("regionselector", "Jugar", "Región", "Elige tu servidor", Jugar, LucideIconNames.Globe),
        new("shortcuts", "Jugar", "Atajos", "Accesos directos", Jugar, LucideIconNames.Link2),
        new("appearance", "Personalizar", "Aspecto", "Colores, fondo y pantalla de carga", Personalizar, LucideIconNames.Palette),
        new("mods", "Personalizar", "Mods", "Cursor, sonidos y fuente", Personalizar, LucideIconNames.BookOpen),
        new("globalsettings", "Roblox", "Gráficos y control", "FPS, calidad y sensibilidad", Roblox, LucideIconNames.PenLine),
        new("fastflags", "Roblox", "FastFlags", "Opciones avanzadas de Roblox", Roblox, LucideIconNames.Flag),
        new("linuxsettings", "Roblox", "Linux", "Ajustes del cliente", Roblox, LucideIconNames.Settings),
        new("bootstrapper", "AveriStrap", "Al abrir Roblox", "Qué pasa al lanzar el juego", Propio, LucideIconNames.Play),
        new("integrations", "AveriStrap", "Discord y extras", "Estado en Discord e integraciones", Propio, LucideIconNames.Plus),
        new("channels", "AveriStrap", "Actualizaciones", "Versiones y canales", Propio, LucideIconNames.HardDriveUpload),
    ];

    public static string? Nombre(string tag) => Array.Find(Paginas, p => p.Tag == tag)?.Nombre;

    private static Border Ficha(Pagina pagina, double lado)
    {
        var icono = new Lucide
        {
            Icon = pagina.Icono,
            Width = lado * 0.6,
            Height = lado * 0.6,
            StrokeBrush = new SolidColorBrush(Color.Parse("#130D20")),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        var ficha = new Border
        {
            Width = lado,
            Height = lado,
            CornerRadius = new CornerRadius(lado * 0.3),
            Background = new SolidColorBrush(Color.Parse(pagina.Color)),
            Child = icono
        };

        ficha.Classes.Add("ficha");
        return ficha;
    }

    /// <summary>Reordena el menú lateral en grupos con título e iconos de color.</summary>
    public static void Aplicar(FANavigationView menu)
    {
        var actuales = menu.MenuItems.OfType<FANavigationViewItem>().ToDictionary(i => (string)i.Tag!);
        menu.MenuItems.Clear();

        string? categoria = null;

        foreach (var pagina in Paginas)
        {
            if (!actuales.TryGetValue(pagina.Tag, out var elemento))
                continue;

            if (categoria != pagina.Categoria && elemento.IsVisible)
            {
                categoria = pagina.Categoria;
                menu.MenuItems.Add(new FANavigationViewItemHeader
                {
                    Content = categoria,
                    Foreground = new SolidColorBrush(Color.Parse(pagina.Color))
                });
            }

            elemento.Content = pagina.Nombre;
            elemento.Icon = Ficha(pagina, 26);
            // el menú deja un hueco de 18 px para el icono: se agranda para las fichas
            elemento.Loaded += (_, _) =>
            {
                foreach (var hueco in elemento.GetVisualDescendants().OfType<Viewbox>())
                    hueco.Width = hueco.Height = 28;
            };

            menu.MenuItems.Add(elemento);
        }
    }

    /// <summary>Cabecera translúcida con el icono grande de la página; null si no tiene.</summary>
    public static Control? Cabecera(string tag)
    {
        if (Array.Find(Paginas, p => p.Tag == tag) is not { } pagina)
            return null;

        var textos = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        textos.Children.Add(new TextBlock { Text = pagina.Nombre, FontSize = 18, FontWeight = FontWeight.SemiBold });
        textos.Children.Add(new TextBlock { Text = pagina.Detalle, FontSize = 12, Opacity = 0.7 });

        var fila = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14 };
        fila.Children.Add(Ficha(pagina, 42));
        fila.Children.Add(textos);

        var color = Color.Parse(pagina.Color);
        var cabecera = new Border
        {
            Margin = new Thickness(14, 10, 14, 0),
            Padding = new Thickness(12, 9),
            CornerRadius = new CornerRadius(14),
            Background = new SolidColorBrush(color, 0.1),
            BorderBrush = new SolidColorBrush(color, 0.35),
            BorderThickness = new Thickness(1),
            Child = fila
        };

        cabecera.Classes.Add("cabecera");
        return cabecera;
    }
}
