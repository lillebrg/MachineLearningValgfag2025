using ChatBot.Interfaces;
using Models;
using NLG;
using NLU;

namespace ChatBot.Repositories
{
    public class DialogManager(INLURepository nLURepository, INLGRepository nLGRepository, IFAQRepository fAQRepository) : IDialogManager
    {
        private readonly Dictionary<string, SessionState> _sessions = new();
        public string Handle(string userInput, ChatSession session)
        {
            // 2. Kør NLU på input
            var nluResult = nLURepository.Predict(userInput);

            // 3. Send nluResult videre til DM (inkl. session-id som string)
            var state = HandleIntent(nluResult, session.SessionId.ToString());

            // 4. Generér svar via NLG
            var response = nLGRepository.GenerateResponse(state);

            return response;

        }
        public SessionState HandleIntent(NLUResult nluResult, string sessionId)
        {
            if (!_sessions.ContainsKey(sessionId))
            {
                _sessions[sessionId] = new SessionState
                {
                    CurrentIntent = nluResult.Intent,
                    CollectedEntities = new Dictionary<string, string>(nluResult.Entities),
                    CurrentStep = "Start"
                };
            }

            var state = _sessions[sessionId];

            // Opdatér intent hvis det ikke er sat endnu
            //state.CurrentIntent ??= nluResult.Intent;
            state.CurrentIntent ??= nluResult.Intent ?? "GetAnimal";

            // Tillad override af intent hvis brugeren skifter mening
            if (nluResult.Intent != null && nluResult.Intent != state.CurrentIntent)
            {
                Console.WriteLine($"Intent changed from {state.CurrentIntent} to {nluResult.Intent}");
                state.CurrentIntent = nluResult.Intent;
                state.CurrentStep = "Start";
                state.CollectedEntities.Clear();
            }
            // Opdatér entities (uden at overskrive eksisterende)
            foreach (var kvp in nluResult.Entities)
            {
                if (!state.CollectedEntities.ContainsKey(kvp.Key))
                {
                    state.CollectedEntities[kvp.Key] = kvp.Value;
                }
            }

            return state.CurrentIntent switch
            {
                "GetAnimal" => fAQRepository.HandleGetAnimal(state),
                "Physical" => fAQRepository.HandlePhysical(state),
                "Mental" => fAQRepository.HandleMental(state),
                _ => fAQRepository.HandleUnknown(state)
            };
        }
    }
}
