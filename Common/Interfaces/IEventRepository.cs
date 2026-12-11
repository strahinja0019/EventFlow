using Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Interfaces
{
    public interface IEventRepository
    {
        public void AddEvent(Event newEvent);
        public IQueryable<Event> GetEvents();
        public IQueryable<Event> GetEvents(string keyword);
        public Event? GetEvent(int id);

        public void AddSessionToEvent(Session newSession);
        public IQueryable<Session> GetAllSessionsForEvent(Event eventToGetSessionsFor);
    }
}