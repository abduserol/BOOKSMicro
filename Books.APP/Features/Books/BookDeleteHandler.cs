using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;

namespace Books.APP.Features.Books
{
    public class BookDeleteRequest : Request, IRequest<CommandResponse>
    {
    }

    public class BookDeleteHandler : Service<Book>, IRequestHandler<BookDeleteRequest, CommandResponse>
    {
        public BookDeleteHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(BookDeleteRequest request, CancellationToken cancellationToken)
        {
            var entity = await Query(false).SingleOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Book not found!");

            Delete(entity.BookGenres);

            Delete(entity);

            return Success("Book deleted successfully.", entity.Id);
        }
    }
}
