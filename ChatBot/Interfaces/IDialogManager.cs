using Models;

namespace ChatBot.Interfaces
{
    public interface IDialogManager
    {
       public string Handle(string userInput, ChatSession session);
    }
}
