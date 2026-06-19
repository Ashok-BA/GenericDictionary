using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> dt = new Dictionary<string, string>();
            dt.Add("txt", " notepad");
            dt.Add("docx", " MsWord");
            dt.Add(".CS", " CSharp");
            
            dt.Add("Aspx", " ActiveServerPagesExtension");

            //Accessing the Key
            Console.WriteLine("txt file opens with " + dt["txt"]);
       

            if (dt.ContainsKey("docx")) 
            {
                Console.WriteLine("docx files open with " + dt["docx"]);
            }
            dt[".cs"] = " C#";
            foreach (var kv in dt)
            {
                Console.WriteLine($"{kv.Key}{kv.Value}");
            }
        }
    }
}
