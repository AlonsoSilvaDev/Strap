// SPDX-FileCopyrightText: 2026 Froststrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AveriStrap.UI.Elements.Seasonal;
using AveriStrap.UI.ViewModels.Dialogs;
using AveriStrap.Utility;
using System.Security.Cryptography;

namespace AveriStrap.UI.Elements.Dialogs
{
    /// <summary>
    /// Interaction logic for LaunchMenuDialog.axaml
    /// </summary>
    internal sealed partial class LaunchMenuDialog : Base.AvaloniaWindow
    {
        public NextAction CloseAction = NextAction.Terminate;

        public LaunchMenuDialog()
        {
            InitializeComponent();
            Classes.Set("animado", !App.Settings.Prop.DisableAnimations);

            var viewModel = new LaunchMenuViewModel();

            viewModel.CloseWindowRequest += (_, closeAction) =>
            {
                CloseAction = closeAction;
                Close();
            };

            DataContext = viewModel;

            int randomNumber = RandomNumberGenerator.GetInt32(0, 10000);
            if (randomNumber == 1)
            {
                LaunchTitle.Text = "Cartistrap";
            }

            if (Navidad.Activa)
                Decorar();
        }

        // los adornos van en los huecos libres: la ventana mide lo mismo que sin ellos
        private void Decorar()
        {
            LogoImage.Source = Navidad.Logo();

            var capa = new CapaNavidad { Posadero = LaunchButton, AlturaMaxima = 7 };
            AddOverlay(capa);

            var arbol = Navidad.Arbol(52);
            arbol.HorizontalAlignment = HorizontalAlignment.Right;
            arbol.VerticalAlignment = VerticalAlignment.Top;
            arbol.Margin = new Thickness(0, 42, 14, 0);
            AddOverlay(arbol);

            if (Eventos.CuentaAtras(DateTime.Now) is { } texto)
            {
                AddOverlay(new TextBlock
                {
                    Text = texto,
                    FontSize = 12,
                    FontWeight = Avalonia.Media.FontWeight.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Margin = new Thickness(0, 0, 0, 9),
                    IsHitTestVisible = false
                });
            }

            Navidad.ActivarSacudida(this, capa);
        }
    }
}
