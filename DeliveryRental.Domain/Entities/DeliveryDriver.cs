using DeliveryRental.Domain.Enums;

namespace DeliveryRental.Domain.Entities
{
    public class DeliveryDriver
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Cnpj { get; private set; }
        public DateTime BirthDate { get; private set; }
        public string CnhNumber { get; private set; }
        public CnhType CnhType { get; private set; }
        public string? CnhImagePath { get; private set; }

        public DeliveryDriver(Guid id, string name, string cnpj, DateTime birthDate, string cnhNumber, CnhType cnhType, string cnhImagePath)
        {
            Id = id;
            Name = name;
            Cnpj = cnpj;
            BirthDate = birthDate;
            CnhNumber = cnhNumber;
            CnhType = cnhType;
            CnhImagePath = cnhImagePath;
        }
    }
}

