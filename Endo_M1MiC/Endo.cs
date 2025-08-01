using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Endo_M1MiC
{

    public class Endo
    {
        private Rol lugar;

        public Rol Lugar { get { return lugar; } }

        public int Valor { get {
                if(lugar.Tipo_Rol == "Mantenimiento")
                {
                    return 100;
                }else if (lugar.Tipo_Rol == "Tarea")
                {
                    return 50;
                }else if (lugar.Tipo_Rol == "Individual")
                {
                    return 30;
                }else if(lugar.Tipo_Rol == "Disfuncional")
                {
                    return 10;
                }
                else
                {
                    return 0;
                }
                
            } }

        private int skin;
        private string name;

        public string Nombre
        {
            set {
                if(name != value)
                {
                    name = value;
                }
            }
            get { return name; }
        }

        public string Skin
        {
            get
            {
                return $"endo_{skin}.png";
            }
        }

        public Endo()
        {
            Random random = new Random();
            skin = random.Next(1, 6);
            this.lugar = new Rol();
        }
    }
}
