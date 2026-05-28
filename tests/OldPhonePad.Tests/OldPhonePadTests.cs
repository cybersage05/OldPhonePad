using Xunit;

namespace OldPhonePad.Tests;

public class OldPhonePadTests
{
    [Theory]
    [InlineData("33#",                  "E")]
    [InlineData("227*#",                "B")]
    [InlineData("4433555 555666#",      "HELLO")]
    [InlineData("8 88777444666*664#",   "TURING")]
    [InlineData("#",                    "")]
    [InlineData("2*#",                  "")]
    [InlineData("222 2 22#",            "CAB")]
    [InlineData("0#",                   " ")]
    public void OldPhonePadInput_ReturnsExpectedOutput(string input, string expected)
    {
        string actual = OldPhonePad.OldPhonePadInput(input);

        Assert.Equal(expected, actual);
    }
}
