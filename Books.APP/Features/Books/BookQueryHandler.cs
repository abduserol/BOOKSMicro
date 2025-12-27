using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Books.APP.Features.Genres;
using Books.APP.Domain;
using Books.APP.Features.Authors;
namespace Books.APP.Features.Books

{
    public class BookQueryRequest : Request, IRequest<IQueryable<BookQueryResponse>>
    {
        public string Name { get; set; }
        public DateTime? PublishDateStart { get; set; }
        public DateTime? PublishDateEnd { get; set; }
        public decimal? PriceStart { get; set; }
        public decimal? PriceEnd { get; set; }
        public int? AuthorId { get; set; }
    }
    public class BookQueryResponse : Response
    {
        public string Name { get; set; }
        public short? NumberOfPages { get; set; }
        public DateTime PublishDate { get; set; }
        public decimal Price { get; set; }
        public bool IsTopSeller { get; set; }

        public string PublishDateF { get; set; }
        public string PriceF { get; set; }

        public int AuthorId { get; set; }

        public string Author { get; set; }

        public AuthorQueryResponse AuthorResponse { get; set; }
        public string Genre { get; set; }


        public List<GenreQueryResponse> GenreResponses { get; set; }

    }

    public class BookQueryHandler : Service<Book>, IRequestHandler<BookQueryRequest, IQueryable<BookQueryResponse>>
    {
        public BookQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> Query(bool isNoTracking = true)
        {
            return base.Query(isNoTracking)
                .Include(u => u.Author)
                .Include(u => u.BookGenres).ThenInclude(ur => ur.Genre)
                .OrderByDescending(u => u.PublishDate)
                .ThenBy(u => u.Name);

        }

        public Task<IQueryable<BookQueryResponse>> Handle(BookQueryRequest request, CancellationToken cancellationToken)
        {
            var entityQuery = Query();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                entityQuery = entityQuery.Where(u => u.Name == request.Name);
            }

            if (request.PublishDateStart.HasValue)
                entityQuery = entityQuery.Where(u => u.PublishDate.Date >= request.PublishDateStart.Value.Date);

            if (request.PublishDateEnd.HasValue)
                entityQuery = entityQuery.Where(u => u.PublishDate.Date <= request.PublishDateEnd.Value.Date);

            if (request.PriceStart.HasValue)
                entityQuery = entityQuery.Where(u => u.Price >= request.PriceStart.Value);

            if (request.PriceEnd.HasValue)
                entityQuery = entityQuery.Where(u => u.Price <= request.PriceEnd.Value);

            if (request.AuthorId.HasValue)
                entityQuery = entityQuery.Where(u => u.AuthorId == request.AuthorId.Value);



            var query = entityQuery.Select(u => new BookQueryResponse
            {
                Id = u.Id,
                Guid = u.Guid,
                Name = u.Name,
                NumberOfPages = u.NumberOfPages,
                PublishDate = u.PublishDate,
                Price = u.Price,
                IsTopSeller = u.IsTopSeller,
                AuthorId = u.AuthorId,


                PublishDateF = u.PublishDate.ToString("MM/dd/yyyy"),
                PriceF = u.Price.ToString("C2"),

                Author = u.Author.FirstName + " " + u.Author.LastName,

                AuthorResponse = new AuthorQueryResponse
                {
                    Id = u.Author.Id,
                    Guid = u.Author.Guid,
                    FirstName = u.Author.FirstName,
                    LastName = u.Author.LastName
                },

                Genre = string.Join(", ", u.BookGenres.Select(ur => ur.Genre.Name)),

                GenreResponses = u.BookGenres.Select(ur => new GenreQueryResponse
                {
                    Id = ur.Genre.Id,
                    Guid = ur.Genre.Guid,
                    Name = ur.Genre.Name
                }).ToList()
            });



            return Task.FromResult(query);
        }
    }
}
