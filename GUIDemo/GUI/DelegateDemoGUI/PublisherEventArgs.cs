using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateDemoGUI
{
    public class PublisherEventArgs : EventArgs
    {
        public string Message { get;}
        public DateTime Time { get;}
        public PublisherEventArgs(string message, DateTime time) : base()
            => (Message, Time) = (message, time);
    }
}
