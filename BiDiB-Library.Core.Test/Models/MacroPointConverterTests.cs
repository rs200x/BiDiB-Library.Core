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
public class MacroPointConverterTests : TestClass<MacroPointConverter>
{
    protected override void OnTestInitialize()
    {
        base.OnTestInitialize();
        Target = new MacroPointConverter();
    }

    [TestMethod]
    public void CanConvert_ReturnsTrue() =>
        Target.CanConvert(typeof(MacroPoint[])).Should().BeTrue();

    [TestMethod]
    public void CanWrite_ReturnsFalse() =>
        Target.CanWrite.Should().BeFalse();

    [TestMethod]
    public void WriteJson_ThrowsNotSupportedException()
    {
        var action = () => Target.WriteJson(new JsonTextWriter(new StringWriter()), Array.Empty<MacroPoint>(), new JsonSerializer());
        action.Should().Throw<NotSupportedException>();
    }

    [TestMethod]
    public void ReadJson_NotStartArray_ReturnsEmptyArray()
    {
        var reader = new JsonTextReader(new StringReader("null"));
        reader.Read();
        var result = (MacroPoint[])Target.ReadJson(reader, typeof(MacroPoint[]), null, new JsonSerializer());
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
        var result = Deserialize("""[{"number": 1}]""");
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_UnknownType_IsSkipped()
    {
        var result = Deserialize("""[{"type": 0}]"""); // MacroPointType.Unknown
        result.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow("""{"type": 1}""", typeof(MacroPointAccessoryNotification))]
    [DataRow("""{"type": 2}""", typeof(MacroPointCriticalSection))]
    [DataRow("""{"type": 3}""", typeof(MacroPointServoMoveQuery))]
    [DataRow("""{"type": 4}""", typeof(MacroPointDelay))]
    [DataRow("""{"type": 5}""", typeof(MacroPointFlag))]
    [DataRow("""{"type": 6}""", typeof(MacroPointInput))]
    [DataRow("""{"type": 7}""", typeof(MacroPointMacro))]
    [DataRow("""{"type": 8}""", typeof(MacroPointOutputAnalog))]
    [DataRow("""{"type": 9}""", typeof(MacroPointOutputBacklight))]
    [DataRow("""{"type": 10}""", typeof(MacroPointOutputLight))]
    [DataRow("""{"type": 11}""", typeof(MacroPointOutputSwitchPair))]
    [DataRow("""{"type": 12}""", typeof(MacroPointOutputMotor))]
    [DataRow("""{"type": 13}""", typeof(MacroPointOutputServo))]
    [DataRow("""{"type": 14}""", typeof(MacroPointOutputSound))]
    [DataRow("""{"type": 15}""", typeof(MacroPointOutputSwitch))]
    public void ReadJson_KnownType_ReturnsCorrectSubtype(string element, Type expectedType)
    {
        var result = Deserialize($"[{element}]");
        result.Should().HaveCount(1);
        result[0].Should().BeOfType(expectedType);
    }

    [TestMethod]
    public void ReadJson_PopulatesDelayProperties()
    {
        var result = Deserialize("""[{"type": 4, "number": 2, "delay": 500}]""");
        var item = result[0].Should().BeOfType<MacroPointDelay>().Subject;
        item.Number.Should().Be(2);
        item.Delay.Should().Be(500);
    }

    [TestMethod]
    public void ReadJson_PopulatesOutputServoProperties()
    {
        var result = Deserialize("""[{"type": 13, "number": 1, "outputNumber": 3, "position": 90}]""");
        var item = result[0].Should().BeOfType<MacroPointOutputServo>().Subject;
        item.Number.Should().Be(1);
        item.OutputNumber.Should().Be(3);
        item.Position.Should().Be(90);
    }

    [TestMethod]
    public void ReadJson_MultipleElements_ReturnsAllItems()
    {
        var result = Deserialize("""[{"type": 4},{"type": 5},{"type": 6}]""");
        result.Should().HaveCount(3);
        result[0].Should().BeOfType<MacroPointDelay>();
        result[1].Should().BeOfType<MacroPointFlag>();
        result[2].Should().BeOfType<MacroPointInput>();
    }

    [TestMethod]
    public void ReadJson_MixedKnownAndUnknown_SkipsUnknown()
    {
        var result = Deserialize("""[{"type": 4},{"type": 0},{"type": 6}]""");
        result.Should().HaveCount(2);
        result[0].Should().BeOfType<MacroPointDelay>();
        result[1].Should().BeOfType<MacroPointInput>();
    }

    private MacroPoint[] Deserialize(string json)
    {
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read(); // advance to StartArray, matching what Newtonsoft.Json does before invoking converters
        return (MacroPoint[])Target.ReadJson(reader, typeof(MacroPoint[]), null, new JsonSerializer());
    }
}
