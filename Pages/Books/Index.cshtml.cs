using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stetcu_DeliaVeronica_Lab2.Data;
using Stetcu_DeliaVeronica_Lab2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Stetcu_DeliaVeronica_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Stetcu_DeliaVeronica_Lab2.Data.Stetcu_DeliaVeronica_Lab2Context _context;

        public IndexModel(Stetcu_DeliaVeronica_Lab2.Data.Stetcu_DeliaVeronica_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .ToListAsync();
        }
    }
}