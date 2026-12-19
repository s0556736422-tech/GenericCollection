using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerucCollection
{
    public class ex2
    {
        public static string reve(string s)
        {
            Stack<char> temp = new Stack<char>();
            for(int i=0; i<s.Length;i++)
            {
                temp.Push(s[i]);
            }
            s = "";
            while(temp.Count > 0)
            {
                s+=temp.Pop();
            }
            return s;
        }
    }
}
