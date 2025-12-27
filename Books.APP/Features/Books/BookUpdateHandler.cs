using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;
using System.ComponentModel.DataAnnotations;


namespace Books.APP.Features.Books
{
    public class BookUpdateRequest : Request, IRequest<CommandResponse>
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
    public class BookUpdateHandler : Service<Book>, IRequestHandler<BookUpdateRequest, CommandResponse>
    {
        public BookUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(BookUpdateRequest request, CancellationToken cancellationToken)
        {
            if (await Query().AnyAsync(m => m.Id != request.Id && m.Name == request.Name, cancellationToken))
                return Error("Book with the same name exists!");

            var entity = await Query(false).SingleOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Book not found!");

            Delete(entity.BookGenres);


            entity.Name = request.Name;
            entity.NumberOfPages = request.NumberOfPages;
            entity.PublishDate = request.PublishDate;
            entity.Price = request.Price;
            entity.IsTopSeller = request.IsTopSeller;
            entity.AuthorId = request.AuthorId;
            entity.GenreIds = request.GenreIds;


            Update(entity);
            return Success("Book updated successfully.", entity.Id);
        }
    }
}
