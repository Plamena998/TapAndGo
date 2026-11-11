namespace TapAndGo.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
}