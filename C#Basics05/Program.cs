using C_Basics05.Enums;

namespace C_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            //Book book = new Book();
            //Console.WriteLine(book.Password); // Cant access the field due to its protection level(Private)

            #endregion

            #region Question 2 

            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock); // No compilation error because the field is internal and can be accessed within the same assembly.

            #endregion

            #region Question 3

            Book book = new Book();

            //Console.WriteLine(book.Title); // No compilation error because the field is public and can be accessed from anywhere.
            #endregion

            #region Question 4

            //Console.WriteLine(book.Genre);

            #endregion

            #region Question 5

            //Console.WriteLine((int)GenreEnum.Fictin);     
            //Console.WriteLine((int)GenreEnum.NonFiction); 
            //Console.WriteLine((int)GenreEnum.Science);



            #endregion

            #region Question 6

            //int genreNumber = 1;
            //GenreEnum genre = (GenreEnum)genreNumber;
            //Console.WriteLine(genre);

            #endregion

            #region Question 7

            //GenreEnum genre = GenreEnum.Fictin;
            //string genreName = genre.ToString();
            //Console.WriteLine(genreName);

            #endregion

            #region Question 8 

            //string genreText = "Science";
            //GenreEnum genre = (GenreEnum)Enum.Parse(typeof(GenreEnum), genreText);
            //Console.WriteLine(genre);

            #endregion

            #region Question 9 

            string genreText = "Mystery";

            if (Enum.TryParse<GenreEnum>(genreText, out GenreEnum parsedGenre))
            {
                Console.WriteLine(parsedGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre");


            }
            #endregion
        }
    }
    }
