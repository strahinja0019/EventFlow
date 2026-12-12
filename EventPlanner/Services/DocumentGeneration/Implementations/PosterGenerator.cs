using Common.Models;
using EventPlanner.Services.PosterLayouts.Interface;

namespace EventPlanner.Services.DocumentGeneration.Implementations
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            if (layoutStrategy == null)
            {
                throw new ArgumentNullException(nameof(layoutStrategy), "A layout strategy is required to generate a poster.");
            }

            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}