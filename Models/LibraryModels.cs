using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagementSystem.Models
{
    // ==========================================
    // RELATIONAL ENTITY MODELS
    // ==========================================

    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
        [Display(Name = "Author Name")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Biography cannot exceed 500 characters.")]
        [Display(Name = "Biography")]
        public string Bio { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(50)]
        [Display(Name = "Country")]
        public string Country { get; set; }

        // Navigation property for relational one-to-many relationship
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(50, ErrorMessage = "Genre cannot exceed 50 characters.")]
        [Display(Name = "Genre")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Publication year is required.")]
        [Range(1000, 2100, ErrorMessage = "Please enter a valid publication year between 1000 and 2100.")]
        [Display(Name = "Publication Year")]
        public int PublicationYear { get; set; }

        [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters.")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Range(0, 9999.99, ErrorMessage = "Price must be between 0 and 9999.99.")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Price ($)")]
        public decimal Price { get; set; }

        [Range(0, 1000, ErrorMessage = "Copies available must be non-negative.")]
        [Display(Name = "Copies Available")]
        public int CopiesAvailable { get; set; } = 1;

        // Relational Foreign Key
        [Required(ErrorMessage = "Please select an author.")]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }

        // Navigation properties
        [ForeignKey("AuthorId")]
        public virtual Author Author { get; set; }

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }

    public class Member
    {
        [Key]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [StringLength(120)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(30)]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Membership code is required.")]
        [StringLength(20)]
        [Display(Name = "Membership ID")]
        public string MembershipCode { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Membership Tier")]
        public string Tier { get; set; } = "Standard";

        [Display(Name = "Joined Date")]
        [DataType(DataType.Date)]
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow.Date;

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }

    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        [Required(ErrorMessage = "Please select a book.")]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Please select a member.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required]
        [Display(Name = "Borrow Date")]
        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; } = DateTime.UtcNow.Date;

        [Required]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.UtcNow.Date.AddDays(14);

        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Active"; // Active, Returned

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Late Fine ($)")]
        public decimal FineAmount { get; set; } = 0m;

        [StringLength(250)]
        [Display(Name = "Notes")]
        public string Notes { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("MemberId")]
        public virtual Member Member { get; set; }

        [NotMapped]
        public bool IsOverdue => ReturnDate == null && DueDate.Date < DateTime.UtcNow.Date;

        [NotMapped]
        public int DaysOverdue => IsOverdue ? (int)(DateTime.UtcNow.Date - DueDate.Date).TotalDays : 0;

        [NotMapped]
        public decimal EffectiveFine => ReturnDate.HasValue
            ? FineAmount
            : (IsOverdue ? DaysOverdue * 0.50m : 0m);
    }

    public class ErrorViewModel
    {
        public string RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

namespace LibraryManagementSystem.ViewModels
{
    // ==========================================
    // STRONGLY TYPED VIEWMODELS
    // ==========================================

    public class BookAuthorItemViewModel
    {
        public int BookId { get; set; }

        [Display(Name = "Title")]
        public string Title { get; set; }

        [Display(Name = "Genre")]
        public string Genre { get; set; }

        [Display(Name = "Publication Year")]
        public int PublicationYear { get; set; }

        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Display(Name = "Price")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Price { get; set; }

        [Display(Name = "Copies Available")]
        public int CopiesAvailable { get; set; }

        public int ActiveLoansCount { get; set; }

        // Relational Author fields
        public int AuthorId { get; set; }

        [Display(Name = "Author")]
        public string AuthorName { get; set; }

        [Display(Name = "Author Email")]
        public string AuthorEmail { get; set; }

        [Display(Name = "Author Country")]
        public string AuthorCountry { get; set; }

        [Display(Name = "Author Bio")]
        public string AuthorBio { get; set; }
    }

    public class LibraryFilterViewModel
    {
        public string Genre { get; set; }
        public int? PublicationYear { get; set; }
        public string SearchTerm { get; set; }
        public string Availability { get; set; } // all, in-stock, low-stock, out-of-stock
        public string SortBy { get; set; } = "title"; // title, year-desc, price-asc, price-desc, stock-desc

        public List<string> AvailableGenres { get; set; } = new List<string>();
        public List<int> AvailableYears { get; set; } = new List<int>();

        public List<BookAuthorItemViewModel> Books { get; set; } = new List<BookAuthorItemViewModel>();
        public IEnumerable<SelectListItem> ActiveMembersList { get; set; } = new List<SelectListItem>();

        public int TotalBooksCount { get; set; }
        public int TotalCopiesAvailable { get; set; }
        public int TotalAuthorsCount { get; set; }
        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(Genre) ||
            PublicationYear.HasValue ||
            !string.IsNullOrWhiteSpace(SearchTerm) ||
            (!string.IsNullOrWhiteSpace(Availability) && Availability != "all");
    }

    public class BookCreateViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(50)]
        [Display(Name = "Genre")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Publication year is required.")]
        [Range(1000, 2100, ErrorMessage = "Enter a valid year between 1000 and 2100.")]
        [Display(Name = "Publication Year")]
        public int PublicationYear { get; set; } = DateTime.UtcNow.Year;

        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Range(0, 9999.99, ErrorMessage = "Price must be between 0 and 9999.99.")]
        [Display(Name = "Price ($)")]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Copies Available")]
        public int CopiesAvailable { get; set; } = 1;

        [Required(ErrorMessage = "Please select an author.")]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }

        public IEnumerable<SelectListItem> AuthorsList { get; set; } = new List<SelectListItem>();
        public List<string> SuggestedGenres { get; set; } = new List<string>();
    }

    public class BookEditViewModel : BookCreateViewModel
    {
        public int BookId { get; set; }
    }

    public class LoanListItemViewModel
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookGenre { get; set; }
        public string AuthorName { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string MembershipCode { get; set; }
        public string MemberTier { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
        public bool IsOverdue { get; set; }
        public int DaysOverdue { get; set; }
        public decimal EffectiveFine { get; set; }
        public string Notes { get; set; }
    }

    public class LoansIndexViewModel
    {
        public string StatusFilter { get; set; } = "all"; // all, active, overdue, returned
        public string SearchTerm { get; set; }
        public List<LoanListItemViewModel> Loans { get; set; } = new List<LoanListItemViewModel>();

        public int ActiveCount { get; set; }
        public int OverdueCount { get; set; }
        public int ReturnedCount { get; set; }
        public decimal TotalPendingFines { get; set; }
    }

    public class LoanCreateViewModel
    {
        [Required(ErrorMessage = "Please select a book.")]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Please select a member.")]
        [Display(Name = "Library Member")]
        public int MemberId { get; set; }

        [Range(1, 90, ErrorMessage = "Loan duration must be between 1 and 90 days.")]
        [Display(Name = "Loan Duration (Days)")]
        public int LoanDays { get; set; } = 14;

        [StringLength(250)]
        [Display(Name = "Notes (Optional)")]
        public string Notes { get; set; }

        public IEnumerable<SelectListItem> AvailableBooksList { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> ActiveMembersList { get; set; } = new List<SelectListItem>();
    }

    public class GenreDistributionItem
    {
        public string Genre { get; set; }
        public int BookCount { get; set; }
        public int TotalCopies { get; set; }
        public int Percentage { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalTitles { get; set; }
        public int TotalCopiesAvailable { get; set; }
        public int TotalCopiesOnLoan { get; set; }
        public int TotalAuthors { get; set; }
        public int TotalMembers { get; set; }
        public int ActiveLoansCount { get; set; }
        public int OverdueLoansCount { get; set; }
        public decimal TotalCatalogValue { get; set; }
        public decimal OutstandingFines { get; set; }

        public List<GenreDistributionItem> GenreBreakdown { get; set; } = new List<GenreDistributionItem>();
        public List<BookAuthorItemViewModel> LowStockBooks { get; set; } = new List<BookAuthorItemViewModel>();
        public List<LoanListItemViewModel> RecentLoans { get; set; } = new List<LoanListItemViewModel>();
        public List<BookAuthorItemViewModel> FeaturedBooks { get; set; } = new List<BookAuthorItemViewModel>();
    }

    public class AuthorsIndexViewModel
    {
        public string SearchTerm { get; set; }
        public string Country { get; set; }
        public List<string> AvailableCountries { get; set; } = new List<string>();
        public List<Models.Author> Authors { get; set; } = new List<Models.Author>();
    }

    public class MembersIndexViewModel
    {
        public string SearchTerm { get; set; }
        public string Tier { get; set; }
        public List<Models.Member> Members { get; set; } = new List<Models.Member>();
    }
}
