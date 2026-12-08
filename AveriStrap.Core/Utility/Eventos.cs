// SPDX-FileCopyrightText: 2026 AveriStrap
//
// SPDX-License-Identifier: MPL-2.0

using System.Globalization;
using System.Text.Json;

namespace AveriStrap.Utility
{
    /// <summary>Eventos de temporada descritos en eventos.json.</summary>
    internal static class Eventos
    {
        public static bool Activo(string json, string nombre, DateTime hoy)
        {
            try
            {
                using var documento = JsonDocument.Parse(json);

                if (!documento.RootElement.TryGetProperty(nombre, out var evento) || !evento.GetProperty("activo").GetBoolean())
                    return false;

                string desde = evento.GetProperty("desde").GetString()!;
                string hasta = evento.GetProperty("hasta").GetString()!;
                string dia = hoy.ToString("MM-dd", CultureInfo.InvariantCulture);

                bool despues = string.CompareOrdinal(dia, desde) >= 0;
                bool antes = string.CompareOrdinal(dia, hasta) <= 0;

                // "12-01" a "01-06" cruza el cambio de año
                return string.CompareOrdinal(desde, hasta) <= 0 ? despues && antes : despues || antes;
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                return false;
            }
        }

        public static string? CuentaAtras(DateTime hoy)
        {
            if (hoy.Month != 12 || hoy.Day > 25)
                return null;

            return hoy.Day switch
            {
                25 => "¡Feliz Navidad!",
                24 => "¡Feliz Nochebuena!",
                23 => "Falta 1 día para Nochebuena",
                _ => $"Faltan {25 - hoy.Day} días para Navidad"
            };
        }
    }

    /// <summary>Detecta que algo se mueve rápido de un lado a otro.</summary>
    internal sealed class DetectorSacudida
    {
        private const int Recorrido = 25;
        private const long Ventana = 700;

        private readonly Queue<long> _giros = new();
        private int? _x;
        private int _sentido;

        public bool Mover(int x, long milisegundos)
        {
            if (_x is not int anterior)
            {
                _x = x;
                return false;
            }

            if (Math.Abs(x - anterior) < Recorrido)
                return false;

            int sentido = Math.Sign(x - anterior);
            _x = x;

            if (_sentido != 0 && sentido != _sentido)
                _giros.Enqueue(milisegundos);

            _sentido = sentido;

            while (_giros.Count > 0 && milisegundos - _giros.Peek() > Ventana)
                _giros.Dequeue();

            if (_giros.Count < 3)
                return false;

            _giros.Clear();
            return true;
        }
    }
}
