using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Domain;
using Books.APP.Features.Books;

namespace Books.APP.Features.Authors
{
    public class AuthorQueryRequest : Request, IRequest<IQueryable<AuthorQueryResponse>>
    {
    }
    public class AuthorQueryResponse : Response
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int BookCount { get; set; }

        public string Books { get; set; }
        public List<BookQueryResponse> BooksList { get; set; }

        public string FullName
        {
            get; set;
        }

        public class AuthorQueryHandler : Service<Author>, IRequestHandler<AuthorQueryRequest, IQueryable<AuthorQueryResponse>>
        {
            public AuthorQueryHandler(DbContext db) : base(db)
            {
            }
            protected override IQueryable<Author> Query(bool isNoTracking = true)
            {
                return base.Query(isNoTracking)
                   .Include(m => m.Books)
                   .OrderBy(m => m.FirstName)
                   .ThenBy(m => m.LastName);
            }

            public Task<IQueryable<AuthorQueryResponse>> Handle(AuthorQueryRequest request, CancellationToken cancellationToken)
            {
                var query = Query().Select(d => new AuthorQueryResponse
                {
                    Guid = d.Guid,
                    Id = d.Id,
                    FirstName = d.FirstName,
                    LastName = d.LastName,

                    BookCount = d.Books.Count,
                    Books = string.Join(", ", d.Books.Select(m => m.Name)),
                    FullName = d.FirstName + " " + d.LastName,

                    BooksList = d.Books.Select(m => new BookQueryResponse
                    {
                        Id = m.Id,
                        Guid = m.Guid,
                        Name = m.Name,
                        PublishDate = m.PublishDate,
                        Price = m.Price,
                    }).ToList()
                });

                return Task.FromResult(query);
            }
        }

    }
}
