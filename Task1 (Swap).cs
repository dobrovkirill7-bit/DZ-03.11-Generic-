using System;
using System.Collections.Generic;
using System.Text;

namespace DZ_03._11__Generic_
{
    // Завдання 1 Створіть generic-версію методу Swap для обміну значеннями двох змінних.
    internal class Swap<T> where T : class, ISwap, new()
    {
        public void SwapNum(ref T num1, ref T num2)
        {
            T temp = num1;
            num1 = num2;
            num2 = temp;
        }
    }
}
