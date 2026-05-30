using NUnit.Framework;

namespace Base64Tests;

/// <summary>
/// Mirrors the static Base64Encode/Base64Decode methods from Assets/Base64.cs
/// so they can be tested without Unity dependencies.
/// </summary>
public static class Base64Helper
{
    public static string Base64Encode(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
        return System.Convert.ToBase64String(plainTextBytes);
    }

    public static string Base64Decode(string base64EncodedData)
    {
        if (string.IsNullOrEmpty(base64EncodedData))
            return string.Empty;

        var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
        return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
    }
}

[TestFixture]
public class Base64EncodeTests
{
    [Test]
    public void Encode_NullInput_ReturnsEmptyString()
    {
        var result = Base64Helper.Base64Encode(null);
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void Encode_EmptyString_ReturnsEmptyString()
    {
        var result = Base64Helper.Base64Encode(string.Empty);
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void Encode_SimpleText_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("Hello");
        Assert.That(result, Is.EqualTo("SGVsbG8="));
    }

    [Test]
    public void Encode_HelloWorld_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("Hello, World!");
        Assert.That(result, Is.EqualTo("SGVsbG8sIFdvcmxkIQ=="));
    }

    [Test]
    public void Encode_SingleCharacter_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("A");
        Assert.That(result, Is.EqualTo("QQ=="));
    }

    [Test]
    public void Encode_WhitespaceOnly_ReturnsBase64EncodedWhitespace()
    {
        var result = Base64Helper.Base64Encode(" ");
        Assert.That(result, Is.EqualTo("IA=="));
    }

    [Test]
    public void Encode_SpecialCharacters_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("!@#$%^&*()");
        Assert.That(result, Is.EqualTo("IUAjJCVeJiooKQ=="));
    }

    [Test]
    public void Encode_UnicodeCharacters_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("こんにちは");
        Assert.That(result, Is.EqualTo("44GT44KT44Gr44Gh44Gv"));
    }

    [Test]
    public void Encode_NumericString_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("12345");
        Assert.That(result, Is.EqualTo("MTIzNDU="));
    }

    [Test]
    public void Encode_Newlines_ReturnsCorrectBase64()
    {
        var result = Base64Helper.Base64Encode("line1\nline2");
        Assert.That(result, Is.EqualTo("bGluZTEKbGluZTI="));
    }
}

[TestFixture]
public class Base64DecodeTests
{
    [Test]
    public void Decode_NullInput_ReturnsEmptyString()
    {
        var result = Base64Helper.Base64Decode(null);
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void Decode_EmptyString_ReturnsEmptyString()
    {
        var result = Base64Helper.Base64Decode(string.Empty);
        Assert.That(result, Is.EqualTo(string.Empty));
    }

    [Test]
    public void Decode_ValidBase64_ReturnsOriginalText()
    {
        var result = Base64Helper.Base64Decode("SGVsbG8=");
        Assert.That(result, Is.EqualTo("Hello"));
    }

    [Test]
    public void Decode_HelloWorld_ReturnsOriginalText()
    {
        var result = Base64Helper.Base64Decode("SGVsbG8sIFdvcmxkIQ==");
        Assert.That(result, Is.EqualTo("Hello, World!"));
    }

    [Test]
    public void Decode_InvalidBase64_ThrowsFormatException()
    {
        Assert.Throws<System.FormatException>(() => Base64Helper.Base64Decode("not-valid-base64!!!"));
    }
}

[TestFixture]
public class Base64RoundTripTests
{
    [TestCase("Hello")]
    [TestCase("Hello, World!")]
    [TestCase("12345")]
    [TestCase("!@#$%^&*()")]
    [TestCase("こんにちは")]
    [TestCase(" ")]
    [TestCase("line1\nline2")]
    public void RoundTrip_EncodeAndDecode_ReturnsOriginalString(string input)
    {
        var encoded = Base64Helper.Base64Encode(input);
        var decoded = Base64Helper.Base64Decode(encoded);
        Assert.That(decoded, Is.EqualTo(input));
    }
}
