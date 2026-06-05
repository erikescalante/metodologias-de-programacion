using Practica7.FactoryMethod;
using Practica7.Adapter;
using MetodologíasDeProgramaciónI;
using Practica7.Proxy;
using Practica7.Composite;

namespace Practica7;

public static class Program
{
    /*Método Main ejercicio 2, práctica 6*/
    public static void Main(string[] args)
    {
        var teacher = new Teacher();
        for (var i = 0; i < 20; i++)
        {
            IAlumno estudianteAdaptar;

            if (i == 0)
            {
                estudianteAdaptar = (AlumnoCompuesto)FabricaDeComparables.CrearDesdeArchivo(Fabricables.AlumnoCompuesto);
                for (var j = 0; j < 5; j++)
                {
                    ((AlumnoCompuesto)estudianteAdaptar).AgregarHijo(
                        (AlumnoProxy)FabricaDeComparables.CrearDesdeArchivo(Fabricables.AlumnoProxy));
                }
            }
            else
            {
                if (i < 6)
                    estudianteAdaptar = (AlumnoProxy)FabricaDeComparables.CrearAleatorio(Fabricables.AlumnoProxy);
                else if (i < 8)
                    estudianteAdaptar =
                        (AlumnoProxy)FabricaDeComparables.CrearPorTeclado(Fabricables.AlumnoMuyEstudiosoProxy);
                else 
                    estudianteAdaptar =
                        (AlumnoProxy)FabricaDeComparables.CrearAleatorio(Fabricables.AlumnoMuyEstudiosoProxy);
            }

            var adaptadorEstudiante = new EstudianteAdapter(estudianteAdaptar);
            teacher.goToClass(adaptadorEstudiante);
        }

        teacher.teachingAClass();
        Console.ReadKey();
    }
}