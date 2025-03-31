using System;
using Denali;

namespace Fuji
{
    public class FujiLibrary
    {
        public bool Check(string str)
        {
            DenaliLibrary denali = new DenaliLibrary();
            return denali.Check(str) || str == "fuji";
        }
    }
}