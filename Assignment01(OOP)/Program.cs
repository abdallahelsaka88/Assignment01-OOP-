namespace Assignment01_OOP_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            /*
             * Struct: (Value Type)
             * Stored in stack memory.
             * Copies The Data
             * Not Supported Inheritance
             * The Default Constructor Always exists, cannot be removed
             * The Struct Cannot Be Null
             * Best For Small Data Structures That Contain Only Data That Is Not Intended To Be Modified After Creation
             * 
             ------------------------------------------------------

            * Class: (Reference Type)
            * Stored in Heap Memory.
            * Supports Inheritance
            * The Default CTOR Provided If None Is Defined
            * Can Be Null
            * Best For Complex Data Structures That Contain Both Data And Behavior, And That May Need To Be Modified After Creation
            * 
                                     
             
             */


            #endregion


            #region Q02

            /*
             * Public: Accessible From Anywhere
             * Private: Accessible Only Within The Same Class Or Struct
             
             
             
             */

            #endregion


            #region Q03

            /*
             * 
             * Create A Class Library Project In Visual Studio
             * Write Any Thing You Want In It And You Want
             * To Use It Again In Another Project You Need To Add Reference To It
             * Build Your Class Library Project To Generate The DLL File
             * Import The DLL File In Your New Project To Use The Functionality Of Your Class Library
             * 
             
             
             
             */

            #endregion



            #region Q04

            /*
             * Class Library:A Class Library Is A Collection Of
             * Classes, Interfaces, And Other Types That Are Compiled Into A DLL (Dynamic Link Library) File. It Provides Reusable Code 
             * That Can Be Used Across Multiple Projects.
             ------------------------
            --We Use Class Library For:
            1-Reusabiblity
            2-Organization
            3-TeamWork
            4-Maintainance

             
             
             */
            #endregion




            #region Q05

            Ticket ticket = new Ticket("Inception", TicketType.Standard, new Seat('A', 1), 50);

            Seat seat1 = new Seat('B', 5);
            ticket.PrintTicket();
            #endregion

        }
    }
}
