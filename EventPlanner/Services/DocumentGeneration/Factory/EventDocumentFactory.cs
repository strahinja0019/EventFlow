using EventPlanner.Services.DocumentGeneration.Implementations;

namespace EventPlanner.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public EventDocumentFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            switch (documentType.ToLower())
            {
                case "poster":
                    return new PosterGenerator();
                case "programme":
                    return _serviceProvider.GetRequiredService<ProgrammeGenerator>();
                default:
                    throw new ArgumentException($"Invalid document type: {documentType}");
            }
        }

    }
}