using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Motor m = new Motor();
                m.inputInfor();
                m.displayInfor();

                Console.WriteLine("\n==> Thay đổi thông tin xe...");
                m.changeInfor();
                m.displayInfor();

                Console.ReadLine();
            }
        }
    }
}
