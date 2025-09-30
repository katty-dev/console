using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba01_software_barragan_bonilla.Interfaces;
/// <summary>
/// Segregación de dependencia, segregando entre figuras que pueden calcular volumne o area, por ello dos interfaces.
/// Una Interfaz para calcular el area y otra para el volumen.
/// </summary>
public interface IAreaCalculable
{
    public double CalculateArea();
}
