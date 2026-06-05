using Practica7.ChainOfResponsibility;

namespace Practica7.FactoryMethod;

public abstract class FabricaDeComparables
{
    protected ObtencionDeDatos Manejador;
    //*********
    public static Comparable CrearAleatorio(Fabricables fabricable)
    {
        FabricaDeComparables fabrica = new FabricaDeNumeros();

        switch (fabricable)
        {
            case Fabricables.Numero: { break; }
            case Fabricables.Profesor: { fabrica = new FabricaDeProfesores(); break; }
            case Fabricables.Alumno: { fabrica = new FabricaDeAlumnos(); break; }
            case Fabricables.AlumnoMuyEstudioso: { fabrica = new FabricaDeAlumnosMuyEstudiosos(); break; }
            case Fabricables.AlumnoDecorado: { fabrica = new FabricaDeAlumnosDecorados(); break; }
            case Fabricables.AlumnoMuyEstudiosoDecorado: { fabrica = new FabricaDeAlumnosMuyEstudiososDecorados(); break; }
            case Fabricables.AlumnoProxy: { fabrica = new FabricaDeAlumnosProxies(); break; }
            case Fabricables.AlumnoMuyEstudiosoProxy: { fabrica = new FabricaDeAlumnosMuyEstudiososProxies(); break; }
            case Fabricables.AlumnoCompuesto: { fabrica = new FabricaDeAlumnosCompuestos(); break; }
        }

        return fabrica.CrearAleatorio();
    }

    public static Comparable CrearPorTeclado(Fabricables fabricable)
    {
        FabricaDeComparables fabrica = new FabricaDeNumeros();

        switch (fabricable)
        {
            case Fabricables.Numero: { break; }
            case Fabricables.Profesor: { fabrica = new FabricaDeProfesores(); break; }
            case Fabricables.Alumno: { fabrica = new FabricaDeAlumnos(); break; }
            case Fabricables.AlumnoMuyEstudioso: { fabrica = new FabricaDeAlumnosMuyEstudiosos(); break; }
            case Fabricables.AlumnoDecorado: { fabrica = new FabricaDeAlumnosDecorados(); break; }
            case Fabricables.AlumnoMuyEstudiosoDecorado: { fabrica = new FabricaDeAlumnosMuyEstudiososDecorados(); break; }
            case Fabricables.AlumnoProxy: { fabrica = new FabricaDeAlumnosProxies(); break; }
            case Fabricables.AlumnoMuyEstudiosoProxy: { fabrica = new FabricaDeAlumnosMuyEstudiososProxies(); break; }
            case Fabricables.AlumnoCompuesto: { fabrica = new FabricaDeAlumnosCompuestos(); break; }
        }

        return fabrica.CrearPorTeclado();
    }
    
    public static Comparable CrearDesdeArchivo(Fabricables fabricable)
    {
        FabricaDeComparables fabrica = new FabricaDeNumeros();

        switch (fabricable)
        {
            case Fabricables.Numero: { break; }
            case Fabricables.Profesor: { fabrica = new FabricaDeProfesores(); break; }
            case Fabricables.Alumno: { fabrica = new FabricaDeAlumnos(); break; }
            case Fabricables.AlumnoMuyEstudioso: { fabrica = new FabricaDeAlumnosMuyEstudiosos(); break; }
            case Fabricables.AlumnoDecorado: { fabrica = new FabricaDeAlumnosDecorados(); break; }
            case Fabricables.AlumnoMuyEstudiosoDecorado: { fabrica = new FabricaDeAlumnosMuyEstudiososDecorados(); break; }
            case Fabricables.AlumnoProxy: { fabrica = new FabricaDeAlumnosProxies(); break; }
            case Fabricables.AlumnoMuyEstudiosoProxy: { fabrica = new FabricaDeAlumnosMuyEstudiososProxies(); break; }
            case Fabricables.AlumnoCompuesto: { fabrica = new FabricaDeAlumnosCompuestos(); break; }
        }

        return fabrica.CrearDesdeArchivo();
    }

    protected abstract Comparable CrearDesdeArchivo();
    protected abstract Comparable CrearAleatorio();
    protected abstract Comparable CrearPorTeclado();
    
    //*********
    protected FabricaDeComparables()
    {
        SetManejador();
    }
    
    private void SetManejador()
    {
        ObtencionDeDatos responsable = new LectorDeDatos(null);
        responsable = GeneradorDeDatosAleatorios.GetInstance(responsable);
        responsable = LectorDeArchivos.GetInstance(responsable);

        Manejador = responsable;
    }
}