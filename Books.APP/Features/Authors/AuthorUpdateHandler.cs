using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Features.Authors
{
    public class AuthorUpdateRequest : Request, IRequest<CommandResponse>
    {
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; }

    }
    public class AuthorUpdateHandler : Service<Author>, IRequestHandler<AuthorUpdateRequest, CommandResponse>
    {
        public AuthorUpdateHandler(DbContext db) : base(db)
        {
        }
        public async Task<CommandResponse> Handle(AuthorUpdateRequest request, CancellationToken cancellationToken)
        {
            if (await Query().AnyAsync(m => m.Id != request.Id && m.FirstName == request.FirstName && m.LastName == request.LastName, cancellationToken))
                return Error("Author with the same name exists!");

            var entity = await Query(false).SingleOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Author not found!");



            entity.FirstName = request.FirstName;
            entity.LastName = request.LastName;


            Update(entity);
            return Success("Author updated successfully.", entity.Id);
        }

    }
}
