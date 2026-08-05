public class Solution {
    public bool IsAnagram(string s, string t) {

   if(s.Length==t.Length){
            char[] slova = new char[s.Length];
            int i = 0,j=0;
            foreach (char c in s)
            {
                slova[i] = c; i++;

            }
            
            
                int n = t.Length;
                for (i = 0; i < slova.Length; i++)
                    for (j = 0; j < n; j++)
                    {
                        if (slova[i] == t[j])
                        {
                           

                            t = t.Remove(j, 1);
                             n--;
                            break;
                           
                        }
                       




                    }
            
        

            if (t.Length == 0)
                return true;
   
            return false;
   }
   return false;
}}
