using RendimientoDeCombustible.Maui.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RendimientoDeCombustible.Maui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string distancia = string.Empty;

    [ObservableProperty]
    private string litros = string.Empty;

    [ObservableProperty]
    private string rendimiento = string.Empty;

    [ObservableProperty]
    private string consumo = string.Empty;

    [RelayCommand]
    private void Calcular()
    {
        if (!decimal.TryParse(Distancia, out var km) ||
            !decimal.TryParse(Litros, out var l) ||
            km <= 0 || l <= 0)
        {
            Rendimiento = "Datos no válidos";
            Consumo = string.Empty;
            return;
        }

        Rendimiento = $"{CalculadoraRendimientoDeCombustible.CalcularRendimiento(km, l):N2} km/L";
        Consumo = $"{CalculadoraRendimientoDeCombustible.CalcularLitrosPor100Km(km, l):N2} L/100 km";
    }

    [RelayCommand]
    private void Limpiar()
    {
        Distancia = string.Empty;
        Litros = string.Empty;
        Rendimiento = string.Empty;
        Consumo = string.Empty;
    }
}
