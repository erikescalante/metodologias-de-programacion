using Practica7.Observer;

namespace Practica7.FactoryMethod;

public sealed class FabricaDeProfesores : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() =>
        new Profesor(
            Manejador.StringAleatorio(), 
            Manejador.StringAleatorio(), 
            Manejador.NumeroAleatorio(1000000, 99999999), 
            Manejador.NumeroAleatorio(60)
            );

    protected override Comparable CrearPorTeclado() =>
        new Profesor(
            Manejador.StringPorTeclado(),
            Manejador.StringPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado()
            );
    
    protected override Comparable CrearDesdeArchivo() =>
        new Profesor(
            Manejador.StringDesdeArchivo(10),
            Manejador.StringDesdeArchivo(10),
            (int)Manejador.NumeroDesdeArchivo(99999999),
            (int)Manejador.NumeroDesdeArchivo(99)
        );
}