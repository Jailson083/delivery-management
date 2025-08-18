using System.Text.RegularExpressions;

public class Cnpj
{
    public string Number { get; private set; }

    public Cnpj(string number)
    {
        number = number?.Replace(".", "").Replace("-", "").Replace("/", "") ?? "";

        if (!IsValid(number))
            throw new ArgumentException("Invalid CNPJ");

        Number = number;
    }

    private bool IsValid(string cnpj)
    {
        return cnpj.Length == 14 && long.TryParse(cnpj, out _);
    }

    public override string ToString() => Number;
}

