// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

namespace AveriStrap.Utility
{
    /// <summary>Ajustes que aplica cada botón de rendimiento. Un valor null devuelve el de Roblox.</summary>
    /// <param name="Calidad">Nivel gráfico de Roblox; 0 es automático.</param>
    /// <remarks>El límite de FPS no entra en los modos: lo elige el jugador.</remarks>
    internal sealed record ModoRendimiento(string Nombre, int Calidad, IReadOnlyDictionary<string, string?> Flags)
    {
        public static ModoRendimiento MaximoFps { get; } = new("Máximo FPS", 1, Crear("True", "0", "1", "0"));
        public static ModoRendimiento Equilibrado { get; } = new("Equilibrado", 0, Crear(null, null, null, null));
        public static ModoRendimiento Mejor { get; } = new("Calidad", 10, Crear(null, null, "4", null));

        private static Dictionary<string, string?> Crear(string? forzarTexturas, string? texturas, string? suavizado, string? cesped) => new()
        {
            ["Rendering.TextureQuality.OverrideEnabled"] = forzarTexturas,
            ["Rendering.TextureQuality.Level"] = texturas,
            ["Rendering.MSAA1"] = suavizado,
            ["Rendering.RemoveGrass1"] = cesped,
            ["Rendering.RemoveGrass2"] = cesped,
            ["Rendering.RemoveGrass3"] = cesped,
        };
    }
}
