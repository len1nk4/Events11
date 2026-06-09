namespace Events11.Domain.Entities
{
    public class Attendee
    {
        public int Id { get; private set; }

        public string FirstName { get; private set; }

        public string LastName { get; private set; }

        public string Email { get; private set; }

        protected Attendee()
        {
        }

        public Attendee(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Моля, въведете име на участника.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Моля, въведете имейл адрес на участника.");

            if (!email.Contains("@"))
                throw new ArgumentException("Моля, въведете валиден имейл адрес.");

            Name = name;
            Email = email;
        }

        public void ChangeName(string name)
        {
            //TODO
        }

        public void ChangeEmail(string email)
        {
            //TODO
        }
    }
}
