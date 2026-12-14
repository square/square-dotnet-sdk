using System.Text.Json.Serialization;
using Square.Core;

namespace Square;

[JsonConverter(typeof(StringEnumSerializer<ApplicationType>))]
[Serializable]
public readonly record struct ApplicationType : IStringEnum
{
    public static readonly ApplicationType SquarePos = new(Values.SquarePos);

    public static readonly ApplicationType Retail = new(Values.Retail);

    public static readonly ApplicationType Restaurant = new(Values.Restaurant);

    public static readonly ApplicationType Invoices = new(Values.Invoices);

    public static readonly ApplicationType Appointments = new(Values.Appointments);

    public static readonly ApplicationType Kds = new(Values.Kds);

    public static readonly ApplicationType TerminalApi = new(Values.TerminalApi);

    public static readonly ApplicationType ReaderSdk = new(Values.ReaderSdk);

    public static readonly ApplicationType FnbKiosk = new(Values.FnbKiosk);

    public static readonly ApplicationType Kiosk = new(Values.Kiosk);

    public static readonly ApplicationType SquidKiosk = new(Values.SquidKiosk);

    public ApplicationType(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static ApplicationType FromCustom(string value)
    {
        return new ApplicationType(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(ApplicationType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ApplicationType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ApplicationType value) => value.Value;

    public static explicit operator ApplicationType(string value) => new(value);

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string SquarePos = "SQUARE_POS";

        public const string Retail = "RETAIL";

        public const string Restaurant = "RESTAURANT";

        public const string Invoices = "INVOICES";

        public const string Appointments = "APPOINTMENTS";

        public const string Kds = "KDS";

        public const string TerminalApi = "TERMINAL_API";

        public const string ReaderSdk = "READER_SDK";

        public const string FnbKiosk = "FNB_KIOSK";

        public const string Kiosk = "KIOSK";

        public const string SquidKiosk = "SQUID_KIOSK";
    }
}
