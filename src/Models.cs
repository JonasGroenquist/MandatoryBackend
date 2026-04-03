using System.Text.Json.Serialization;

namespace FakeInfo.Api.Src;

public sealed class FakePersonNames
{
    [JsonPropertyName("persons")]
    public List<PersonNameEntry> Persons { get; init; } = [];
}

public sealed class PersonNameEntry
{
    [JsonPropertyName("firstName")]
    public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public string Gender { get; init; } = string.Empty;
}

public sealed class PostalTown
{
    [JsonPropertyName("postal_code")]
    public string PostalCode { get; init; } = string.Empty;

    [JsonPropertyName("town_name")]
    public string TownName { get; init; } = string.Empty;
}

public sealed class Address
{
    [JsonPropertyName("street")]
    public string Street { get; init; } = string.Empty;

    [JsonPropertyName("number")]
    public string Number { get; init; } = string.Empty;

    [JsonPropertyName("floor")]
    public object Floor { get; init; } = string.Empty;

    [JsonPropertyName("door")]
    public object Door { get; init; } = string.Empty;

    [JsonPropertyName("postal_code")]
    public string PostalCode { get; init; } = string.Empty;

    [JsonPropertyName("town_name")]
    public string TownName { get; init; } = string.Empty;
}

public sealed class FakePerson
{
    [JsonPropertyName("CPR")]
    public string CPR { get; init; } = string.Empty;

    [JsonPropertyName("firstName")]
    public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; init; } = string.Empty;

    [JsonPropertyName("gender")]
    public string Gender { get; init; } = string.Empty;

    [JsonPropertyName("birthDate")]
    public string BirthDateString => BirthDate.ToString("yyyy-MM-dd");

    [JsonIgnore]
    public DateTime BirthDate { get; init; }

    [JsonPropertyName("address")]
    public Address Address { get; init; } = new();

    [JsonPropertyName("phoneNumber")]
    public string PhoneNumber { get; init; } = string.Empty;
}
