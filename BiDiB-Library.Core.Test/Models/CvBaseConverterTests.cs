using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using org.bidib.Net.Core.Models.Common;
using org.bidib.Net.Testing;

namespace org.bidib.Net.Core.Test.Models;

[TestClass]
[TestCategory(TestCategory.UnitTest)]
public class CvBaseConverterTests : TestClass<CvBaseConverter>
{
    protected override void OnTestInitialize()
    {
        base.OnTestInitialize();

        Target = new CvBaseConverter();
    }

    [TestMethod]
    public void ReadJson_WithNumberProperty_ReturnsCV()
    {
        // Arrange
        var json = """{"number": 1, "name": "Test CV"}""";
        var reader = new JsonTextReader(new StringReader(json));
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(CvBase), null, serializer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(Cv));
    }

    [TestMethod]
    public void ReadJson_WithoutNumberProperty_ReturnsCvGroup()
    {
        // Arrange
        var json = """{"name": "Test Group", "description": "Test Description"}""";
        var reader = new JsonTextReader(new StringReader(json));
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(CvBase), null, serializer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(CvGroup));
    }

    [TestMethod]
    public void ReadJson_WithNullNumberProperty_ReturnsCvGroup()
    {
        // Arrange
        var json = """{"number": null, "name": "Test Group"}""";
        var reader = new JsonTextReader(new StringReader(json));
        var serializer = new JsonSerializer();

        // Act
        var result = Target.ReadJson(reader, typeof(CvBase), null, serializer);

        // Assert
        Assert.IsInstanceOfType(result, typeof(CvGroup));
    }

    [TestMethod]
    public void WriteJson_ThrowsNotSupportedException()
    {
        // Arrange
        var writer = new JsonTextWriter(new StringWriter());
        var serializer = new JsonSerializer();

        // Act & Assert
        Assert.ThrowsException<NotSupportedException>(() =>
            Target.WriteJson(writer, new Cv(), serializer));
    }

    [TestMethod]
    public void CanConvert_ReturnsTrue()
    {
        // Act
        var result = Target.CanConvert(typeof(CvBase));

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