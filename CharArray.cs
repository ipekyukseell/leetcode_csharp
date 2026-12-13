public class Solution
{
    public bool IsValid(string s)
    {
        if (s.Length % 2 == 1) return false;

        
        char[] expected = new char[s.Length / 2];
        int top = 0; 

        foreach (char c in s)
        {
            char closing;

            if (c == '(') closing = ')';
            else if (c == '[') closing = ']';
            else if (c == '{') closing = '}';
            else
            {
                
                if (top == 0 || expected[top - 1] != c) return false;
                top--;
                continue;
            }

            
            if (top == expected.Length) return false;

            expected[top] = closing; // Push
            top++;
        }

        return top == 0;
    }
}