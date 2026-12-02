namespace C_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            Book book = new Book();
            Console.WriteLine(book.Password); // Cant access the field due to its protection level(Private)

            #endregion

        }
    }
}
