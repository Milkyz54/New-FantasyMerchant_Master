using NUnit.Framework;
using System.Collections.Generic;

public class CsvReflectionTests
{
    [Test]
    public void SplitRow_HandlesEscapedQuotes()
    {
        var line = "1,\"Hello, \"\"World\"\"\",3";
        var parts = CsvReflectionMapper.SplitRow(line);
        Assert.AreEqual(3, parts.Length);
        Assert.AreEqual("1", parts[0]);
        Assert.AreEqual("Hello, \"World\"", parts[1]);
        Assert.AreEqual("3", parts[2]);
    }
}
