using System.Security.Cryptography;

namespace PasswordGenerator;

/// <summary>Параметры, определяющие состав и длину генерируемого пароля.</summary>
public sealed record PasswordOptions
{
    /// <summary>Возвращает длину пароля в диапазоне от 4 до 128 символов.</summary>
    public int Length { get; init; }
    /// <summary>Возвращает признак использования прописных латинских букв.</summary>
    public bool Uppercase { get; init; }
    /// <summary>Возвращает признак использования строчных латинских букв.</summary>
    public bool Lowercase { get; init; }
    /// <summary>Возвращает признак использования цифр.</summary>
    public bool Digits { get; init; }
    /// <summary>Возвращает признак использования специальных символов.</summary>
    public bool Special { get; init; }

    /// <summary>Создаёт набор параметров генерации пароля.</summary>
    /// <param name="length">Длина пароля от 4 до 128 символов.</param>
    /// <param name="uppercase">Использовать ли прописные латинские буквы.</param>
    /// <param name="lowercase">Использовать ли строчные латинские буквы.</param>
    /// <param name="digits">Использовать ли цифры.</param>
    /// <param name="special">Использовать ли специальные символы.</param>
    public PasswordOptions(int length, bool uppercase, bool lowercase, bool digits, bool special) =>
        (Length, Uppercase, Lowercase, Digits, Special) = (length, uppercase, lowercase, digits, special);
}

/// <summary>Генерирует случайные пароли по заданным параметрам.</summary>
public sealed class PasswordService
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyz";
    private const string Numbers = "0123456789";
    private const string Specials = "!@#$%^&*()-_=+[]{}?";


    /// <summary>Создаёт пароль длиной от 4 до 128 символов и проверяет выбранные группы.</summary>
    /// <param name="options">Длина и разрешённые группы символов.</param>
    /// <returns>Случайный пароль, содержащий символы выбранных групп.</returns>
    /// <exception cref="ArgumentException">Если длина или набор групп недопустимы.</exception>
    /// <example><code>var password = new PasswordService().Generate(new(16, true, true, true, true));</code></example>
    public string Generate(PasswordOptions options)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        if (options.Length is < 4 or > 128) throw new ArgumentException("Длина должна быть от 4 до 128.");
        var groups = new[] { options.Uppercase ? Upper : "", options.Lowercase ? Lower : "", options.Digits ? Numbers : "", options.Special ? Specials : "" }.Where(x => x.Length > 0).ToArray();
        if (groups.Length == 0 || options.Length < groups.Length) throw new ArgumentException("Выберите хотя бы одну группу символов.");
        var chars = groups.Select(group => group[RandomNumberGenerator.GetInt32(group.Length)]).ToList();
        var all = string.Concat(groups);
        while (chars.Count < options.Length) chars.Add(all[RandomNumberGenerator.GetInt32(all.Length)]);
        return new string(chars.OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue)).ToArray());
    }
}

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Генератор паролей");
        Console.Write("Длина (4-128): ");
        if (!int.TryParse(Console.ReadLine(), out var length)) { Console.WriteLine("Ошибка: введите число."); return; }
        var service = new PasswordService();
        try
        {
            var password = service.Generate(new(length, true, true, true, true));
            Console.WriteLine($"Пароль: {password}");
        }
        catch (ArgumentException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    }
}
