public interface IHoldInteractable
{
    bool CanStartHold(PlayerInteractor interactor);

    void BeginHold(PlayerInteractor interactor);

    void EndHold(PlayerInteractor interactor);
}