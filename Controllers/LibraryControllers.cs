using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    // ==========================================
    // HOME CONTROLLER
    // ==========================================
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    // ==========================================
    // DASHBOARD & HEALTH CONTROLLER
    // ==========================================
    public class DashboardController : Controller
    {
        private readonly LibraryDbContext _context;

        public DashboardController(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var booksWithAuthors = await (from b in _context.Books
                                          join a in _context.Authors on b.AuthorId equals a.AuthorId
                                          select new BookAuthorItemViewModel
                                          {
                                              BookId = b.BookId,
                                              Title = b.Title,
                                              Genre = b.Genre,
                                              PublicationYear = b.PublicationYear,
                                              ISBN = b.ISBN,
                                              Price = b.Price,
                                              CopiesAvailable = b.CopiesAvailable,
                                              AuthorId = a.AuthorId,
                                              AuthorName = a.Name,
                                              AuthorCountry = a.Country,
                                              AuthorEmail = a.Email
                                          }).ToListAsync();

            var allLoans = await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .OrderByDescending(l => l.BorrowDate)
                .ThenByDescending(l => l.LoanId)
                .ToListAsync();

            var activeLoans = allLoans.Where(l => l.Status != "Returned").ToList();
            var overdueLoans = activeLoans.Where(l => l.IsOverdue).ToList();

            var totalTitles = booksWithAuthors.Count;
            var genreBreakdown = booksWithAuthors
                .GroupBy(b => b.Genre)
                .Select(g => new GenreDistributionItem
                {
                    Genre = g.Key,
                    BookCount = g.Count(),
                    TotalCopies = g.Sum(x => x.CopiesAvailable),
                    Percentage = totalTitles > 0 ? (int)Math.Round(g.Count() * 100.0 / totalTitles) : 0
                })
                .OrderByDescending(g => g.BookCount)
                .ThenBy(g => g.Genre)
                .ToList();

            var recentLoans = allLoans.Take(5).Select(l => new LoanListItemViewModel
            {
                LoanId = l.LoanId,
                BookId = l.BookId,
                BookTitle = l.Book?.Title ?? "Unknown",
                BookGenre = l.Book?.Genre ?? "",
                AuthorName = l.Book?.Author?.Name ?? "",
                MemberId = l.MemberId,
                MemberName = l.Member?.FullName ?? "Unknown",
                MembershipCode = l.Member?.MembershipCode ?? "",
                MemberTier = l.Member?.Tier ?? "",
                BorrowDate = l.BorrowDate,
                DueDate = l.DueDate,
                ReturnDate = l.ReturnDate,
                Status = l.Status,
                IsOverdue = l.IsOverdue,
                DaysOverdue = l.DaysOverdue,
                EffectiveFine = l.EffectiveFine,
                Notes = l.Notes
            }).ToList();

            var model = new DashboardViewModel
            {
                TotalTitles = totalTitles,
                TotalCopiesAvailable = booksWithAuthors.Sum(b => b.CopiesAvailable),
                TotalCopiesOnLoan = activeLoans.Count,
                TotalAuthors = await _context.Authors.CountAsync(),
                TotalMembers = await _context.Members.CountAsync(m => m.IsActive),
                ActiveLoansCount = activeLoans.Count,
                OverdueLoansCount = overdueLoans.Count,
                TotalCatalogValue = booksWithAuthors.Sum(b => b.Price * Math.Max(b.CopiesAvailable, 1)),
                OutstandingFines = overdueLoans.Sum(l => l.EffectiveFine),
                GenreBreakdown = genreBreakdown,
                LowStockBooks = booksWithAuthors
                    .Where(b => b.CopiesAvailable <= 2)
                    .OrderBy(b => b.CopiesAvailable)
                    .ThenBy(b => b.Title)
                    .Take(5)
                    .ToList(),
                RecentLoans = recentLoans,
                FeaturedBooks = booksWithAuthors
                    .OrderByDescending(b => b.CopiesAvailable)
                    .ThenBy(b => b.Title)
                    .Take(4)
                    .ToList()
            };

            return View(model);
        }

        [HttpGet("/api/health")]
        public async Task<IActionResult> Health()
        {
            var books = await _context.Books.CountAsync();
            var authors = await _context.Authors.CountAsync();
            var members = await _context.Members.CountAsync();
            var activeLoans = await _context.Loans.CountAsync(l => l.Status != "Returned");

            return Ok(new
            {
                status = "ok",
                books,
                authors,
                members,
                activeLoans,
                timestamp = DateTime.UtcNow
            });
        }
    }

    // ==========================================
    // BOOKS CONTROLLER (LINQ INNER JOIN, SEARCH, FILTER, SORT, EXPORT)
    // ==========================================
    public class BooksController : Controller
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        private async Task<List<SelectListItem>> GetAuthorsSelectListAsync()
        {
            return await _context.Authors
                .OrderBy(a => a.Name)
                .Select(a => new SelectListItem
                {
                    Value = a.AuthorId.ToString(),
                    Text = string.IsNullOrEmpty(a.Country) ? a.Name : $"{a.Name} ({a.Country})"
                })
                .ToListAsync();
        }

        private async Task<List<SelectListItem>> GetActiveMembersSelectListAsync()
        {
            return await _context.Members
                .Where(m => m.IsActive)
                .OrderBy(m => m.FullName)
                .Select(m => new SelectListItem
                {
                    Value = m.MemberId.ToString(),
                    Text = $"{m.FullName} ({m.MembershipCode})"
                })
                .ToListAsync();
        }

        private async Task<List<string>> GetSuggestedGenresAsync()
        {
            return await _context.Books
                .Select(b => b.Genre)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();
        }

        private IQueryable<BookAuthorItemViewModel> BuildFilteredBooksQuery(
            string genre,
            int? publicationYear,
            string searchTerm,
            string availability,
            string sortBy)
        {
            var query = from b in _context.Books
                        join a in _context.Authors on b.AuthorId equals a.AuthorId
                        select new BookAuthorItemViewModel
                        {
                            BookId = b.BookId,
                            Title = b.Title,
                            Genre = b.Genre,
                            PublicationYear = b.PublicationYear,
                            ISBN = b.ISBN,
                            Price = b.Price,
                            CopiesAvailable = b.CopiesAvailable,
                            ActiveLoansCount = b.Loans.Count(l => l.Status != "Returned"),
                            AuthorId = a.AuthorId,
                            AuthorName = a.Name,
                            AuthorEmail = a.Email,
                            AuthorCountry = a.Country,
                            AuthorBio = a.Bio
                        };

            if (!string.IsNullOrWhiteSpace(genre))
            {
                var g = genre.Trim().ToLower();
                query = query.Where(item => item.Genre.ToLower() == g);
            }

            if (publicationYear.HasValue && publicationYear.Value > 0)
            {
                query = query.Where(item => item.PublicationYear == publicationYear.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToLower();
                query = query.Where(item =>
                    item.Title.ToLower().Contains(term) ||
                    item.AuthorName.ToLower().Contains(term) ||
                    item.Genre.ToLower().Contains(term) ||
                    (item.ISBN != null && item.ISBN.ToLower().Contains(term)));
            }

            switch (availability?.ToLowerInvariant())
            {
                case "in-stock":
                    query = query.Where(item => item.CopiesAvailable > 0);
                    break;
                case "low-stock":
                    query = query.Where(item => item.CopiesAvailable > 0 && item.CopiesAvailable <= 2);
                    break;
                case "out-of-stock":
                    query = query.Where(item => item.CopiesAvailable == 0);
                    break;
            }

            query = sortBy switch
            {
                "year-desc" => query.OrderByDescending(b => b.PublicationYear).ThenBy(b => b.Title),
                "price-asc" => query.OrderBy(b => b.Price).ThenBy(b => b.Title),
                "price-desc" => query.OrderByDescending(b => b.Price).ThenBy(b => b.Title),
                "stock-desc" => query.OrderByDescending(b => b.CopiesAvailable).ThenBy(b => b.Title),
                _ => query.OrderBy(b => b.Title)
            };

            return query;
        }

        // GET: Books
        public async Task<IActionResult> Index(
            string genre,
            int? publicationYear,
            string searchTerm,
            string availability = "all",
            string sortBy = "title")
        {
            var projectedBooks = await BuildFilteredBooksQuery(genre, publicationYear, searchTerm, availability, sortBy).ToListAsync();

            var availableGenres = await GetSuggestedGenresAsync();
            var availableYears = await _context.Books
                .Select(b => b.PublicationYear)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();

            var viewModel = new LibraryFilterViewModel
            {
                Genre = genre,
                PublicationYear = publicationYear,
                SearchTerm = searchTerm,
                Availability = availability,
                SortBy = sortBy,
                AvailableGenres = availableGenres,
                AvailableYears = availableYears,
                Books = projectedBooks,
                ActiveMembersList = await GetActiveMembersSelectListAsync(),
                TotalBooksCount = projectedBooks.Count,
                TotalCopiesAvailable = projectedBooks.Sum(b => b.CopiesAvailable),
                TotalAuthorsCount = await _context.Authors.CountAsync()
            };

            return View(viewModel);
        }

        // GET: Books/ExportCsv
        public async Task<IActionResult> ExportCsv(
            string genre,
            int? publicationYear,
            string searchTerm,
            string availability = "all",
            string sortBy = "title")
        {
            var books = await BuildFilteredBooksQuery(genre, publicationYear, searchTerm, availability, sortBy).ToListAsync();

            static string Escape(string value)
            {
                if (string.IsNullOrEmpty(value)) return "";
                // Neutralize CSV formula injection (CWE-1236) in spreadsheet applications
                if (value[0] == '=' || value[0] == '+' || value[0] == '-' || value[0] == '@' || value[0] == '\t' || value[0] == '\r')
                {
                    value = "'" + value;
                }
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            var sb = new StringBuilder();
            sb.AppendLine("BookId,Title,Author,Country,Genre,PublicationYear,ISBN,Price,CopiesAvailable,ActiveLoans");
            foreach (var b in books)
            {
                sb.AppendLine($"{b.BookId},{Escape(b.Title)},{Escape(b.AuthorName)},{Escape(b.AuthorCountry)},{Escape(b.Genre)},{b.PublicationYear},{Escape(b.ISBN)},{b.Price:F2},{b.CopiesAvailable},{b.ActiveLoansCount}");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"libramanagement-catalog-{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        // POST: Books/AdjustStock/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdjustStock(int id, int delta)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            var boundedDelta = Math.Clamp(delta, -10, 10);
            var nextCount = Math.Max(0, Math.Min(1000, book.CopiesAvailable + boundedDelta));
            book.CopiesAvailable = nextCount;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Updated '{book.Title}' stock to {book.CopiesAvailable} available cop{(book.CopiesAvailable == 1 ? "y" : "ies")}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var bookDetail = await (from b in _context.Books
                                    join a in _context.Authors on b.AuthorId equals a.AuthorId
                                    where b.BookId == id
                                    select new BookAuthorItemViewModel
                                    {
                                        BookId = b.BookId,
                                        Title = b.Title,
                                        Genre = b.Genre,
                                        PublicationYear = b.PublicationYear,
                                        ISBN = b.ISBN,
                                        Price = b.Price,
                                        CopiesAvailable = b.CopiesAvailable,
                                        ActiveLoansCount = b.Loans.Count(l => l.Status != "Returned"),
                                        AuthorId = a.AuthorId,
                                        AuthorName = a.Name,
                                        AuthorEmail = a.Email,
                                        AuthorCountry = a.Country,
                                        AuthorBio = a.Bio
                                    }).FirstOrDefaultAsync();

            if (bookDetail == null) return NotFound();

            ViewBag.RecentBookLoans = await _context.Loans
                .Include(l => l.Member)
                .Where(l => l.BookId == id)
                .OrderByDescending(l => l.BorrowDate)
                .Take(5)
                .ToListAsync();

            ViewBag.ActiveMembersList = await GetActiveMembersSelectListAsync();

            return View(bookDetail);
        }

        // GET: Books/Create
        public async Task<IActionResult> Create(int? authorId)
        {
            var model = new BookCreateViewModel
            {
                AuthorsList = await GetAuthorsSelectListAsync(),
                SuggestedGenres = await GetSuggestedGenresAsync(),
                PublicationYear = DateTime.UtcNow.Year,
                AuthorId = authorId ?? 0
            };

            return View(model);
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var book = new Book
                {
                    Title = model.Title?.Trim(),
                    Genre = model.Genre?.Trim(),
                    PublicationYear = model.PublicationYear,
                    ISBN = model.ISBN?.Trim(),
                    Price = model.Price,
                    CopiesAvailable = model.CopiesAvailable,
                    AuthorId = model.AuthorId
                };

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Book '{book.Title}' added to the catalog!";
                return RedirectToAction(nameof(Index));
            }

            model.AuthorsList = await GetAuthorsSelectListAsync();
            model.SuggestedGenres = await GetSuggestedGenresAsync();
            return View(model);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            var model = new BookEditViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                Genre = book.Genre,
                PublicationYear = book.PublicationYear,
                ISBN = book.ISBN,
                Price = book.Price,
                CopiesAvailable = book.CopiesAvailable,
                AuthorId = book.AuthorId,
                AuthorsList = await GetAuthorsSelectListAsync(),
                SuggestedGenres = await GetSuggestedGenresAsync()
            };

            return View(model);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookEditViewModel model)
        {
            if (id != model.BookId) return NotFound();

            if (ModelState.IsValid)
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null) return NotFound();

                book.Title = model.Title?.Trim();
                book.Genre = model.Genre?.Trim();
                book.PublicationYear = model.PublicationYear;
                book.ISBN = model.ISBN?.Trim();
                book.Price = model.Price;
                book.CopiesAvailable = model.CopiesAvailable;
                book.AuthorId = model.AuthorId;

                _context.Update(book);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Book '{book.Title}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            model.AuthorsList = await GetAuthorsSelectListAsync();
            model.SuggestedGenres = await GetSuggestedGenresAsync();
            return View(model);
        }

        // POST: Books/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Book '{book.Title}' was deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    // ==========================================
    // AUTHORS CONTROLLER
    // ==========================================
    public class AuthorsController : Controller
    {
        private readonly LibraryDbContext _context;

        public AuthorsController(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm, string country)
        {
            var query = _context.Authors
                .Include(a => a.Books)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(country))
            {
                var c = country.Trim().ToLower();
                query = query.Where(a => a.Country != null && a.Country.ToLower() == c);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(a =>
                    a.Name.ToLower().Contains(term) ||
                    (a.Country != null && a.Country.ToLower().Contains(term)) ||
                    (a.Email != null && a.Email.ToLower().Contains(term)));
            }

            var countries = await _context.Authors
                .Where(a => !string.IsNullOrEmpty(a.Country))
                .Select(a => a.Country)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var viewModel = new AuthorsIndexViewModel
            {
                SearchTerm = searchTerm,
                Country = country,
                AvailableCountries = countries,
                Authors = await query.OrderBy(a => a.Name).ToListAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(m => m.AuthorId == id);

            if (author == null) return NotFound();

            return View(author);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Bio,Email,Country")] Author author)
        {
            if (ModelState.IsValid)
            {
                _context.Authors.Add(author);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Author '{author.Name}' added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var author = await _context.Authors.FindAsync(id);
            if (author == null) return NotFound();

            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AuthorId,Name,Bio,Email,Country")] Author author)
        {
            if (id != author.AuthorId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(author);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Author '{author.Name}' updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Authors.Any(e => e.AuthorId == author.AuthorId))
                    {
                        return NotFound();
                    }
                    throw;
                }
            }
            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Author '{author.Name}' was deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }

    // ==========================================
    // MEMBERS CONTROLLER
    // ==========================================
    public class MembersController : Controller
    {
        private readonly LibraryDbContext _context;

        public MembersController(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm, string tier)
        {
            var query = _context.Members
                .Include(m => m.Loans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tier))
            {
                var t = tier.Trim().ToLower();
                query = query.Where(m => m.Tier.ToLower() == t);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(m =>
                    m.FullName.ToLower().Contains(term) ||
                    m.Email.ToLower().Contains(term) ||
                    m.MembershipCode.ToLower().Contains(term));
            }

            var model = new MembersIndexViewModel
            {
                SearchTerm = searchTerm,
                Tier = tier,
                Members = await query.OrderBy(m => m.FullName).ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members
                .Include(m => m.Loans)
                    .ThenInclude(l => l.Book)
                        .ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(m => m.MemberId == id);

            if (member == null) return NotFound();

            return View(member);
        }

        // GET: Members/ExportData/5 (Data portability JSON export)
        public async Task<IActionResult> ExportData(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members
                .Include(m => m.Loans)
                    .ThenInclude(l => l.Book)
                .FirstOrDefaultAsync(m => m.MemberId == id);

            if (member == null) return NotFound();

            var payload = new
            {
                exportedAtUtc = DateTime.UtcNow,
                member = new
                {
                    member.MemberId,
                    member.FullName,
                    member.Email,
                    member.Phone,
                    member.MembershipCode,
                    member.Tier,
                    member.JoinedDate,
                    member.IsActive
                },
                loans = member.Loans.OrderByDescending(l => l.BorrowDate).Select(l => new
                {
                    l.LoanId,
                    BookTitle = l.Book?.Title,
                    l.BorrowDate,
                    l.DueDate,
                    l.ReturnDate,
                    l.Status,
                    l.FineAmount,
                    l.Notes
                })
            };

            var json = System.Text.Json.JsonSerializer.Serialize(payload, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            return File(Encoding.UTF8.GetBytes(json), "application/json", $"member-{member.MembershipCode}-data.json");
        }

        public async Task<IActionResult> Create()
        {
            var nextNum = 1001 + await _context.Members.CountAsync();
            var member = new Member
            {
                MembershipCode = $"LIB-{nextNum}",
                JoinedDate = DateTime.UtcNow.Date,
                Tier = "Standard",
                IsActive = true
            };
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Email,Phone,MembershipCode,Tier,JoinedDate,IsActive")] Member member)
        {
            if (ModelState.IsValid)
            {
                member.FullName = member.FullName?.Trim();
                member.Email = member.Email?.Trim();
                member.MembershipCode = member.MembershipCode?.Trim().ToUpperInvariant();
                _context.Members.Add(member);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Member '{member.FullName}' ({member.MembershipCode}) registered!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MemberId,FullName,Email,Phone,MembershipCode,Tier,JoinedDate,IsActive")] Member member)
        {
            if (id != member.MemberId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(member);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Member '{member.FullName}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members
                .Include(m => m.Loans)
                .FirstOrDefaultAsync(m => m.MemberId == id);

            if (member != null)
            {
                // Restore stock for any active loans before deleting member
                foreach (var activeLoan in member.Loans.Where(l => l.Status != "Returned"))
                {
                    var book = await _context.Books.FindAsync(activeLoan.BookId);
                    if (book != null)
                    {
                        book.CopiesAvailable += 1;
                    }
                }

                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Member '{member.FullName}' removed.";
            }
            return RedirectToAction(nameof(Index));
        }
    }

    // ==========================================
    // LOANS & CIRCULATION CONTROLLER
    // ==========================================
    public class LoansController : Controller
    {
        private readonly LibraryDbContext _context;

        public LoansController(LibraryDbContext context)
        {
            _context = context;
        }

        private async Task<List<SelectListItem>> GetAvailableBooksSelectListAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Where(b => b.CopiesAvailable > 0)
                .OrderBy(b => b.Title)
                .Select(b => new SelectListItem
                {
                    Value = b.BookId.ToString(),
                    Text = $"{b.Title} — {b.Author.Name} ({b.CopiesAvailable} avail.)"
                })
                .ToListAsync();
        }

        private async Task<List<SelectListItem>> GetActiveMembersSelectListAsync()
        {
            return await _context.Members
                .Where(m => m.IsActive)
                .OrderBy(m => m.FullName)
                .Select(m => new SelectListItem
                {
                    Value = m.MemberId.ToString(),
                    Text = $"{m.FullName} ({m.MembershipCode} • {m.Tier})"
                })
                .ToListAsync();
        }

        public async Task<IActionResult> Index(string statusFilter = "all", string searchTerm = null)
        {
            var allLoans = await _context.Loans
                .Include(l => l.Book)
                    .ThenInclude(b => b.Author)
                .Include(l => l.Member)
                .OrderByDescending(l => l.BorrowDate)
                .ThenByDescending(l => l.LoanId)
                .ToListAsync();

            var items = allLoans.Select(l => new LoanListItemViewModel
            {
                LoanId = l.LoanId,
                BookId = l.BookId,
                BookTitle = l.Book?.Title ?? "Unknown",
                BookGenre = l.Book?.Genre ?? "",
                AuthorName = l.Book?.Author?.Name ?? "",
                MemberId = l.MemberId,
                MemberName = l.Member?.FullName ?? "Unknown",
                MembershipCode = l.Member?.MembershipCode ?? "",
                MemberTier = l.Member?.Tier ?? "",
                BorrowDate = l.BorrowDate,
                DueDate = l.DueDate,
                ReturnDate = l.ReturnDate,
                Status = l.Status,
                IsOverdue = l.IsOverdue,
                DaysOverdue = l.DaysOverdue,
                EffectiveFine = l.EffectiveFine,
                Notes = l.Notes
            }).ToList();

            var activeCount = items.Count(i => i.Status != "Returned");
            var overdueCount = items.Count(i => i.IsOverdue);
            var returnedCount = items.Count(i => i.Status == "Returned");
            var pendingFines = items.Where(i => i.Status != "Returned").Sum(i => i.EffectiveFine);

            var filtered = items.AsEnumerable();
            switch (statusFilter?.ToLowerInvariant())
            {
                case "active":
                    filtered = filtered.Where(i => i.Status != "Returned");
                    break;
                case "overdue":
                    filtered = filtered.Where(i => i.IsOverdue);
                    break;
                case "returned":
                    filtered = filtered.Where(i => i.Status == "Returned");
                    break;
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLowerInvariant();
                filtered = filtered.Where(i =>
                    i.BookTitle.ToLowerInvariant().Contains(term) ||
                    i.MemberName.ToLowerInvariant().Contains(term) ||
                    i.MembershipCode.ToLowerInvariant().Contains(term) ||
                    i.AuthorName.ToLowerInvariant().Contains(term));
            }

            var model = new LoansIndexViewModel
            {
                StatusFilter = statusFilter,
                SearchTerm = searchTerm,
                Loans = filtered.ToList(),
                ActiveCount = activeCount,
                OverdueCount = overdueCount,
                ReturnedCount = returnedCount,
                TotalPendingFines = pendingFines
            };

            return View(model);
        }

        public async Task<IActionResult> Create(int? bookId, int? memberId)
        {
            var model = new LoanCreateViewModel
            {
                BookId = bookId ?? 0,
                MemberId = memberId ?? 0,
                LoanDays = 14,
                AvailableBooksList = await GetAvailableBooksSelectListAsync(),
                ActiveMembersList = await GetActiveMembersSelectListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoanCreateViewModel model)
        {
            var book = await _context.Books.FindAsync(model.BookId);
            var member = await _context.Members.FindAsync(model.MemberId);

            if (book == null)
            {
                ModelState.AddModelError("BookId", "Selected book does not exist.");
            }
            else if (book.CopiesAvailable <= 0)
            {
                ModelState.AddModelError("BookId", $"'{book.Title}' currently has 0 copies available.");
            }

            if (member == null || !member.IsActive)
            {
                ModelState.AddModelError("MemberId", "Please select an active library member.");
            }

            if (ModelState.IsValid && book != null && member != null)
            {
                var today = DateTime.UtcNow.Date;
                var loan = new Loan
                {
                    BookId = book.BookId,
                    MemberId = member.MemberId,
                    BorrowDate = today,
                    DueDate = today.AddDays(model.LoanDays),
                    Status = "Active",
                    Notes = model.Notes?.Trim()
                };

                book.CopiesAvailable -= 1;
                _context.Loans.Add(loan);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Issued '{book.Title}' to {member.FullName} (due {loan.DueDate:MMM dd, yyyy}).";
                return RedirectToAction(nameof(Index));
            }

            model.AvailableBooksList = await GetAvailableBooksSelectListAsync();
            model.ActiveMembersList = await GetActiveMembersSelectListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickBorrow(int bookId, int memberId, int loanDays = 14, string notes = null)
        {
            var book = await _context.Books.FindAsync(bookId);
            var member = await _context.Members.FindAsync(memberId);

            if (book == null || member == null || !member.IsActive)
            {
                TempData["ErrorMessage"] = "Please select a valid book and active member.";
                return RedirectToAction("Index", "Books");
            }

            if (book.CopiesAvailable <= 0)
            {
                TempData["ErrorMessage"] = $"No copies of '{book.Title}' are currently available.";
                return RedirectToAction("Index", "Books");
            }

            loanDays = Math.Clamp(loanDays, 1, 90);
            var today = DateTime.UtcNow.Date;

            var loan = new Loan
            {
                BookId = book.BookId,
                MemberId = member.MemberId,
                BorrowDate = today,
                DueDate = today.AddDays(loanDays),
                Status = "Active",
                Notes = notes?.Trim()
            };

            book.CopiesAvailable -= 1;
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Issued '{book.Title}' to {member.FullName} for {loanDays} days.";
            return RedirectToAction("Index", "Books");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.LoanId == id);

            if (loan == null) return NotFound();

            if (loan.Status != "Returned")
            {
                var today = DateTime.UtcNow.Date;
                loan.FineAmount = loan.IsOverdue ? loan.DaysOverdue * 0.50m : 0m;
                loan.ReturnDate = today;
                loan.Status = "Returned";

                if (loan.Book != null)
                {
                    loan.Book.CopiesAvailable += 1;
                }

                await _context.SaveChangesAsync();

                var fineNote = loan.FineAmount > 0 ? $" (Late fine: ${loan.FineAmount:F2})" : "";
                TempData["SuccessMessage"] = $"Returned '{loan.Book?.Title}' from {loan.Member?.FullName}.{fineNote}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(int id, int extraDays = 7)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.LoanId == id);

            if (loan == null) return NotFound();

            if (loan.Status != "Returned")
            {
                var baseDate = loan.DueDate.Date < DateTime.UtcNow.Date ? DateTime.UtcNow.Date : loan.DueDate.Date;
                loan.DueDate = baseDate.AddDays(Math.Clamp(extraDays, 1, 30));
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Renewed '{loan.Book?.Title}' — new due date is {loan.DueDate:MMM dd, yyyy}.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan != null)
            {
                if (loan.Status != "Returned")
                {
                    var book = await _context.Books.FindAsync(loan.BookId);
                    if (book != null)
                    {
                        book.CopiesAvailable += 1;
                    }
                }

                _context.Loans.Remove(loan);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Loan record deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
