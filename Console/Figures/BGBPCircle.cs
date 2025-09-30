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
public class BGBPCircle : IAreaCalculable
{
    private double BGBPradio;
    public BGBPCircle(double radio)
    {
        BGBPradio = radio;
    }

    public double CalculateArea()
    {
        return Math.PI * Math.Pow(BGBPradio, 2);
    }
}
