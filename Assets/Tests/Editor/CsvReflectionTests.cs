using NUnit.Framework;
using System.Collections.Generic;

public class CsvReflectionTests
{
    class CsvRow
    {
        public int id;
        public string name;
        public string desc;
    }

    [Test]
    public void ParseText_HandlesEscapedQuotesAndCommas()
    {
        string csv = "id,name,desc\n1,\"Hello, \"\"World\"\"\",\"A field with comma\"\n";
        var rows = CsvReflectionMapper.ParseText<CsvRow>(csv);
        Assert.AreEqual(1, rows.Count);
        Assert.AreEqual(1, rows[0].id);
        Assert.AreEqual("Hello, \"World\"", rows[0].name);
        Assert.AreEqual("A field with comma", rows[0].desc);
    }
}
