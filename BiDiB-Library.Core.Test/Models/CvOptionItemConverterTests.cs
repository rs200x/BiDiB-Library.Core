using System;
using System.IO;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using org.bidib.Net.Core.Models.Common;
using org.bidib.Net.Testing;

namespace org.bidib.Net.Core.Test.Models;

[TestClass]
[TestCategory(TestCategory.UnitTest)]
public class CvOptionItemConverterTests : TestClass<CvOptionItemConverter>
{
    protected override void OnTestInitialize()
    {
        base.OnTestInitialize();

        Target = new CvOptionItemConverter();
    }

    [TestMethod]
    public void ReadJson_WithBitType_ReturnsBitObject()
    {
        // Arrange
        const string json = """[{"type": "bit", "name": "Test Bit"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Length);
        Assert.IsInstanceOfType(result[0], typeof(Bit));
    }

    [TestMethod]
    public void ReadJson_WithBitSelectionType_ReturnsBitSelectionObject()
    {
        // Arrange
        const string json = """[{"type": "bitSelection", "name": "Test BitSelection"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Length);
        Assert.IsInstanceOfType(result[0], typeof(BitSelection));
    }

    [TestMethod]
    public void ReadJson_WithGroupType_ReturnsGroupObject()
    {
        // Arrange
        const string json = """[{"type": "group", "name": "Test Group"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Length);
        Assert.IsInstanceOfType(result[0], typeof(Group));
    }

    [TestMethod]
    public void ReadJson_WithPartialType_ReturnsPartialObject()
    {
        // Arrange
        const string json = """[{"type": "partial", "name": "Test Partial"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Length);
        Assert.IsInstanceOfType(result[0], typeof(Partial));
    }

    [TestMethod]
    public void ReadJson_WithUnknownType_SkipsObject()
    {
        // Arrange
        const string json = """[{"type": "unknown", "name": "Test Unknown"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Length);
    }

    [TestMethod]
    public void ReadJson_WithoutTypeProperty_SkipsObject()
    {
        // Arrange
        var json = """[{"name": "Test Without Type"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Length);
    }

    [TestMethod]
    public void ReadJson_WithMultipleValidObjects_ReturnsAllObjects()
    {
        // Arrange
        const string json = """[{"type": "bit", "name": "Bit1"}, {"type": "group", "name": "Group1"}]""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Length);
        Assert.IsInstanceOfType(result[0], typeof(Bit));
        Assert.IsInstanceOfType(result[1], typeof(Group));
    }

    [TestMethod]
    public void ReadJson_WithNonArrayToken_ReturnsEmptyArray()
    {
        // Arrange
        const string json = """{"type": "bit", "name": "Not an array"}""";
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read();
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(object[]), null, serializer) as object[];

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Length);
    }

    [TestMethod]
    public void WriteJson_ThrowsNotSupportedException()
    {
        // Arrange
        var writer = new JsonTextWriter(new StringWriter());
        var serializer = new JsonSerializer();

        // Act & Assert
        var action = () => Target.WriteJson(writer, Array.Empty<object>(), serializer);
        action.Should().Throw<NotSupportedException>();
    }

    [TestMethod]
    public void CanConvert_ReturnsTrue()
    {
        // Act
        var result = Target.CanConvert(typeof(object[]));

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void CanWrite_ReturnsFalse()
    {
        // Act & Assert
        Assert.IsFalse(Target.CanWrite);
    }
}