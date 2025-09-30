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

internal class BGBPSphere : IAreaCalculable, IVolumenCalculable
{
    private double BGBPradio;

    public BGBPSphere(double radio)
    {
        BGBPradio = radio;
    }
    public double CalculateArea()
    {
        return 4 * Math.PI * Math.Pow(BGBPradio, 2);
    }

    public double CalculateVolumen()
    {
        return 4 * Math.PI * Math.Pow(BGBPradio, 3) / 3;
    }


}
