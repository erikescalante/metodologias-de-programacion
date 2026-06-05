using Practica7.Proxy;

namespace Practica7.FactoryMethod;

public class FabricaDeAlumnosMuyEstudiososProxies : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() =>
        new AlumnoProxy(
            Fabricables.AlumnoMuyEstudioso,
            Manejador.StringAleatorio(),
            Manejador.StringAleatorio(),
            Manejador.NumeroAleatorio(1000000, 99999999),
            Manejador.NumeroAleatorio(99999),
            Manejador.NumeroAleatorio(10)
        );

    protected override Comparable CrearPorTeclado() =>
        new AlumnoProxy(
            Fabricables.AlumnoMuyEstudioso,
            Manejador.StringPorTeclado(),
            Manejador.StringPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado()
        );
    
    protected override Comparable CrearDesdeArchivo() =>
        new AlumnoProxy(
            Fabricables.AlumnoMuyEstudioso,
            Manejador.StringDesdeArchivo(10),
            Manejador.StringDesdeArchivo(10),
            (int)Manejador.NumeroDesdeArchivo(99999999),
            (int)Manejador.NumeroDesdeArchivo(99999),
            (decimal)Manejador.NumeroDesdeArchivo(10)
        );
}