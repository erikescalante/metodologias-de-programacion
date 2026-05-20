using Practica6.Composite;

namespace Practica6.FactoryMethod;

public class FabricaDeAlumnosCompuestos : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() => new AlumnoCompuesto();

    protected override Comparable CrearPorTeclado() => new AlumnoCompuesto();
}