using Models;

namespace ChatBot.Interfaces
{
    public interface IFAQRepository
    {
        SessionState HandleGetAnimal(SessionState state);
        SessionState HandlePhysical(SessionState state);
        SessionState HandleMental(SessionState state);
        SessionState HandleUnknown(SessionState state);
    }
}
