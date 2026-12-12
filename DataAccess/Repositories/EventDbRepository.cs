using Common.Interfaces;
using Common.Models;
using DataAccess.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class EventDbRepository : IEventRepository
    {

        private EventContext _context;
        public EventDbRepository(EventContext context)
        {
            _context = context;
        }


        public void AddEvent(Event newEvent)
        {
            ArgumentNullException.ThrowIfNull(newEvent);

            _context.Events.Add(newEvent);
            _context.SaveChanges();
        }

        public IQueryable<Event> GetEvents()
        {
            return _context.Events;
        }

        public IQueryable<Event> GetEvents(string? keyword)
        {
            var query = GetEvents();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return query;
            }

            var term = keyword.Trim().ToLower();
            return query.Where(x => x.Title != null && x.Title.ToLower().Contains(term));
        }

        public Event? GetEvent(int id)
        {

            return GetEvents().FirstOrDefault(e => e.Id == id);
        }

        


        public void AddSessionToEvent(Session newSession)
        {
            // If i needed to add multiple sessions at once i would use IEnumerable<Session> and
            // then use _context.Sessions.AddRange(newSessions) instead of _context.Sessions.Add(newSession)
            // but i am not sure if that is required bc it also says "operations to create and retrieve Events" and it is referred to 1 by 1 so idk
            // its a simple change if needed.
            ArgumentNullException.ThrowIfNull(newSession);

            _context.Sessions.Add(newSession);
            _context.SaveChanges();
        }

        public IQueryable<Session> GetAllSessionsForEvent(Event eventToGetSessionsFor)
        {
            ArgumentNullException.ThrowIfNull(eventToGetSessionsFor);

            return _context.Sessions.Where(s => s.EventId == eventToGetSessionsFor.Id);
        }
    }
}
