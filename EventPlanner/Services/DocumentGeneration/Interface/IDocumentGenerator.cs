using Common.Models;
using EventPlanner.Services.PosterLayouts.Interface;

namespace EventPlanner.Services.DocumentGeneration
{
    public interface IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);
    }
}
