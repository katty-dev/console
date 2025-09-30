using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prueba01_software_barragan_bonilla.Interfaces;

namespace prueba01_software_barragan_bonilla.Services;

/// <summary>
/// Se aplica OCP y DIP al momento usar interfaces para los calculos, se podrian hacer más implementaciones de figuras
/// especificas y estas tendrián la lógica de sus calculos
/// </summary>

internal class BGBPFigureCalculator
{
    public static double calculateArea(IAreaCalculable figure)
    {
        return figure.CalculateArea();
    }

    public static double calculateVolume(IVolumenCalculable shape)
    {
        return shape.CalculateVolumen();
    }
}
