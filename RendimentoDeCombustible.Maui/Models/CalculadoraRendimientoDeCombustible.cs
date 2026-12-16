using System;
using System.Collections.Generic;
using System.Text;

namespace RendimentoDeCombustible.Maui.Models
{
    internal class CalculadoraRendimientoDeCombustible
    {
        public static class CalculadoraRendimiento
        {
            // Rendimiento = distancia / litros  (km/L)
            public static decimal CalcularRendimiento(decimal distanciaKm, decimal litros)
            {
                return distanciaKm / litros;
            }

            // Consumo = litros / distancia × 100  (L/100 km)
            public static decimal CalcularLitrosPor100Km(decimal distanciaKm, decimal litros)
            {
                return litros / distanciaKm * 100m;
            }
        }
    }
}
