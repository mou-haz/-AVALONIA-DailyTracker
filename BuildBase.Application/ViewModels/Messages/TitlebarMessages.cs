namespace DailyTracker.Base.Application.Messages;

public sealed class UpdateTitlebarTranslationMessage : ValueChangedMessage<System.Numerics.Vector3>
{
    public UpdateTitlebarTranslationMessage(System.Numerics.Vector3 translation)
        : base(translation) { }
}