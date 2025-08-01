using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Endo_M1MiC
{
    public class Rol
    {
        private Habilidades_Emocionales habilidades_emocionales;
        private Autoconocimiento autoconocimiento;

        public Habilidades_Emocionales Habilidades_Emocionales { get => habilidades_emocionales; set { habilidades_emocionales = value; } }
        public Autoconocimiento Autoconocimiento { get => autoconocimiento; set { autoconocimiento = value; } }

        public string Tipo_Rol
        {
            get
            {
                return define_rol();
            }
        }

        public Rol()
        {
            habilidades_emocionales = new Habilidades_Emocionales();
            autoconocimiento = new Autoconocimiento();
        }

        private string define_rol()
        {
            if(Habilidades_Emocionales.count() == 6 && Autoconocimiento.count() == 5)
            {
                return "Mantenimiento";
            }
            else if((Habilidades_Emocionales.count() + Autoconocimiento.count()) >= 7)
            {
                return "Tarea";
            }
            else if(Habilidades_Emocionales.count() == 6 || Autoconocimiento.count() == 5)
            {
                return "Individual";
            }
            else
            {
                return "Disfuncional";
            }

        }

    }
}
