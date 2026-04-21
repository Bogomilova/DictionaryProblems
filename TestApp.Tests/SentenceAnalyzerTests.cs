using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

namespace TestApp.Tests;

[TestFixture]
public class SentenceAnalyzerTests
{
    [Test]
    public void Test_Analyze_EmptyString_ReturnsEmptyDictionary()
    {
        // Arrange
        string input = string.Empty;

        // Act
        Dictionary<string, int> result = SentenceAnalyzer.Analyze(input);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
    }

    [Test]
    public void Test_Analyze_SingleLetter_ReturnsDictionaryWithSingleLetterEntry()
    {
        // Arrange
        string input = "M";

        // Act
        Dictionary<string, int> result = SentenceAnalyzer.Analyze(input);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result.ContainsKey("letters"), Is.True);
        Assert.That(result["letters"], Is.EqualTo(1));
    }

    [Test]
    public void Test_Analyze_SingleDigit_ReturnsDictionaryWithSingleDigitEntry()
    {
        // Arrange
        string input = "1";

        // Act
        Dictionary<string, int> result = SentenceAnalyzer.Analyze(input);

        // Assert
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result.ContainsKey("digits"), Is.True);
        Assert.That(result["digits"], Is.EqualTo(1));
    }

    [Test]
    public void Test_Analyze_WholeSentence_ReturnsDictionaryWithAllSymbolTypesCount()
    {
        // Arrange
        string input = "Maya 111!";

        // Act
        Dictionary<string, int> result = SentenceAnalyzer.Analyze(input);

        // Assert
        Assert.That(result.Count, Is.EqualTo(3));

        Assert.That(result.ContainsKey("letters"), Is.True);
        Assert.That(result.ContainsKey("digits"), Is.True);
        Assert.That(result.ContainsKey("special characters"), Is.True);

        Assert.That(result["letters"], Is.EqualTo(4));             
        Assert.That(result["digits"], Is.EqualTo(3));               
        Assert.That(result["special characters"], Is.EqualTo(1)); 
    }
}

