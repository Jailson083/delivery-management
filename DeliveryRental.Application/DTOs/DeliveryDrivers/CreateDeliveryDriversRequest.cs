using System.Text.Json.Serialization;
using DeliveryRental.Domain.Enums;

public class CreateDeliveryDriverRequest
{
    public string Name { get; set; }
    public string Cnpj { get; set; }
    public DateTime BirthDate { get; set; }
    public string CnhNumber { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public CnhType CnhType { get; set; }

    public string CnhImageBase64 { get; set; }
}


