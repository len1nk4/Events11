namespace Events11.Domain.Entities
{
    public class Registration
    {
        public int Id { get; private set; }

        public int EventId { get; private set; }

        public int AttendeeId { get; private set; }

        public DateTime RegisteredAt { get; private set; }

        protected Registration()
        {
        }

        public Registration(int eventId, int attendeeId)
        {
            EventId = eventId;
            AttendeeId = attendeeId;
            RegisteredAt = DateTime.Now;
        }
    }
}
