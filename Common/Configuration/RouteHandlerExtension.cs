namespace UserTasksAndChat.Common.Configuration
{
    public static class RouteHandlerExtensions
    {
        public static RouteHandlerBuilder HasPermission(
            this RouteHandlerBuilder builder, 
            UserPermission permission
        )
        {
            return builder.RequireAuthorization(permission.ToString());
        }
    }
}
