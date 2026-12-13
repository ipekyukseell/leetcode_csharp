using System.Collections.Generic;

public class Solution
{
    public bool IsValid(string s)
    {
       
        if (s.Length % 2 == 1) return false;

        Stack<char> stack = new Stack<char>();

        foreach (char c in s)
        {
            
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
                continue;
            }

            
            if (stack.Count == 0) return false;

            char top = stack.Pop();

            
            if (c == ')' && top != '(') return false;
            if (c == ']' && top != '[') return false;
            if (c == '}' && top != '{') return false;
        }

        
        return stack.Count == 0;
    }
}