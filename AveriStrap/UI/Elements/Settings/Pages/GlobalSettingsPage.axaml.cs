// SPDX-FileCopyrightText: 2026 Froststrap
//
// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using AveriStrap.UI.ViewModels.Settings;
using AveriStrap.Utility;
using Avalonia.Interactivity;

namespace AveriStrap.UI.Elements.Settings.Pages
{
    internal sealed class GlobalSettingsDialogService(MainWindowViewModel mainVm) : IDialogServiceGlobal
    {
        private readonly MainWindowViewModel _mainVm = mainVm ?? throw new ArgumentNullException(nameof(mainVm));

        public Task OpenGlobalSettingsEditorAsync()
        {
            _mainVm.NavigateToGlobalSettingsEditorCommand.Execute(null);
            return Task.CompletedTask;
        }
    }

    internal sealed partial class GlobalSettingsPage : UserControl
    {
        public GlobalSettingsPage()
        {
            InitializeComponent();

            AttachedToVisualTree += (_, _) => { if (!MainWindow.IsStagingPages) App.AveriRPC?.SetPage("Global Settings"); };
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);

            InitializeFreshViewModel();
        }

        private void AplicarModo(object? sender, RoutedEventArgs e)
        {
            var modo = (sender as Control)?.Tag switch
            {
                "fps" => ModoRendimiento.MaximoFps,
                "calidad" => ModoRendimiento.Mejor,
                _ => ModoRendimiento.Equilibrado
            };

            App.Settings.Prop.UseFastFlagManager = true;

            foreach (var (clave, valor) in modo.Flags)
                App.FastFlags.SetPreset(clave, valor);

            App.FastFlags.Save();

            // el límite de FPS y el nivel gráfico viven en un archivo que Roblox crea al abrirse
            if (App.GlobalSettings.Loaded)
            {
                App.GlobalSettings.SetPreset("Rendering.SavedQualityLevel", modo.Calidad);
                App.GlobalSettings.Save();
                ResultadoModo.Text = $"Modo «{modo.Nombre}» guardado. Cierra Roblox y vuelve a abrirlo.";
                RefrescarCasillas();
            }
            else
            {
                ResultadoModo.Text = $"Modo «{modo.Nombre}» guardado a medias: abre Roblox una vez y pulsa de nuevo para ajustar la calidad.";
            }
        }

        private void ElegirFps(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse((sender as Control)?.Tag as string, out int limite))
                return;

            if (!App.GlobalSettings.Loaded)
            {
                ResultadoModo.Text = "Abre Roblox una vez y pulsa de nuevo para cambiar el límite de FPS.";
                return;
            }

            App.GlobalSettings.SetPreset("Rendering.FramerateCap", limite);
            App.GlobalSettings.Save();
            ResultadoModo.Text = limite < 0 ? "Límite de FPS normal de Roblox guardado." : $"Límite de {limite} FPS guardado.";
            RefrescarCasillas();
        }

        // refresca las casillas de abajo sin releer el archivo
        private void RefrescarCasillas()
        {
            var modelo = DataContext;
            DataContext = null;
            DataContext = modelo;
        }

        private void InitializeFreshViewModel()
        {
            try
            {
                App.GlobalSettings.Load();

                var topLevel = TopLevel.GetTopLevel(this);

                if (topLevel?.DataContext is MainWindowViewModel mainVm)
                {
                    var dialogService = new GlobalSettingsDialogService(mainVm);
                    DataContext = new GlobalSettingsViewModel(dialogService);
                }
                else
                {
                    DataContext = new GlobalSettingsViewModel();
                }

                App.Logger.Info("ViewModel reinitialized and data reloaded.");
            }
            catch (Exception ex)
            {
                App.Logger.Error(ex, "Failed to initialise global settings view model");
                DataContext = new GlobalSettingsViewModel();
            }
        }
    }
}
