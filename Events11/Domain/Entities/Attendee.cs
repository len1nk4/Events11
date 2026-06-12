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

        public Attendee(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Моля, въведете име на участника.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Моля, въведете имейл адрес на участника.");

            if (!email.Contains("@"))
                throw new ArgumentException("Моля, въведете валиден имейл адрес.");

            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }

        public void ChangeName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Моля, въведете име на участника.");

            FirstName = firstName.Trim();
            LastName = lastName?.Trim() ?? string.Empty;
        }

        public void ChangeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Моля, въведете имейл адрес на участника.");

            email = email.Trim();

            if (!email.Contains("@"))
                throw new ArgumentException("Моля, въведете валиден имейл адрес.");

            if (email.Length > 100)
                throw new ArgumentException("Имейл адресът не може да съдържа повече от 100 символа.");

            Email = email;
        }
    }
}
