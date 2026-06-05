namespace Practica7.ChainOfResponsibility;

public class GeneradorDeDatosAleatorios : ObtencionDeDatos
{
    private static GeneradorDeDatosAleatorios? _unico;
    
    private GeneradorDeDatosAleatorios(ObtencionDeDatos? o) : base(o){}
    //methods
    public override int NumeroAleatorio(int max) => Rand.Next(0, max);
    public override int NumeroAleatorio(int min, int max) => Rand.Next(min, max);

    public override string StringAleatorio(int longitud = 5)
    {
        const string caracteres = "abcdefghijklmnñopqrstuvwxyz";
        var resultado = new char[longitud];

        for (var i = 0; i < longitud; i++)
            resultado[i] = caracteres[Rand.Next(caracteres.Length-1)];

        return new string(resultado);
    }

    public static GeneradorDeDatosAleatorios GetInstance(ObtencionDeDatos? o)
    {
        _unico ??= new GeneradorDeDatosAleatorios(o);
        return _unico;
    }
}