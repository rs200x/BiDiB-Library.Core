using System;
using System.IO;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using org.bidib.Net.Core.Models.BiDiB;
using org.bidib.Net.Testing;

namespace org.bidib.Net.Core.Test.Models;

[TestClass]
[TestCategory(TestCategory.UnitTest)]
public class MacroParameterConverterTests : TestClass<MacroParameterConverter>
{
    protected override void OnTestInitialize()
    {
        base.OnTestInitialize();
        Target = new MacroParameterConverter();
    }

    [TestMethod]
    public void CanConvert_ReturnsTrue() =>
        Target.CanConvert(typeof(MacroParameter[])).Should().BeTrue();

    [TestMethod]
    public void CanWrite_ReturnsFalse() =>
        Target.CanWrite.Should().BeFalse();

    [TestMethod]
    public void WriteJson_ThrowsNotSupportedException()
    {
        var action = () => Target.WriteJson(new JsonTextWriter(new StringWriter()), Array.Empty<MacroParameter>(), new JsonSerializer());
        action.Should().Throw<NotSupportedException>();
    }

    [TestMethod]
    public void ReadJson_NotStartArray_ReturnsEmptyArray()
    {
        var reader = new JsonTextReader(new StringReader("null"));
        reader.Read();
        var result = (MacroParameter[])Target.ReadJson(reader, typeof(MacroParameter[]), null, new JsonSerializer());
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_EmptyArray_ReturnsEmptyArray()
    {
        var result = Deserialize("[]");
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_ElementWithoutTypeProperty_IsSkipped()
    {
        var result = Deserialize("""[{"speed": 5}]""");
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_UnknownType_IsSkipped()
    {
        var result = Deserialize("""[{"type": 99}]""");
        result.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow("""{"type": 1, "speed": 10}""", typeof(MacroParameterSlowdown))]
    [DataRow("""{"type": 2, "repetitions": 5}""", typeof(MacroParameterRepeat))]
    [DataRow("""{"type": 3, "isEnabled": true}""", typeof(MacroParameterClockStart))]
    public void ReadJson_KnownType_ReturnsCorrectSubtype(string element, Type expectedType)
    {
        var result = Deserialize($"[{element}]");
        result.Should().HaveCount(1);
        result[0].Should().BeOfType(expectedType);
    }

    [TestMethod]
    public void ReadJson_PopulatesSlowdownProperties()
    {
        var result = Deserialize("""[{"type": 1, "speed": 42}]""");
        var item = result[0].Should().BeOfType<MacroParameterSlowdown>().Subject;
        item.Speed.Should().Be(42);
    }

    [TestMethod]
    public void ReadJson_PopulatesRepeatProperties()
    {
        var result = Deserialize("""[{"type": 2, "repetitions": 7}]""");
        var item = result[0].Should().BeOfType<MacroParameterRepeat>().Subject;
        item.Repetitions.Should().Be(7);
    }

    [TestMethod]
    public void ReadJson_PopulatesClockStartProperties()
    {
        var result = Deserialize("""[{"type": 3, "isEnabled": true, "weekday": "Mon", "hour": "08", "minute": "30"}]""");
        var item = result[0].Should().BeOfType<MacroParameterClockStart>().Subject;
        item.IsEnabled.Should().BeTrue();
        item.Weekday.Should().Be("Mon");
        item.Hour.Should().Be("08");
        item.Minute.Should().Be("30");
    }

    [TestMethod]
    public void ReadJson_MultipleElements_ReturnsAllItems()
    {
        var result = Deserialize("""[{"type": 1, "speed": 5},{"type": 2, "repetitions": 3},{"type": 3}]""");
        result.Should().HaveCount(3);
        result[0].Should().BeOfType<MacroParameterSlowdown>();
        result[1].Should().BeOfType<MacroParameterRepeat>();
        result[2].Should().BeOfType<MacroParameterClockStart>();
    }

    [TestMethod]
    public void ReadJson_MixedKnownAndUnknown_SkipsUnknown()
    {
        var result = Deserialize("""[{"type": 1},{"type": 99},{"type": 2}]""");
        result.Should().HaveCount(2);
        result[0].Should().BeOfType<MacroParameterSlowdown>();
        result[1].Should().BeOfType<MacroParameterRepeat>();
    }

    private MacroParameter[] Deserialize(string json)
    {
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read(); // advance to StartArray, matching what Newtonsoft.Json does before invoking converters
        return (MacroParameter[])Target.ReadJson(reader, typeof(MacroParameter[]), null, new JsonSerializer());
    }
}
