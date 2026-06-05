namespace Practica7.TemplateMethod;


/*Juego 1. La idea de este juego es que se sumen las cartas que tiene cada uno de los jugadores
 y que ganará el primero que llegue a sumar 100 puntos*/
public class Juego1 : JuegoDeCartas
{
    protected override void Mezclar() => Console.WriteLine("\nMezclando el mazo\n");
    
    protected override void Repartir((Persona player, int historial)[] jugadores)
    {
        Console.WriteLine("Repartiendo el mazo\nTres cartas para cada jugador\n");
        for (var i = 0; i < jugadores.Length; i++)
        {
            for (var j = 0; j < 3; j++)
            {
                jugadores[i].historial += random.Next(1, 13);
            }
            Console.WriteLine($"El jugador {jugadores[i].player.GetNombre()} comenzo la partida con " +
                              $"{jugadores[i].historial} puntos");
        }
    }
    
    /*Al momento de tomar carta, cada jugador toma 2 cartas (si solo toma 1 nunca llega a los 100 puntos)*/
    protected override void TomarCarta(Persona player, ref int historia)
    {
        var cartasTomadas = new int[2];
        for (var i = 0; i < cartasTomadas.Length; i++)
        {
            cartasTomadas[i] = random.Next(1, 13);
            historia += cartasTomadas[i];
        }
        
        Console.WriteLine($">> El jugador {player.GetNombre()} tomo la cartas " +
                          $"{cartasTomadas[0]} y {cartasTomadas[1]}");
    }

    /*En realidad aquí no descarta una carta, más bien un puntaje, ya que no tengo almacenados las cartas que cada jugador toma*/
    protected override void DescartarCarta(Persona player, ref int historia)
    {
        var puntosDescartados = random.Next(0, ((historia < 13) ? historia : 13));
        historia -= puntosDescartados;
        
        Console.WriteLine($">> El jugador {player.GetNombre()} descarto la carta {puntosDescartados}");
    }

    protected override bool CheckGanador((Persona player, int historial)[] jugadores)
    {
        foreach (var jugador in jugadores)
            if(jugador.historial >= 100)
            {
                Console.WriteLine($"\n>> El jugador {jugador.player.GetNombre()} ha ganado el juego");
                return true;
            }
        
        return false;
    }
}