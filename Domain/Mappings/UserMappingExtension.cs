
namespace UserTasksAndChat.Domain.Mappings
{
    public static class UserMappingExtension
    {
        public static UserResponse ToResponse(this User user) =>
            new UserResponse(
                user.Id,
                user.Username,
                user.Email,
                user.FirstName ?? "",
                user.LastName ?? "",
                user.Permissions
            );

        public static IQueryable<UserResponse> ProjectToResponse(this IQueryable<User> query) =>
            query.Select(u => new UserResponse(
                u.Id,
                u.Username,
                u.Email,
                u.FirstName ?? "",
                u.LastName ?? "",
                u.Permissions
            ));
    }
}
