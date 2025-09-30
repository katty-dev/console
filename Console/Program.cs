using prueba01_software_barragan_bonilla.Figures;
using prueba01_software_barragan_bonilla.Interfaces;
using prueba01_software_barragan_bonilla.Services;

namespace prueba01_software_barragan_bonilla;

internal class Program
{
    static void Main(string[] args)
    {
        IAreaCalculable circle = new BGBPCircle(5);

        Console.WriteLine("Area circulo: " + BGBPFigureCalculator.calculateArea(circle));

        IAreaCalculable square = new BGBPSquare(4.0);
        Console.WriteLine("Area cuadradro: " + BGBPFigureCalculator.calculateArea(square ));

        BGBPSphere sphere = new BGBPSphere(3);
        Console.WriteLine("Area esfera: " + BGBPFigureCalculator.calculateArea(sphere));
        Console.WriteLine("Volumne esfera: " + BGBPFigureCalculator.calculateVolume(sphere));

        BGBPCube cube = new BGBPCube(2);
        Console.WriteLine("Area cubo: " + BGBPFigureCalculator.calculateArea(cube));
        Console.WriteLine("Volumen Cubo: " + BGBPFigureCalculator.calculateVolume(cube));
    }
}
