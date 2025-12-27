using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Features.Books
{
    public class BookCreateRequest : Request, IRequest<CommandResponse>
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        public short? NumberOfPages { get; set; }

        public DateTime PublishDate { get; set; }

        public decimal Price { get; set; }

        public bool IsTopSeller { get; set; }

        public int AuthorId { get; set; }
        public List<int> GenreIds { get; set; } = new List<int>();

    }
    public class BookCreateHandler : Service<Book>, IRequestHandler<BookCreateRequest, CommandResponse>
    {
        public BookCreateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(BookCreateRequest request, CancellationToken cancellationToken)
        {
            if (await Query().AnyAsync(m => m.Name == request.Name, cancellationToken))
                return Error("Book with the same name exists!");

            var entity = new Book
            {
                Name = request.Name,
                NumberOfPages = request.NumberOfPages,
                PublishDate = request.PublishDate,
                Price = request.Price,
                IsTopSeller = request.IsTopSeller,
                AuthorId = request.AuthorId,
                GenreIds = request.GenreIds
            };

            Create(entity);
            return Success("Book created successfully.", entity.Id);
        }
    }

}
