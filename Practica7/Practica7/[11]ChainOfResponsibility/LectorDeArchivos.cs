/*
 * Created by Metodologías de Programación I
 * Activity 7.
 * Chain of Responsibility and Singleton patterns
 *
 * Antes de usar este código el alumno deberá agregar a la variable "ruta_archivo" de la clase
 * "LectorDeArchivos" la ruta correspondiente a su equipo donde haya guardado el archivo con los datos
 * provistos por la cátedra (archivo datos.txt)
 *
 * IMPORTANTE *
 * El código que está en este archivo SI puede modificarse para resolver la actividad solicitada
 *
 */

namespace Practica7.ChainOfResponsibility
{
    public class LectorDeArchivos : ObtencionDeDatos
    {
        private static LectorDeArchivos? _unico;
        private LectorDeArchivos(ObtencionDeDatos? o) : base(o) {}
        
        // El alumno deberá agregar la ruta correspondiente a su equipo donde haya guardado el archivo con los datos
        private const string RutaArchivo = @"/home/erik/metodologias-de-programacion/Practica7/datos.txt";
        // --------------------------------------------------------------------------------------------------------
		
        private readonly StreamReader _lectorDeArchivos = new(RutaArchivo);

        public override double NumeroDesdeArchivo(double max)
        {
            var linea = _lectorDeArchivos.ReadLine();
			
            return double.Parse(linea!.Substring(0, linea.IndexOf('\t'))) * max;
        }
		
        public override string StringDesdeArchivo(int cant)
        {
            var linea = _lectorDeArchivos.ReadLine();
            linea = linea!.Substring(linea.IndexOf('\t')+1);
            cant = Math.Min(cant, linea.Length);
			
            return linea.Substring(0, cant);
        }

        public static LectorDeArchivos GetInstance(ObtencionDeDatos? o)
        {
            _unico ??= new LectorDeArchivos(o);
            return _unico;
        }
    }
}