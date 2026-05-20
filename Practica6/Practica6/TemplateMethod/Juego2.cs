namespace Practica6.TemplateMethod;

/*Juego 1. La idea de este juego es que se sumen las cartas que tiene cada uno de los jugadores
 y que ganará el primero que llegue a sumar 0 puntos (al repartir las cartas cada uno comienza
 con un puntaje dado)*/
public class Juego2 : JuegoDeCartas
{
    protected override void Mezclar() => Console.WriteLine("\nMezclando el mazo\n");

    protected override void Repartir((Persona player, int historial)[] jugadores)
    {
        Console.WriteLine("Repartiendo el mazo\nCada jugador recibe 6 cartas\n");
        for (var i = 0; i < jugadores.Length; i++)
        {
            for (var j = 0; j < 6; j++)
            {
                jugadores[i].historial += random.Next(1, 13);
            }
            Console.WriteLine($"El jugador {jugadores[i].player.GetNombre()} comenzo la partida con " +
                              $"{jugadores[i].historial} puntos");
        }
    }

    protected override void TomarCarta(Persona player, ref int historia)
    {
        var cartaTomada = random.Next(0, 13);
        historia += cartaTomada;
        
        Console.WriteLine($">> El jugador {player.GetNombre()} tomo la carta {cartaTomada}");
    }
    
    /*Al momento de descartar cartas, cada jugador descarta 2. Esto para que eventualmente se llegue al puntaje 0*/
    protected override void DescartarCarta(Persona player, ref int historia)
    {
        var cartasDescartadas = new int[2];
        for (var i = 0; i < cartasDescartadas.Length; i++)
        {
            cartasDescartadas[i] = random.Next(0, 13);
            
            historia -= cartasDescartadas[i];
            if (historia < 0) { Console.WriteLine($">> El jugador {player.GetNombre()} descartó todas sus cartas"); return; }
        }
        
        Console.WriteLine($">> El jugador {player.GetNombre()} descartó la cartas " +
                          $"{cartasDescartadas[0]} y {cartasDescartadas[1]}");
    }

    protected override bool CheckGanador((Persona player, int historial)[] jugadores)
    {
        foreach (var jugador in jugadores)
            if(jugador.historial <= 0)
            {
                Console.WriteLine($"\n>> El jugador {jugador.player.GetNombre()} llego a los cero puntos :o");
                Console.WriteLine(">> Ha ganado la partida!!");
                return true;
            }
        
        return false;
    }
}