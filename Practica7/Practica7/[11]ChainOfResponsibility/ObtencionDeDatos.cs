namespace Practica7.ChainOfResponsibility;

public class ObtencionDeDatos(ObtencionDeDatos? o)
{
    //variables
    protected ObtencionDeDatos? Sucesor = o;
    protected static readonly Random Rand = new Random();
    
    //methods
    public virtual int NumeroPorTeclado() => Sucesor.NumeroPorTeclado();
    public virtual string StringPorTeclado() => Sucesor.StringPorTeclado();
    public virtual int NumeroAleatorio(int max) => Sucesor.NumeroAleatorio(max);
    public virtual int NumeroAleatorio(int min, int max) => Sucesor.NumeroAleatorio(min, max);
    public virtual string StringAleatorio(int longitud = 5) => Sucesor.StringAleatorio(longitud);
    public virtual double NumeroDesdeArchivo(double max) => Sucesor.NumeroDesdeArchivo(max);
    public virtual string StringDesdeArchivo(int cant) => Sucesor.StringDesdeArchivo(cant);

}