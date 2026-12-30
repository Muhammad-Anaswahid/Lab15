using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverDP
{
    internal class Subscriber : IObserver
    {
        // Shaaraf Ameen 25-ST-046
        private string name;

        public Subscriber(string name)
        {
            this.name = name;
        }

        public void Update(string video)
        {
            Console.WriteLine(
                name + " received notification: " + video
            );
        }
    }
}
