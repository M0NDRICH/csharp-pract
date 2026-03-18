using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventAndDelegate
{
    internal class ExampleClass
    {
        public delegate void DoSomething(int num);
        public event EventHandler<MyArgs>? TaskHandler;

        public DoSomething? Something;

        public int Money {  get; set; }

        public ExampleClass()
        {
            
        }



        /// <summary>
        /// this will invoke or call the Something method
        /// </summary>
        /// <param name="num"></param>
        private void SomeFuntion(int num)
        {
            TaskHandler?.Invoke(this, new MyArgs { num = num});
        }


    }

    public class MyArgs : EventArgs
    {
        public int num { get; set; }
    }
}
