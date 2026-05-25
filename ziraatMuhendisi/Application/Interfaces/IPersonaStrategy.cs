using AgricultureChatbot.Domain.Models;

namespace AgricultureChatbot.Application.Interfaces
{
    public interface IPersonaStrategy
    {
        string GetSystemPrompt(DiagnosisContext context);
        string GetRefusalMessage();
        string GetPersonaGreeting();
    }
}
