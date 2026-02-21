using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace UserTasksAndChat.Infrastructure.Hubs
{
    [Authorize]
    public partial class MissionChatHub : Hub
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MissionChatHub> _logger;
        private readonly ICurrentUserService _currentUser;

        public MissionChatHub(
            IMediator mediator, 
            ILogger<MissionChatHub> logger,
            ICurrentUserService currentUser
        ) {
            _mediator = mediator;
            _logger = logger;
            _currentUser = currentUser;
        }

        private static string GetMissionGroupName(Guid missionId)
        {
            return $"mission_{missionId}";
        }
    }
}