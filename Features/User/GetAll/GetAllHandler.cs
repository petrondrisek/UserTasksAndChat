namespace UserTasksAndChat.Features.User.GetAll
{
    public class GetAllHandler: IRequestHandler<GetAllQuery, GetAllResult>
    {
        private readonly ApplicationDbContext _context;

        public GetAllHandler(ApplicationDbContext context) => _context = context;

        public async Task<GetAllResult> Handle(GetAllQuery request, CancellationToken ct)
        {
            var query = _context.Users.AsNoTracking();

            if(!String.IsNullOrEmpty(request.Search))
            {
                query = query.Where(u =>
                    EF.Functions.Like(u.Username, $"%{request.Search}%") ||
                    EF.Functions.Like(u.Email, $"%{request.Search}%"));
            }

            var count = await query.CountAsync(ct);
            var users = await query
                            .Skip(request.Offset)
                            .Take(request.Limit)
                            .ProjectToResponse()
                            .ToArrayAsync(ct);

            return new GetAllResult(count, users, request.Limit, request.Offset);
        }
    }
}
