using System.Text;
using System.Text.Json;

namespace FakeInfo.Api.Src;

public sealed class FakeInfoGenerator
{
    private const string GenderFeminine = "female";
    private const string PersonNamesPath = "data/person-names.json";

    private static readonly string[] PhonePrefixes =
    [
        "2", "30", "31", "40", "41", "42", "50", "51", "52", "53", "60", "61", "71", "81", "91", "92", "93", "342",
        "344", "345", "346", "347", "348", "349", "356", "357", "359", "362", "365", "366", "389", "398", "431",
        "441", "462", "466", "468", "472", "474", "476", "478", "485", "486", "488", "489", "493", "494", "495",
        "496", "498", "499", "542", "543", "545", "551", "552", "556", "571", "572", "573", "574", "577", "579",
        "584", "586", "587", "589", "597", "598", "627", "629", "641", "649", "658", "662", "663", "664", "665",
        "667", "692", "693", "694", "697", "771", "772", "782", "783", "785", "786", "788", "789", "826", "827", "829"
    ];

    private static readonly char[] LowerCaseLetters =
    [
        'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q',
        'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'ø', 'æ', 'å'
    ];

    private static readonly char[] ValidCharacters =
    [
        ' ', 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q',
        'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B', 'C', 'D', 'E', 'F',
        'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X',
        'Y', 'Z', 'æ', 'ø', 'å', 'Æ', 'Ø', 'Å'
    ];

    private readonly TownRepository _townRepository;
    private readonly List<PersonNameEntry> _persons;
    private readonly Random _random = new();

    public FakeInfoGenerator(TownRepository townRepository, IWebHostEnvironment environment)
    {
        _townRepository = townRepository;

        var filePath = Path.Combine(environment.ContentRootPath, PersonNamesPath);
        var json = File.ReadAllText(filePath);
        var names = JsonSerializer.Deserialize<FakePersonNames>(json);

        _persons = names?.Persons ?? [];
        if (_persons.Count == 0)
        {
            throw new InvalidOperationException("person-names.json does not contain any person entries.");
        }
    }

    public async Task<FakePerson> GenerateFakePersonAsync(CancellationToken cancellationToken = default)
    {
        var person = _persons[_random.Next(0, _persons.Count)];
        var birthDate = GenerateBirthDate();
        var cpr = GenerateCpr(birthDate, person.Gender);
        var address = await GenerateAddressAsync(cancellationToken);
        var phone = GeneratePhoneNumber();

        return new FakePerson
        {
            CPR = cpr,
            FirstName = person.FirstName,
            LastName = person.LastName,
            Gender = person.Gender,
            BirthDate = birthDate,
            Address = address,
            PhoneNumber = phone
        };
    }

    private string GenerateCpr(DateTime birthDate, string gender)
    {
        var finalDigit = _random.Next(0, 10);
        if (gender == GenderFeminine && finalDigit % 2 == 1)
        {
            finalDigit++;
        }

        return $"{birthDate:ddMMyy}{GetRandomDigit()}{GetRandomDigit()}{GetRandomDigit()}{finalDigit}";
    }

    private DateTime GenerateBirthDate()
    {
        var year = _random.Next(1900, DateTime.UtcNow.Year + 1);
        var month = _random.Next(1, 13);

        int day;
        if (month is 1 or 3 or 5 or 7 or 8 or 10 or 12)
        {
            day = _random.Next(1, 32);
        }
        else if (month is 4 or 6 or 9 or 11)
        {
            day = _random.Next(1, 31);
        }
        else
        {
            day = _random.Next(1, 29);
        }

        return new DateTime(year, month, day);
    }

    private async Task<Address> GenerateAddressAsync(CancellationToken cancellationToken)
    {
        var number = _random.Next(1, 1000).ToString();
        if (_random.Next(1, 11) < 3)
        {
            number += char.ToUpperInvariant(GetRandomText(1, false)[0]);
        }

        object floor = _random.Next(1, 11) < 4 ? "st" : _random.Next(1, 100);

        object door;
        var doorType = _random.Next(1, 21);
        if (doorType < 8)
        {
            door = "th";
        }
        else if (doorType < 15)
        {
            door = "tv";
        }
        else if (doorType < 17)
        {
            door = "mf";
        }
        else if (doorType < 19)
        {
            door = _random.Next(1, 51);
        }
        else
        {
            var prefix = LowerCaseLetters[_random.Next(0, LowerCaseLetters.Length)].ToString();
            var separator = doorType == 20 ? "-" : string.Empty;
            door = $"{prefix}{separator}{_random.Next(1, 1000)}";
        }

        var town = await _townRepository.GetRandomTownAsync(_random, cancellationToken);

        return new Address
        {
            Street = GetRandomText(40),
            Number = number,
            Floor = floor,
            Door = door,
            PostalCode = town.PostalCode,
            TownName = town.TownName
        };
    }

    private string GeneratePhoneNumber()
    {
        var prefix = PhonePrefixes[_random.Next(0, PhonePrefixes.Length)];
        var builder = new StringBuilder(prefix);

        while (builder.Length < 8)
        {
            builder.Append(GetRandomDigit());
        }

        return builder.ToString();
    }

    private string GetRandomText(int length, bool includeDanishCharacters = true)
    {
        var characters = ValidCharacters;
        if (!includeDanishCharacters)
        {
            characters =
            [
                ' ', 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q',
                'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B', 'C', 'D', 'E', 'F',
                'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X',
                'Y', 'Z'
            ];
        }

        var chars = new char[length];
        chars[0] = characters[_random.Next(1, characters.Length)];
        for (var index = 1; index < length; index++)
        {
            chars[index] = characters[_random.Next(0, characters.Length)];
        }

        return new string(chars);
    }

    private int GetRandomDigit() => _random.Next(0, 10);
}
