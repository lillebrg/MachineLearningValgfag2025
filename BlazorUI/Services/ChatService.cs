using ChatBot.Interfaces;
using Models;


namespace BlazorUI.Services
{
    public class ChatService(IDialogManager dialogManager, ChatSession chatSession)
    {   
        public List<ChatMessage> Messages { get; } = new();

        public async Task<string> HandleUserInput(string input)
        {

            // 1. Tilføj brugerens besked til session
            chatSession.Messages.Add(new ChatMessage { Text = input, IsUser = true });

            // 2. Kør NLU på input
            var response = dialogManager.Handle(input, chatSession);

            // 5. Tilføj svar til session
            chatSession.Messages.Add(new ChatMessage { Text = response, IsUser = false });

            return await Task.FromResult(response);
        }
    }
}
