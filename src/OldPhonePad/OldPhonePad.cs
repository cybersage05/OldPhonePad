using System.Text;

namespace OldPhonePad;

/// <summary>
/// Simulates multi-tap text input on a classic 12-key mobile phone keypad.
/// </summary>
/// <remarks>
/// <para>
/// Each numeric key maps to a set of characters. Pressing the same key
/// repeatedly cycles through its characters. To type two consecutive
/// characters from the same key, insert a space between the press groups.
/// </para>
/// <para>Keypad character mapping:</para>
/// <list type="table">
///   <listheader><term>Key</term><description>Characters</description></listheader>
///   <item><term>1</term><description>.,!?-</description></item>
///   <item><term>2</term><description>ABC</description></item>
///   <item><term>3</term><description>DEF</description></item>
///   <item><term>4</term><description>GHI</description></item>
///   <item><term>5</term><description>JKL</description></item>
///   <item><term>6</term><description>MNO</description></item>
///   <item><term>7</term><description>PQRS</description></item>
///   <item><term>8</term><description>TUV</description></item>
///   <item><term>9</term><description>WXYZ</description></item>
///   <item><term>0</term><description>(space)</description></item>
/// </list>
/// <para>Special input characters:</para>
/// <list type="bullet">
///   <item><description>
///     <c> </c> (space) — separator; flushes the current key so the next press
///     of the same key starts a new character rather than cycling further.
///   </description></item>
///   <item><description>
///     <c>*</c> — backspace; flushes the current key then deletes the last
///     character from the output buffer.
///   </description></item>
///   <item><description>
///     <c>#</c> — send; flushes the current key and returns the accumulated result.
///     Any characters after <c>#</c> are ignored.
///   </description></item>
/// </list>
/// </remarks>
public static class OldPhonePad
{
    private static readonly Dictionary<char, string> Keypad = new()
    {
        ['1'] = ".,!?-",
        ['2'] = "ABC",
        ['3'] = "DEF",
        ['4'] = "GHI",
        ['5'] = "JKL",
        ['6'] = "MNO",
        ['7'] = "PQRS",
        ['8'] = "TUV",
        ['9'] = "WXYZ",
        ['0'] = " ",
    };

    /// <summary>
    /// Decodes a sequence of old-phone key presses into the intended text.
    /// </summary>
    /// <param name="input">
    /// The raw key-press string, terminated by <c>#</c>.
    /// Valid characters are <c>0–9</c>, <c>*</c>, <c>#</c>, and <c> </c> (space).
    /// </param>
    /// <returns>
    /// The decoded text produced by the key presses before the first <c>#</c>.
    /// Returns an empty string if no characters were entered or all were deleted.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="input"/> is <see langword="null"/>.
    /// </exception>
    public static string OldPhonePadInput(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var result = new StringBuilder();
        char activeKey = '\0';
        int pressCount = 0;

        void Flush()
        {
            if (activeKey != '\0')
            {
                string chars = Keypad[activeKey];
                result.Append(chars[(pressCount - 1) % chars.Length]);
            }
            activeKey = '\0';
            pressCount = 0;
        }

        foreach (char c in input)
        {
            switch (c)
            {
                case '#':
                    Flush();
                    return result.ToString();

                case '*':
                    Flush();
                    if (result.Length > 0)
                        result.Remove(result.Length - 1, 1);
                    break;

                case ' ':
                    Flush();
                    break;

                default:
                    if (!Keypad.ContainsKey(c))
                        break;

                    if (c == activeKey)
                    {
                        pressCount++;
                    }
                    else
                    {
                        Flush();
                        activeKey = c;
                        pressCount = 1;
                    }
                    break;
            }
        }

        // Input with no '#' — return whatever was accumulated
        Flush();
        return result.ToString();
    }
}
