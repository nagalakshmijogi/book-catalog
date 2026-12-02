using BookCatalog.Common.Interfaces.Repositories;
using BookCatalog.Common.Models.DataModels;
using BookCatalog.Common.Models.Dtos.Requests;
using BookCatalog.Common.Models.Dtos.Responses;
using BookCatalog.DataLayer.DataContext;

namespace BookCatalog.DataLayer.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly BookCatalogDbContext _context;

        public BookRepository(BookCatalogDbContext context)
        {
            _context = context;
        }

        public BookResponse Create(CreateBookRequest request)
        {
            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                PublishedYear = request.PublishedYear
            };

            _context.Books.Add(book);
            _context.SaveChanges();

            return new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear
            };
        }

        public BookResponse? Get(int id)
        {
            var book = _context.Books.Find(id);

            if (book == null)
            {
                return null;
            }

            return new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear
            };
        }

        public bool Delete(int id)
        {
            var book = _context.Books.Find(id);

            if (book == null)
            {
                return false;
            }

            _context.Books.Remove(book);
            _context.SaveChanges();

            return true;
        }
        public PagedResult<BookResponse> GetAll(BookFilter filter)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Title))
            {
                books = books.Where(book =>
                    book.Title.Contains(filter.Title));
            }

            if (!string.IsNullOrWhiteSpace(filter.Author))
            {
                books = books.Where(book =>
                    book.Author.Contains(filter.Author));
            }

            if (filter.PublishedYear.HasValue)
            {
                books = books.Where(book =>
                    book.PublishedYear == filter.PublishedYear.Value);
            }

            var totalCount = books.Count();

            var totalPages = (int)Math.Ceiling(
                (double)totalCount / filter.PageSize);

            var pagedBooks = books
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(book => new BookResponse
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    PublishedYear = book.PublishedYear
                })
                .ToList();

            return new PagedResult<BookResponse>
            {
                Items = pagedBooks,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }

        public BookResponse? Update(UpdateBookRequest request)
        {
            var book = _context.Books.Find(request.Id);

            if (book == null)
            {
                return null;
            }

            book.Title = request.Title;
            book.Author = request.Author;
            book.PublishedYear = request.PublishedYear;

            _context.SaveChanges();

            return new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear
            };
        }
    }
}
