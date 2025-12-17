using Bosancu_Tudor_Ilie_Lab2.Models;
using System.Collections.Generic;

namespace Bosancu_Tudor_Ilie_Lab2.Models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}

