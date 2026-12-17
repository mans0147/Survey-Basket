using Survey_Basket.API.Contracts.Questions;

namespace Survey_Basket.API.Mapping;

public class MappingGonfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<QuestionRequest, Question>()
            .Map(dest => dest.Answers, sec => sec.Answers.Select(anser => new Answer { Content = anser }));

        config.NewConfig<RegisterRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email);
    }
}