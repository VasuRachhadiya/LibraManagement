using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    // ==========================================
    // DATABASE CONTEXT
    // ==========================================

    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>().ToTable("Authors");
            modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<Member>().ToTable("Members");
            modelBuilder.Entity<Loan>().ToTable("Loans");

            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(a => a.AuthorId);
                entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Bio).HasMaxLength(500);
                entity.Property(a => a.Email).HasMaxLength(100);
                entity.Property(a => a.Country).HasMaxLength(50);
            });

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.BookId);
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
                entity.Property(b => b.Genre).IsRequired().HasMaxLength(50);
                entity.Property(b => b.PublicationYear).IsRequired();
                entity.Property(b => b.ISBN).HasMaxLength(20);
                entity.Property(b => b.Price).HasColumnType("decimal(18,2)");

                entity.HasOne(b => b.Author)
                      .WithMany(a => a.Books)
                      .HasForeignKey(b => b.AuthorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(m => m.MemberId);
                entity.Property(m => m.FullName).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Email).IsRequired().HasMaxLength(120);
                entity.Property(m => m.Phone).HasMaxLength(30);
                entity.Property(m => m.MembershipCode).IsRequired().HasMaxLength(20);
                entity.Property(m => m.Tier).IsRequired().HasMaxLength(30);
            });

            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(l => l.LoanId);
                entity.Property(l => l.Status).IsRequired().HasMaxLength(20);
                entity.Property(l => l.FineAmount).HasColumnType("decimal(18,2)");
                entity.Property(l => l.Notes).HasMaxLength(250);

                entity.HasOne(l => l.Book)
                      .WithMany(b => b.Loans)
                      .HasForeignKey(l => l.BookId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.Member)
                      .WithMany(m => m.Loans)
                      .HasForeignKey(l => l.MemberId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }

    // ==========================================
    // DATABASE INITIALIZER & SCHEMA UPGRADER
    // ==========================================

    public static class DbInitializer
    {
        public static void Initialize(LibraryDbContext context)
        {
            context.Database.EnsureCreated();
            EnsureNewTablesExist(context);

            // Seed Authors & Books if empty
            if (!context.Books.Any())
            {
                SeedCatalog(context);
            }

            // Seed Members & Loans if empty
            if (!context.Members.Any())
            {
                SeedMembersAndLoans(context);
            }
        }

        /// <summary>
        /// Safely upgrades an existing SQLite database created before Members/Loans were added.
        /// </summary>
        private static void EnsureNewTablesExist(LibraryDbContext context)
        {
            var conn = context.Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose)
            {
                conn.Open();
            }

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Members (
                        MemberId INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Email TEXT NOT NULL,
                        Phone TEXT NULL,
                        MembershipCode TEXT NOT NULL,
                        Tier TEXT NOT NULL,
                        JoinedDate TEXT NOT NULL,
                        IsActive INTEGER NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Loans (
                        LoanId INTEGER PRIMARY KEY AUTOINCREMENT,
                        BookId INTEGER NOT NULL,
                        MemberId INTEGER NOT NULL,
                        BorrowDate TEXT NOT NULL,
                        DueDate TEXT NOT NULL,
                        ReturnDate TEXT NULL,
                        Status TEXT NOT NULL,
                        FineAmount TEXT NOT NULL DEFAULT '0',
                        Notes TEXT NULL,
                        FOREIGN KEY (BookId) REFERENCES Books (BookId) ON DELETE CASCADE,
                        FOREIGN KEY (MemberId) REFERENCES Members (MemberId) ON DELETE CASCADE
                    );";
                cmd.ExecuteNonQuery();
            }
            finally
            {
                if (shouldClose)
                {
                    conn.Close();
                }
            }
        }

        private static void SeedCatalog(LibraryDbContext context)
        {
            var authors = new List<Author>
            {
                new Author
                {
                    Name = "George Orwell",
                    Email = "orwell@classicauthors.org",
                    Country = "United Kingdom",
                    Bio = "English novelist, essayist, journalist, and critic known for sharp social commentary and opposition to totalitarianism."
                },
                new Author
                {
                    Name = "Jane Austen",
                    Email = "austen@classicauthors.org",
                    Country = "United Kingdom",
                    Bio = "English novelist known primarily for her six major novels interpreting and critiquing British gentry life."
                },
                new Author
                {
                    Name = "Frank Herbert",
                    Email = "herbert@scifiwriters.org",
                    Country = "United States",
                    Bio = "American science fiction author best known for the masterpiece epic Dune."
                },
                new Author
                {
                    Name = "J.R.R. Tolkien",
                    Email = "tolkien@oxfordfellows.org",
                    Country = "United Kingdom",
                    Bio = "English writer, poet, philologist, and academic best known for creating Middle-earth."
                },
                new Author
                {
                    Name = "Gabriel García Márquez",
                    Email = "gabriel@macondo.org",
                    Country = "Colombia",
                    Bio = "Colombian novelist, Nobel laureate, and pioneer of magical realism in modern literature."
                },
                new Author
                {
                    Name = "Agatha Christie",
                    Email = "christie@detectivepress.org",
                    Country = "United Kingdom",
                    Bio = "English mystery author dubbed the 'Queen of Crime', renowned for Hercule Poirot and Miss Marple."
                },
                new Author
                {
                    Name = "Isaac Asimov",
                    Email = "asimov@scificlassics.org",
                    Country = "United States",
                    Bio = "American author and professor of biochemistry, celebrated master of hard science fiction."
                },
                new Author
                {
                    Name = "Yuval Noah Harari",
                    Email = "harari@sapienshistory.org",
                    Country = "Israel",
                    Bio = "Historian, philosopher, and bestselling author exploring macro-historical processes."
                }
            };

            context.Authors.AddRange(authors);
            context.SaveChanges();

            var books = new List<Book>
            {
                new Book
                {
                    Title = "1984",
                    Genre = "Dystopian",
                    PublicationYear = 1949,
                    ISBN = "978-0451524935",
                    Price = 14.99m,
                    CopiesAvailable = 8,
                    AuthorId = authors[0].AuthorId
                },
                new Book
                {
                    Title = "Animal Farm",
                    Genre = "Political Satire",
                    PublicationYear = 1945,
                    ISBN = "978-0451526342",
                    Price = 11.50m,
                    CopiesAvailable = 5,
                    AuthorId = authors[0].AuthorId
                },
                new Book
                {
                    Title = "Pride and Prejudice",
                    Genre = "Romance",
                    PublicationYear = 1813,
                    ISBN = "978-0141439518",
                    Price = 12.99m,
                    CopiesAvailable = 10,
                    AuthorId = authors[1].AuthorId
                },
                new Book
                {
                    Title = "Sense and Sensibility",
                    Genre = "Romance",
                    PublicationYear = 1811,
                    ISBN = "978-0141439662",
                    Price = 10.99m,
                    CopiesAvailable = 2,
                    AuthorId = authors[1].AuthorId
                },
                new Book
                {
                    Title = "Dune",
                    Genre = "Science Fiction",
                    PublicationYear = 1965,
                    ISBN = "978-0441172719",
                    Price = 18.50m,
                    CopiesAvailable = 12,
                    AuthorId = authors[2].AuthorId
                },
                new Book
                {
                    Title = "Dune Messiah",
                    Genre = "Science Fiction",
                    PublicationYear = 1969,
                    ISBN = "978-0593098233",
                    Price = 15.25m,
                    CopiesAvailable = 6,
                    AuthorId = authors[2].AuthorId
                },
                new Book
                {
                    Title = "The Hobbit",
                    Genre = "Fantasy",
                    PublicationYear = 1937,
                    ISBN = "978-0547928227",
                    Price = 16.00m,
                    CopiesAvailable = 9,
                    AuthorId = authors[3].AuthorId
                },
                new Book
                {
                    Title = "The Fellowship of the Ring",
                    Genre = "Fantasy",
                    PublicationYear = 1954,
                    ISBN = "978-0547928210",
                    Price = 21.99m,
                    CopiesAvailable = 15,
                    AuthorId = authors[3].AuthorId
                },
                new Book
                {
                    Title = "One Hundred Years of Solitude",
                    Genre = "Magical Realism",
                    PublicationYear = 1967,
                    ISBN = "978-0060883287",
                    Price = 17.50m,
                    CopiesAvailable = 7,
                    AuthorId = authors[4].AuthorId
                },
                new Book
                {
                    Title = "Love in the Time of Cholera",
                    Genre = "Romance",
                    PublicationYear = 1985,
                    ISBN = "978-0307389732",
                    Price = 14.25m,
                    CopiesAvailable = 2,
                    AuthorId = authors[4].AuthorId
                },
                new Book
                {
                    Title = "And Then There Were None",
                    Genre = "Mystery",
                    PublicationYear = 1939,
                    ISBN = "978-0062073488",
                    Price = 13.99m,
                    CopiesAvailable = 11,
                    AuthorId = authors[5].AuthorId
                },
                new Book
                {
                    Title = "Murder on the Orient Express",
                    Genre = "Mystery",
                    PublicationYear = 1934,
                    ISBN = "978-0062693662",
                    Price = 13.50m,
                    CopiesAvailable = 8,
                    AuthorId = authors[5].AuthorId
                },
                new Book
                {
                    Title = "Foundation",
                    Genre = "Science Fiction",
                    PublicationYear = 1951,
                    ISBN = "978-0553293357",
                    Price = 15.99m,
                    CopiesAvailable = 1,
                    AuthorId = authors[6].AuthorId
                },
                new Book
                {
                    Title = "I, Robot",
                    Genre = "Science Fiction",
                    PublicationYear = 1950,
                    ISBN = "978-0553382563",
                    Price = 14.00m,
                    CopiesAvailable = 7,
                    AuthorId = authors[6].AuthorId
                },
                new Book
                {
                    Title = "Sapiens: A Brief History of Humankind",
                    Genre = "Non-Fiction",
                    PublicationYear = 2011,
                    ISBN = "978-0062316097",
                    Price = 24.99m,
                    CopiesAvailable = 14,
                    AuthorId = authors[7].AuthorId
                },
                new Book
                {
                    Title = "Homo Deus: A Brief History of Tomorrow",
                    Genre = "Non-Fiction",
                    PublicationYear = 2015,
                    ISBN = "978-0062464316",
                    Price = 22.50m,
                    CopiesAvailable = 9,
                    AuthorId = authors[7].AuthorId
                }
            };

            context.Books.AddRange(books);
            context.SaveChanges();
        }

        private static void SeedMembersAndLoans(LibraryDbContext context)
        {
            var today = DateTime.UtcNow.Date;
            var members = new List<Member>
            {
                new Member
                {
                    FullName = "Aarav Patel",
                    Email = "aarav.patel@readerclub.org",
                    Phone = "+1 (555) 234-8910",
                    MembershipCode = "LIB-1001",
                    Tier = "Premium",
                    JoinedDate = today.AddMonths(-8),
                    IsActive = true
                },
                new Member
                {
                    FullName = "Maya Lin",
                    Email = "maya.lin@university.edu",
                    Phone = "+1 (555) 482-1932",
                    MembershipCode = "LIB-1002",
                    Tier = "Student",
                    JoinedDate = today.AddMonths(-5),
                    IsActive = true
                },
                new Member
                {
                    FullName = "Lucas Meyer",
                    Email = "lucas.meyer@mail.com",
                    Phone = "+1 (555) 739-4402",
                    MembershipCode = "LIB-1003",
                    Tier = "Standard",
                    JoinedDate = today.AddMonths(-3),
                    IsActive = true
                },
                new Member
                {
                    FullName = "Sophia Alvarez",
                    Email = "sophia.alvarez@literary.io",
                    Phone = "+1 (555) 610-7741",
                    MembershipCode = "LIB-1004",
                    Tier = "Premium",
                    JoinedDate = today.AddMonths(-1),
                    IsActive = true
                }
            };

            context.Members.AddRange(members);
            context.SaveChanges();

            var existingBooks = context.Books.OrderBy(b => b.BookId).ToList();
            if (existingBooks.Count >= 4)
            {
                var loans = new List<Loan>
                {
                    new Loan
                    {
                        BookId = existingBooks[0].BookId,
                        MemberId = members[0].MemberId,
                        BorrowDate = today.AddDays(-6),
                        DueDate = today.AddDays(8),
                        Status = "Active",
                        Notes = "Reading group selection"
                    },
                    new Loan
                    {
                        BookId = existingBooks[4].BookId,
                        MemberId = members[1].MemberId,
                        BorrowDate = today.AddDays(-19),
                        DueDate = today.AddDays(-5),
                        Status = "Active",
                        Notes = "Research assignment"
                    },
                    new Loan
                    {
                        BookId = existingBooks[6].BookId,
                        MemberId = members[2].MemberId,
                        BorrowDate = today.AddDays(-3),
                        DueDate = today.AddDays(11),
                        Status = "Active",
                        Notes = "Standard 14-day loan"
                    },
                    new Loan
                    {
                        BookId = existingBooks[2].BookId,
                        MemberId = members[3].MemberId,
                        BorrowDate = today.AddDays(-22),
                        DueDate = today.AddDays(-8),
                        ReturnDate = today.AddDays(-10),
                        Status = "Returned",
                        FineAmount = 0m,
                        Notes = "Returned in excellent condition"
                    }
                };

                context.Loans.AddRange(loans);
                context.SaveChanges();
            }
        }
    }
}
