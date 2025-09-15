using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CalculadoraIMCApp.Models;

namespace CalculadoraIMCApp.ViewModels
{
    public partial class IMCViewModel : ObservableObject
    {
        [ObservableProperty]
        private string peso = string.Empty;

        [ObservableProperty]
        private string estatura = string.Empty;

        [ObservableProperty]
        private string resultadoIMC = string.Empty;

        [ObservableProperty]
        private string categoria = string.Empty;

       

        [RelayCommand]
        private void CalcularIMC()
        {
            if (double.TryParse(Peso, out double pesoLibras) &&
                double.TryParse(Estatura, out double estaturaMetros))
            {
                // Convertir libras a kilogramos
                double pesoKg = pesoLibras * 0.453592;

                // Calcular IMC
                double imc = pesoKg / (estaturaMetros * estaturaMetros);

                ResultadoIMC = $"IMC: {imc:F2}";

                // Determinar categoría
                if (imc < 18.5)
                    Categoria = "Bajo peso";
                else if (imc < 25)
                    Categoria = "Normal";
                else if (imc < 30)
                    Categoria = "Sobrepeso";
                else
                    Categoria = "Obesidad";
            }
            else
            {
                ResultadoIMC = "Ingrese valores válidos";
                Categoria = string.Empty;
            }
        }
    }
}

