using System;
using System.Collections.Generic;

namespace PriorityOperation
{
    class Priority
    {
        // priority 
        public int GetPriority(string op)
        {
            if (op == "*" || op == "/")
                return 2;
            if (op == "+" || op == "-")
                return 1;
            return 0;
        }

       
        public bool IsOperator(string str) 
        {
            return str == "+" || str == "-" || str == "*" || str == "/";
        }

        
        public int GetHighestPriorityIndex(List<string> tokens)
        {
            int HigherPriority = 0;
            int index = -1;

            for (int i = 0; i < tokens.Count; i++)
            {
                if (IsOperator(tokens[i]))
                {
                    int currentPrecedence = GetPriority(tokens[i]);
                    if (currentPrecedence > HigherPriority)
                    {
                        HigherPriority = currentPrecedence;
                        index = i;
                    }
                }
            }

            return index; 
        }
    }
}