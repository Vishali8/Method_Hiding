using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method_Hiding
{
    public class Parent
    {
        public virtual void Show()
        {
            Console.WriteLine("Parent class show method");
        }
        public void Display()
        {
            Console.WriteLine("Parent class Dislay method");
        }
    }

    public class Child: Parent
    {
        public override void Show()
        {
            Parent parent = new Parent();
            parent.Show();
            base.Display();
            Console.WriteLine("Child class Show method");
        }

        public new void Display()
        {
            Parent parent = new Parent();
            parent.Show();
            base.Display();
            Console.WriteLine("Child class Display method");
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Child obj = new Child();
            obj.Show();
            obj.Display();
            Console.ReadKey();
        }
    }
}
