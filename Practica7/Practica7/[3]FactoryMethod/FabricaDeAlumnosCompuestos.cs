using Practica7.Composite;

namespace Practica7.FactoryMethod;

public class FabricaDeAlumnosCompuestos : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() => new AlumnoCompuesto();
    protected override Comparable CrearPorTeclado() => new AlumnoCompuesto();
    protected override Comparable CrearDesdeArchivo() => new AlumnoCompuesto();
}