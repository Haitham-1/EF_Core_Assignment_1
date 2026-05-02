using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EF_Core_Assignment_1
{
    internal class book
    {
        public int Id { get; set; }
        public string ISBN_numberme { get; set; }
        public decimal price { get; set; }
        public int number_of_pages { get; set; }
        public DateTime Publication_year { get; set; }
        public bool instok {  get; set; }

        
      

    }
}
