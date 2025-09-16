using Models;


namespace NLG
{
    public class NLGRepository : INLGRepository
    {
        public string GenerateResponse(SessionState state)
        {
            var step = state.CurrentStep;
            var entities = state.CollectedEntities;

            entities.TryGetValue("Breed", out var breed);
            breed ??= "UknownBreed";

            entities.TryGetValue("Age", out var age);
            age ??= "UknownAge";

            entities.TryGetValue("BodyPart", out var bodyPart);
            bodyPart ??= "UknownBodyPart";

            entities.TryGetValue("HeadInjury", out var headInjury);
            headInjury ??= "UknownIfHeadInjuryOrNot";

            return state.CurrentIntent switch
            {
                "getAnimal" => step switch
                {
                    "AskBreed" => $"First i need to know what kind of breed your dog is?",
                    "AskAge" => $" And how old is your {breed}",
                    "Confirm" => $"So you have a {age} year old {breed}, What is your problem?",
                    _ => GenerateDefault()
                },
                "Physical" => step switch
                {
                    "AskBodyPart" => $"what bodypart is your {breed} having issues with?",
                    "ConfirmPhysical" => $"So your {breed} is having issues with its {bodyPart}, here is some general information that might help you: If your dog is limping it could be a sprain, if it is not using the bodypart at all it could be a fracture. If there is swelling it could be an infection or a bite from another animal. If you see any of these symptoms please contact a vet as soon as possible.",
                    _ => "Im sorry something went wrong. Here is the number to a real human. Maybe they can help you! +3604206967"
                },
                "Mental" => step switch
                {
                    "AskHeadInjuries" => $"what bodypart is your {breed} having issues with? Confirm with yes or no",
                    "HeadInjuryYes" => $"Since your {breed} has had head injuries it could be a concussion or a more serious brain injury. Please contact a vet as soon as possible.",
                    "HeadInjuryNo" => $"If your {breed} is having mental issues it could be a lot of things. Here is some general information that might help you: Stress, depression, anxiety, old age, lack of exercise or stimulation. If you see any of these symptoms please contact a vet as soon as possible.",
                    _ => "Im sorry something went wrong. Here is the number to a real human. Maybe they can help you! +3604206967"
                },
                "FAQ" => step switch
                {
                    "NoEating" => $"If your dog is not eating, it could be a lot of things. i have listed some here: Old age, stress, depression, the smell of the food, stomach issues etc. Remeber different breed dogs are different too. Your {breed} might have different needs compared to other, this is just general information",
                    "Command" => $"The number one priority when training your {breed}, give it a treat when done correctly. An important thing afterwards, is to stick to your command if your dog tries to not do it. if they get away with it it resets all your progress with your {breed}",
                    _ => "Im sorry something went wrong. Here is the number to a real human. Maybe they can help you! +3604206967"
                },
                _ => GenerateDefault()
            };
        }
        public string GenerateDefault()
        {
            return "Im sorry i didnt quite understand. Can you rephrase?";
        }
    }
}
