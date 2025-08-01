using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Endo_M1MiC
{
    
    public class Habilidades_Emocionales
    {
        private bool autoconciencia, autoregulacion, motivacion, empatia, socializacion, cognicion;

        public bool Autoconciencia
        {
            get => autoconciencia; set => autoconciencia = value;
        }

        public bool Autoregulacion
        {
            get => autoregulacion; set => autoregulacion = value;
        }
        public bool Empatia
        {
            get => empatia;
            set => empatia = value;
        }
        public bool Socializacion
        {
            get => socializacion; set => socializacion = value;
        }
        public bool Cognicion
        {
            get => cognicion; set => cognicion = value;
        }
        public bool Motivacion
        {
            get => motivacion; set => motivacion = value;
        }

        public int count()
        {
            int cuenta = 0;
            if (autoconciencia)
            {
                cuenta++;
            }
            if (autoregulacion)
            {
                cuenta++;
            }
            if (motivacion)
            {
                cuenta++;
            }
            if (empatia)
            {
                cuenta++;
            }
            if (socializacion)
            {
                cuenta++;
            }
            if (cognicion)
            {
                cuenta++;
            }

            return cuenta;

        }

        public Habilidades_Emocionales()
        {
            autoconciencia = autoregulacion = motivacion = empatia = socializacion = cognicion = false;
        }

    }
}
