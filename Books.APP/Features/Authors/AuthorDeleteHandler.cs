using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;
namespace Books.APP.Features.Authors
{
    public class AuthorDeleteRequest : Request, IRequest<CommandResponse>
    {
    }

    internal class AuthorDeleteHandler : Service<Author>, IRequestHandler<AuthorDeleteRequest, CommandResponse>
    {
        public AuthorDeleteHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Author> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking)
                .Include(g => g.Books);
        }

        public async Task<CommandResponse> Handle(AuthorDeleteRequest request, CancellationToken cancellationToken)
        {
            var entity = await Query(false).SingleOrDefaultAsync(g => g.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Author not found!");

            if (entity.Books.Count > 0)
                return Error("Author can't be deleted because it has relational books!");

            Delete(entity);
            return Success("Author deleted successfully.", entity.Id);
        }
    }
}
