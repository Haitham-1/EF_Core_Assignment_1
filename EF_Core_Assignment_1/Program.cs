using EF_Core_Assignment_1;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var dbcontext = new ApplicationDbContext())
            {
        

                dbcontext.SaveChangesAsync();
            }

            
        }
    }
}
