using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiFirstUserInterface
{
    public class Mascota
    {
    public string Nombre { get; set; }
    }

    internal class DatosMascotas
    {
        public static List<Mascota> ListaMascotas = new List<Mascota>();
    }
}
