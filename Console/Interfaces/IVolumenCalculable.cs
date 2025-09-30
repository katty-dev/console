namespace prueba01_software_barragan_bonilla.Interfaces;

/// <summary>
/// Segregación de dependencia, segregando entre figuras que pueden calcular volumne o area, por ello dos interfaces.
/// Una Interfaz para calcular el area y otra para el volumen.
/// </summary>
internal interface IVolumenCalculable
{

    public double CalculateVolumen();
}