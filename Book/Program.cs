namespace Book
{
    #region q1
    public class Book
    {
        public string Title { get; set; }
        public int Pages { get; set; }
    } 
    #endregion
    class Program
    {
        static void Main(string[] args)
        {
            #region q2
            //q2
            object Book = new Book
            {
                Title = "book C#",
                //  Pages = "464"
            };
            object book = new Book();

            Console.WriteLine(book);

            Console.WriteLine(book.ToString());

            Console.WriteLine(book.Equals(book));

            Console.WriteLine(book.GetHashCode());

            Console.WriteLine(book.GetType()); 
            #endregion

            #region q3
            // Q3

            // Compile-time error
            //error: Cannot implicitly convert type 'string' to 'int'
            // int pages = "464"

            // Fixed
            int pages = 464;

            Console.WriteLine(pages); 
            #endregion

            #region q4
            //q4

            try
            {
                int x = 10;
                int y = 0;
                int result = x / y;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            } 
            #endregion

            #region q5
            //q5
            pages = 300;
            double doublePages = pages;
            Console.WriteLine(doublePages); 
            #endregion

            #region q6
            //q6
            double price = 49.99;
            int intPrice = (int)price;
            Console.WriteLine(intPrice); 
            #endregion

            #region q7
            //q7
            string pagesText = "464";
            int convertedPages = Convert.ToInt32(pagesText);
            Console.WriteLine(convertedPages); 
            #endregion

            #region q8
            //q8
            string yearText = "2023";
            int parsedYear = int.Parse(yearText);

            string badText = "abc";
            if (!int.TryParse(badText, out int parsedBadText))
            {
                Console.WriteLine("Invalid number");
            } 
            #endregion

            #region q9
            //q10
            int Pages = 464;
            string stringPages = pages.ToString();
            Console.WriteLine(stringPages.GetType());

            #endregion

        }
    }
}

