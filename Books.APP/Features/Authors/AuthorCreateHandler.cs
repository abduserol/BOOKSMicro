using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Features.Authors
{
    public class AuthorCreateRequest : Request, IRequest<CommandResponse>
    {

        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; }

    }
    public class AuthorCreateHandler : Service<Author>, IRequestHandler<AuthorCreateRequest, CommandResponse>
    {
        public AuthorCreateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(AuthorCreateRequest request, CancellationToken cancellationToken)
        {
            if (await Query().AnyAsync(d => d.FirstName == request.FirstName && d.LastName == request.LastName, cancellationToken))
                return Error("Author with the same name exists!");

            var entity = new Author
            {
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            Create(entity);
            return Success("Author created successfully.", entity.Id);
        }
    }
}
