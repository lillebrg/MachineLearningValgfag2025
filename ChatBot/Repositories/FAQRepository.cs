using ChatBot.Interfaces;
using Models;

namespace ChatBot.Repositories
{
    public class FAQRepository : IFAQRepository
    {
        public SessionState HandleGetAnimal(SessionState state)
        {
            var step = state.CurrentStep;

            if (step == "Start")
            {
                state.CurrentStep = "AskBreed";
                Console.WriteLine("GetAnimalInfo started");
            }
            else if (step == "AskBreed" && state.CollectedEntities.ContainsKey("Breed"))
            {
                state.CurrentStep = "AskAge";
                Console.WriteLine("GetAnimalInfo, breed recieved, asking for age.");
            }
            else if (step == "AskAge" && state.CollectedEntities.ContainsKey("Age"))
            {
                state.CurrentStep = "Confirm";
                Console.WriteLine("GetAnimalInfo received");
            }

            return state;
        }

        public SessionState HandlePhysical(SessionState state)
        {
            var step = state.CurrentStep;

            if (step == "Start")
            {
                state.CurrentStep = "AskBodyPart";
            }
            else if (step == "AskBodyPart" && state.CollectedEntities.ContainsKey("BodyPart"))
            {
                state.CurrentStep = "ConfirmPhysical";
            }

            return state;
        }

        public SessionState HandleMental(SessionState state)
        {
            var step = state.CurrentStep;

            if (step == "Start")
            {
                state.CurrentStep = "AskHeadInjuries";
            }
            else if (step == "AskHeadInjuries" && state.CollectedEntities.ContainsKey("HeadInjury"))
            {
                if (state.CollectedEntities["HeadInjury"].ToLower().Contains("y"))
                {
                    state.CurrentStep = "HeadInjuryYes";

                }
                else
                {
                    state.CurrentStep = "HeadInjuryNo";
                }
            }

            return state;
        }

        public SessionState HandleUnknown(SessionState state)
        {
            state.CurrentStep = "Unknown";
            return state;
        }

    }
}
