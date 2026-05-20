namespace Practica6.TemplateMethod;

/*Nota para mí mismo: Podría haber hecho los métodos más legibles y bonitos si hubiera tenido un
 constructor que reciba los jugadores, ¿eso sería correcto al implementar el patrón template method? 
 Por el momento me apego a lo que pide el enunciado (recibir los jugadores en los parámetros del 
 método plantilla)*/

public abstract class JuegoDeCartas
{
    //variables
    protected static Random random = new Random();
    
    //methods
    //método plantilla
    public Persona? Jugar(Persona user1, Persona user2)
    {
        (Persona player, int historial)[] jugadores = [(user1, 0), (user2, 0)];
        
        Mezclar();
        Repartir(jugadores);
        
        Persona? mano = null;
        var index = 0;
        
        while (!CheckGanador(jugadores))
        {
            ref var indexado = ref jugadores[index++ % 2];
            ref var historialMano = ref indexado.historial;
            mano = indexado.player;
            
            TomarCarta(mano, ref historialMano);
            DescartarCarta(mano, ref historialMano);
        }
        
        return mano;
    }
            
    //métodos abstractos
    protected abstract void Mezclar();
    protected abstract void Repartir((Persona player, int historial)[] jugadores);
    protected abstract void TomarCarta(Persona player, ref int historia);
    protected abstract void DescartarCarta(Persona player, ref int historia);
    protected abstract bool CheckGanador((Persona player, int historial)[] jugadores);
}