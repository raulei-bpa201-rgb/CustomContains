using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace customContains
{
    public static class CustomContains
    {
        public static bool customContains(string cumle, string finding)
        {
            cumle = cumle.ToLower();
            finding = finding.ToLower();
            for (int i = 0; i < cumle.Length; i++)
            {
                if (cumle[i] == finding[0])
                {
                    bool lamp = true;
                    int index = i + 1;
                    for (int j = 1; j < finding.Length; j++)
                    {
                        if (finding[j] != cumle[index])
                        {
                            lamp = false;
                            break;
                        }
                        index++;
                    }
                    if (lamp)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
