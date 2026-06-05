namespace Practica7.FactoryMethod;

public class FabricaDeAlumnos : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() =>
        new Alumno(
            Manejador.StringAleatorio(),
            Manejador.StringAleatorio(),
            Manejador.NumeroAleatorio(1000000, 99999999),
            Manejador.NumeroAleatorio(99999),
            Manejador.NumeroAleatorio(10)
            );

    protected override Comparable CrearPorTeclado() =>
        new Alumno(
            Manejador.StringPorTeclado(),
            Manejador.StringPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado(),
            Manejador.NumeroPorTeclado()
            );

    protected override Comparable CrearDesdeArchivo() =>
        new Alumno(
            Manejador.StringDesdeArchivo(10),
            Manejador.StringDesdeArchivo(10),
            (int)Manejador.NumeroDesdeArchivo(99999999),
            (int)Manejador.NumeroDesdeArchivo(99999),
            (decimal)Manejador.NumeroDesdeArchivo(10)
        );
}