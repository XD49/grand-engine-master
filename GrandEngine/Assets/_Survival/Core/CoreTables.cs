[assembly: GE.Survival.Core.TablesFrom(typeof(GE.Survival.Core.CoreTables))]

namespace GE.Survival.Core
{
    // TABLE-READER-1: Core's tables. 'example' is the test table: nothing in the game reads it (it proves the reader loads in every scene).
    static class CoreTables
    {
        static void Tables() => TableReader.Define(new TableSpec("example")
            .Text("name", maxLen: 40).Number("kg", 0f, 500f).Whole("stack", 1, 999).List("tags", maxItems: 8, mayBeEmpty: true).Pairs("parts", 1f, 99f, maxItems: 6));
    }
}
