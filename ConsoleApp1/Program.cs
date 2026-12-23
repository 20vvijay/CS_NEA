namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string hand = Console.ReadLine();
            Hand l = new Hand();
            l.thumb = hand;

            Hello(l);
        }

        static int Hello(Hand h)
        {
            Console.WriteLine($"Hello, {h.thumb}!");
            return 0;
        }

        public class Hand
        {
            public string thumb;
        }
    }
}
