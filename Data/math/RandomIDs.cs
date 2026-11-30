using System;
using System.Collections.Generic;
using System.Text;

namespace GHVRQ_Save_Manager.Data.math
{
    internal static class RandomIDs
    {
        static Random rdm = new();
        static long min = 1000000000;
        static long max = 9999999999;

        public static long[] AllItemsIDs = [];

        public static long GetRandomID()
        {
            bool isNegative = rdm.Next(0, 1) == 1;
            long res = isNegative ? -rdm.NextInt64(min, max) : rdm.NextInt64(min, max);

            while (AllItemsIDs.Contains(res))
            {
                res = isNegative ? -rdm.NextInt64(min, max) : rdm.NextInt64(min, max);
            }

            AllItemsIDs = [..AllItemsIDs, res];
            return res;

        }
    }
}
