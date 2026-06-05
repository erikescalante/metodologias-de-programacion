namespace Practica7.FactoryMethod;

public sealed class FabricaDeNumeros : FabricaDeComparables
{
    protected override Comparable CrearAleatorio() =>
        new Numero(Manejador.NumeroAleatorio(int.MaxValue));

    protected override Comparable CrearPorTeclado() =>
        new Numero(Manejador.NumeroPorTeclado());

    protected override Comparable CrearDesdeArchivo() =>
        new Numero((int)Manejador.NumeroDesdeArchivo(int.MaxValue));
}