using Practica6.FactoryMethod;
using Practica6.Adapter;
using MetodologíasDeProgramaciónI;
using Practica6.Proxy;
using Practica6.Composite;
using Practica6.TemplateMethod;

namespace Practica6;

public static class Program
{
    /*Método Main ejercicio 2, práctica 6*/
    // public static void Main(string[] args)
    // {
    //     var teacher = new Teacher();
    //     for (var i = 0; i < 20; i++)
    //     {
    //         IAlumno estudianteAdaptar; 
    //         
    //         if (i == 0)
    //         {
    //             estudianteAdaptar = (AlumnoCompuesto)FabricaDeComparables.CrearAleatorio(Fabricables.AlumnoCompuesto);
    //             for (var j = 0; j < 5; j++)
    //             {
    //                 ((AlumnoCompuesto)estudianteAdaptar).AgregarHijo((AlumnoProxy)FabricaDeComparables.
    //                         CrearAleatorio(Fabricables.AlumnoProxy));
    //             }
    //         }
    //         else
    //         {
    //             if(i < 10) estudianteAdaptar = (AlumnoProxy)FabricaDeComparables.CrearAleatorio(Fabricables.AlumnoProxy);
    //             else estudianteAdaptar = (AlumnoProxy)FabricaDeComparables.CrearAleatorio(Fabricables.AlumnoMuyEstudiosoProxy);
    //         }
    //         
    //         var adaptadorEstudiante = new EstudianteAdapter(estudianteAdaptar);
    //         teacher.goToClass(adaptadorEstudiante);
    //     }
    //     
    //     teacher.teachingAClass();
    //     Console.ReadKey();
    //}
    
    /*Método Main ejercicio 5, práctica 6 */
    // public static void Main(string[] args)
    // {
    //     JuegoDeCartas juego = new Juego2();
    //
    //     var player1 = (Persona)FabricaDeComparables.CrearAleatorio(Fabricables.Alumno);
    //     var player2 = (Persona)FabricaDeComparables.CrearAleatorio(Fabricables.Alumno);
    //
    //     Console.WriteLine("Esto es una simulación de una partida de juego de cartas");
    //     juego.Jugar(player1, player2);
    // }
    
    /*Método Main ejercicio 6, práctica 6 */
    public static void Main(string[] args)
    {
        JuegoDeCartas juego = new Juego2();

        var player1 = (Persona)FabricaDeComparables.CrearAleatorio(Fabricables.Alumno);
        var player2 = (Persona)FabricaDeComparables.CrearAleatorio(Fabricables.Alumno);

        var punjates = new int[2];

        Console.WriteLine("Esto es una simulación de una partida de juego de cartas");
        do
        {
            var ganador = juego.Jugar(player1, player2);

            if (ganador == player1) punjates[0]++;
            else punjates[1]++;

        } while (punjates[0] < 3 && punjates[1] < 3);

        Console.Write("\nPresione cualquier tecla para continuar...");
        Console.Read();
        Console.Clear();

        Console.Write("El ganador del juego ha sido ");
        Console.Write((punjates[0] > punjates[1]) ? player1.GetNombre() : player2.GetNombre() + "!!");

        Console.Read();
    }
}