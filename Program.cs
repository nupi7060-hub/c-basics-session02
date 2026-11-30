
namespace abb
{

    internal class program
    {

        static void Main(String[] args)
            
        {
            #region Questions1
            //Create a Book class with a Title (string) and Pages (int).
            //Create a Book object and store it in a variable of type object. Print it.
            #endregion
            Book myBook = new Book();
            myBook.Title = "Clean Code";
            myBook.Pages = 464;
            Object bookobj = myBook;
            Console.WriteLine(bookobj);
            #region Questions2
            //Using the Book class above, print the result of calling
            //ToString(), Equals() (compare book with itself), GetHashCode(), and GetType() on book.
            #endregion
            Console.WriteLine(myBook.ToString());
            Console.WriteLine(myBook.GetHashCode());   
            Console.WriteLine(myBook.Equals(myBook));
            Console.WriteLine(myBook.GetType());
            #region Questionse3
            //Write code that divides 10 by 0 inside a try block, catches the exception,
            //prints "Cannot divide by zero", and then prints "Done" in a finally block
            #endregion
            try
            {
                int x = 10;
                int y = x / 0;
            }
            catch (Exception e)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }
            #region Questionse4
            //Declare an int pages = 300; then store it in a double variable without using a cast.
            #endregion
            int pages = 300;
            double doublepages = pages;
            Console.WriteLine(doublepages);
            #region Questionse5
            //Declare a double price = 49.99; then convert it into an int using a cast.

            #endregion
            double price = 49.99;
            int intprice=(int)price;
            Console.WriteLine(intprice);
            #region Questionse6
            //Given string pagesText = "464";, convert it into an int using the Convert class.
            #endregion
            string pagestaxt = "464";
            int page=Convert.ToInt32(pagestaxt);
            Console.WriteLine(page);
            #region Questionse7
            //Given string yearText = "2023";, convert it using int.Parse(). Then given string
            //badText = "abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.
            #endregion
            string yearText = "2023";
            int year = int.Parse(yearText);
            Console.WriteLine(year);
            string badText = "abc";
            bool z=int.TryParse(badText, out int result);
            if (!z) 
            {
                Console.WriteLine("Invalid number");
            }
            #region Questionse8
            //Given int pages = 464;, convert it into a string using ToString()
            //and print its type using GetType() to prove it's now a string.
            #endregion
            int pagesvalue = 464;
            string pagesx= pagesvalue.ToString();
            Console.WriteLine(pagesx);
            Console.WriteLine(pagesx.GetType());
            #region Questionse9
            //Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.
            #endregion
            int copies = 100;
            object boxedCopies = copies;
            int unboxedCopies = (int)boxedCopies;

            Console.WriteLine(boxedCopies);
            Console.WriteLine(unboxedCopies);


        }

    }
        class Book
             {
                public string Title {  get; set; }
                public int Pages { get; set; }     
                
             }

        }

    




