using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_HealthSystemsRealoaded_BenjaminMackey
{
    static class Extensions
    {

        /// <summary>
        /// Limits inputted value by lower and upper bounds   
        /// </summary>
        /// <param name="num"> Inputted Value </param>
        /// <param name="min"> Inclussive </param>
        /// <param name="max"> Inclussive </param>
        /// <returns> Clamped Value </returns>
        public static int Clamp(this int num,int min, int max )
        {
            if (num < min) return min;
            else if (num > max) return max;
            return num;
        }
        public static float Clamp(this float num,float min,float max)
        {
            if (num < min) return min;
            else if (num > max) return max;
            return num;
        }
        public static double Clamp(this double num,double min,double max)
        {
            if (num < min) return min;
            else if (num > max) return max;
            return num;
        }

    }
}
