using System;

namespace Fuji
{
    public class FujiLibrary
    {
        public bool Check(string str)
        {
            // Direct check without dependency on DenaliLibrary
            return str == "fuji";
        }
    }
}