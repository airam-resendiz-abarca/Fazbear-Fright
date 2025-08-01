using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Endo_M1MiC
{
    public class Autoconocimiento
    {
        private bool autoaceptacion, autopercepcion, autoobservacion, memoria, autoestima;

        public bool Autoaceptacion
        {
            get { return autoaceptacion; } set { autoaceptacion = value;}
        }

        public bool Autoopercepcion
        {
            get { return autopercepcion; }
            set { autopercepcion = value; }
        }
        public bool Autoobservacion
        {
            get { return autoobservacion; }
            set { autoobservacion = value; }
        }
        public bool Memoria
        {
            get { return memoria; }
            set { memoria = value; }
        }
        public bool Autoestima
        {
            get { return autoestima; }
            set { autoestima = value; }
        }

        public int count()
        {
            int cuenta = 0;
            if (autoaceptacion)
            {
                cuenta++;
            }
            if (autopercepcion)
            {
                cuenta++;
            }
            if (autoobservacion)
            {
                cuenta++;
            }
            if (memoria)
            {
                cuenta++;
            }
            if (autoestima)
            {
                cuenta++;
            }

            return cuenta;
        }

        public Autoconocimiento() {
            autoaceptacion = autopercepcion = autoobservacion = memoria = autoestima = false;
        }
    }
}
