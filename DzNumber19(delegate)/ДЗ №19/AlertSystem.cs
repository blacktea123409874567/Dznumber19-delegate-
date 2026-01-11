using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ__19
{
    public delegate void AlertHandler(string message);

    public class AlertSystem
    {
        private AlertHandler[] alertHandlers;
        private int handlerCount;

        public AlertSystem(int size)
        {
            alertHandlers = new AlertHandler[size];
            handlerCount = 0;
        }

        public void AddAlertHandler(AlertHandler handler)
        {
            if (handlerCount < alertHandlers.Length)
            {
                alertHandlers[handlerCount++] = handler;
            }
            else
            {
                Console.WriteLine("Не удалось добавить обработчик: массив полон.");
            }
        }

        public void SendAlert(string message)
        {
            foreach (var handler in alertHandlers)
            {
                handler?.Invoke(message);
            }
        }
    }
}
