using Practica7.Adapter;

namespace Practica7.FactoryMethod;

public class FabricaDeAlumnosMuyEstudiosos : FabricaDeAlumnos
{
    protected override Comparable CrearAleatorio() =>
        new AlumnoMuyEstudioso(
            Manejador.StringAleatorio(),
            Manejador.StringAleatorio(),
            Manejador.NumeroAleatorio(1000000, 99999999),
            Manejador.NumeroAleatorio(99999),
            Manejador.NumeroAleatorio(10)
        );

    protected override Comparable CrearPorTeclado() =>
        new AlumnoMuyEstudioso(
            Manejador.StringPorTeclado(),
            Manejador.StringPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado()
        );
    
    protected override Comparable CrearDesdeArchivo() =>
        new AlumnoMuyEstudioso(
            Manejador.StringDesdeArchivo(10),
            Manejador.StringDesdeArchivo(10),
            (int)Manejador.NumeroDesdeArchivo(99999999),
            (int)Manejador.NumeroDesdeArchivo(99999),
            (decimal)Manejador.NumeroDesdeArchivo(10)
        );
}