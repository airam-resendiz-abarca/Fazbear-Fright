
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Endo_M1MiC
{

    public class FazBear_situation : INotifyPropertyChanged
    {
        private int fazcoins;
        List<Endo> endos_listos;
        private TimeSpan remaintime;
        private bool running;
        private IDispatcherTimer? timer;

        private Endo current_Endo;

        public Endo Current_Endo
        {
            get { return current_Endo; }
            set
            {
                if (current_Endo != value)
                {
                    current_Endo = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Current_Endo)));
                }
            }
        }

        public Microsoft.Maui.Controls.ShellItem mainstage;

        public FazBear_situation()
        {
            endos_listos = new List<Endo>();
            Current_Endo = new Endo();
            timer = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public int Fazcoins {
            get { return fazcoins; }
            set {
                if (fazcoins != value)
                {
                    fazcoins = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Fazcoins)));
                }

            }
        }

        public List<Endo> Endos_Listos
        {
            get { return endos_listos; }
            set {
                if (endos_listos != value)
                {
                    endos_listos = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Endos_Listos)));
                }
            }
        }

        public void Set_Current_Endo()
        {
            this.Endos_Listos.Add(Current_Endo);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Endos_Listos)));
            Current_Endo = new Endo();


        }

        public TimeSpan RemainTime
        {
            get { return remaintime; }
            set
            {
                if (remaintime != value)
                {
                    remaintime = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RemainTime)));
                }
            }
        }

        public bool Running
        {
            get { return running; }
            set
            {
                if(running != value)
                {
                    running = value;

                    if (value && timer == null)
                    {
                        this.RemainTime = new TimeSpan(0, 5, 0);
                        this.timer = Microsoft.Maui.Controls.Application.Current.Dispatcher.CreateTimer();
                        this.timer.Interval = new TimeSpan(0, 0, 1);
                        timer.Tick += second_pass;
                        timer.Start();
                    }
                    else
                    {
                        timer.Stop();
                        timer = null;
                    }
                }
            }
        }

        private void second_pass(object sender , EventArgs e)
        {
            RemainTime = RemainTime - (new TimeSpan(0, 0, 1));
            if (RemainTime == new TimeSpan(0, 0, 0))
            {

                Running = false;
                    if (On_Times_Up != null)
                    {
                        On_Times_Up();
                    }
            }
            
        }

        public delegate void times_up();
        public times_up On_Times_Up { get; set; }

        public delegate void Group_Complete();
        public Group_Complete On_Group_Complete { get; set;}


            

    }
}
