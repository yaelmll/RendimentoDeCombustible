using System;
using System.Collections.Generic;
using System.Text;

namespace RendimientoDeCombustible.Maui.Models;

public static class CalculadoraRendimientoDeCombustible
{
    
    public static decimal CalcularRendimiento(decimal distanciaKm, decimal litros)
    {
        return distanciaKm / litros;
    }

   
    public static decimal CalcularLitrosPor100Km(decimal distanciaKm, decimal litros)
    {
        return litros / distanciaKm * 100m;
    }
}