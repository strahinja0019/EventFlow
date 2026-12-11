using Common.Models;

namespace EventPlanner.Services.PosterLayouts.Interface
{
    public interface IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem);
    }
}