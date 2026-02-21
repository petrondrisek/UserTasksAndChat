namespace UserTasksAndChat.Features.MissionChat.Send
{
    public record SendCommand(Guid MissionId, string Message): IRequest<SendResult>;
}
