namespace DZ_03._11__Generic_
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            var queue = new PriorityQueue<string, int>(); // create object queue class PriorityQueue with type var (var - thats type witch leaves choice for type of variable for compilator) Короче - компилятор сам решает тип данных
            queue.Enqueue("Миша", 30); // method Enqueue add element in queue with input priority
            queue.Enqueue("Маша", 29); 
            queue.Enqueue("Дима", 31);
            queue.Enqueue("Коля", 30);
            queue.Enqueue("Паша", 31);

            while (queue.TryPeek(out var name, out var age)) // trying return most small priotiry element of array
            {
                Console.WriteLine($"{name}, age {age}");
                break;
            }
        }
    }
}
