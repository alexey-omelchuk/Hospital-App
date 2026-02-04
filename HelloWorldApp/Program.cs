internal class Program
{
    public static List<string> nationalities = new List<string>();
    static void initList()
    {
        nationalities = new List<string>()
         {
             "Italian",
             "Austrian",
             "Brazilian",
         };
    }
    static void Main(string[] args)
    {
        initList();
        nationalities.Sort();
        foreach (string nationality in nationalities)
        {
            Console.WriteLine(nationality);
        }
    }
}
