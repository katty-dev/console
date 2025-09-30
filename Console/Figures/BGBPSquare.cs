using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prueba01_software_barragan_bonilla.Interfaces;

namespace prueba01_software_barragan_bonilla.Figures;
/// <summary>
/// SRP: Cada figura tiene la protestad única de realizar sus responsabilidades
/// </summary>

internal class BGBPSquare : IAreaCalculable
{
    private double BGBPside;

    public BGBPSquare(double side)
    {
        BGBPside = side;
    }
    public double CalculateArea()
    {
        return Math.Pow(BGBPside, 2);
    }
}
