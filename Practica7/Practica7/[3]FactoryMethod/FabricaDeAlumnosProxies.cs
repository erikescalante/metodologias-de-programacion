using Practica7.Proxy;

namespace Practica7.FactoryMethod;

public class FabricaDeAlumnosProxies : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() =>
        new AlumnoProxy(
            Fabricables.Alumno,
            Manejador.StringAleatorio(),
            Manejador.StringAleatorio(),
            Manejador.NumeroAleatorio(1000000, 99999999),
            Manejador.NumeroAleatorio(99999),
            Manejador.NumeroAleatorio(10)
        );

    protected override Comparable CrearPorTeclado() =>
        new AlumnoProxy(
            Fabricables.Alumno,
            Manejador.StringPorTeclado(),
            Manejador.StringPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado()
        );
    
    protected override Comparable CrearDesdeArchivo() =>
        new AlumnoProxy(
            Fabricables.Alumno,
            Manejador.StringDesdeArchivo(10),
            Manejador.StringDesdeArchivo(10),
            (int)Manejador.NumeroDesdeArchivo(1000),
            (int)Manejador.NumeroDesdeArchivo(1000),
            (decimal)Manejador.NumeroDesdeArchivo(10)
        );
}