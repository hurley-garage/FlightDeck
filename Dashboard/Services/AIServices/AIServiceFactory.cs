using Dashboard.Models;
using Dashboard.Models.Settings;
using Dashboard.Services.AIServices.Gemini;

namespace Dashboard.Services.AIServices;

public static class AIServiceFactory
{
    public static IAIService Create(AIProviderType providerType, AgentSettings settings)
    {
        return providerType switch
        {
            AIProviderType.GeminiVertex => new GeminiVertexAIService(settings.VertexAi),
            AIProviderType.GeminiAiStudio => new GeminiAiStudioAIService(settings),
            AIProviderType.GeminiEnterprise => new GeminiEnterpriseAIService(settings),
            AIProviderType.ChatGPT => new ChatGPTAIService(settings),
            AIProviderType.Claude => new ClaudeAIService(settings),
            _ => new GeminiVertexAIService(settings.VertexAi)
        };
    }
}