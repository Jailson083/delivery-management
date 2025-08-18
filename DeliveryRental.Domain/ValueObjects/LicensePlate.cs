using System.Text.RegularExpressions;

namespace DeliveryRental.Domain.ValueObjects
{
    public class LicensePlate
    {
        public string Number { get; private set; }

        public LicensePlate(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("License plate cannot be empty");

            var regex = new Regex(@"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$");
            if (!regex.IsMatch(number))
                throw new ArgumentException("Invalid license plate format");

            Number = number.ToUpper();
        }

        public override string ToString() => Number;
    }
}