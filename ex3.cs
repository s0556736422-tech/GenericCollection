using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerucCollection
{
    public class ex3
    {
        
        Stack<char> s1 = new Stack<char>();

        public  bool add(char c)
        {
            if (c == '[' || c == '{' || c == '(')
            {
                s1.Push(c);
                return true;
            }
            else
            {
                if (s1.Count != 0)
                {
                    if (s1.Peek() == '[' && c == ']' || s1.Peek() == '{' && c == '}' || s1.Peek() == '(' && c == ')')
                    {
                        s1.Pop();
                        return true;
                    }

                }
                return false;
            }


        }
    }
}
