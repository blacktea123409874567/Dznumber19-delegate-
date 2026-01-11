using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ__19
{
    public class TextProcessor
    {
        private List<Func<string, string>> processors = new List<Func<string, string>>();

        public void AddProcessor(Func<string, string> processor)
        {
            processors.Add(processor);
        }

        public void ProcessText(string text)
        {
            foreach (var processor in processors)
            {
                text = processor(text);
                Console.WriteLine(text);
            }
        }
    }
}
