namespace Game.Core.Navigation
{
    public interface IPageFactory
    {
        T Create<T>() where T : UIPage;
    }
}