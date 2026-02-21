namespace UserTasksAndChat.Common.User
{
    [Flags]
    public enum UserPermission
    {
        // Values must be powers of two.
        None = 0,
        User = 1, // 2^0
        ManageUsers = 2, // 2^1
        ManageMissions = 4 // 2^2
    }
}
