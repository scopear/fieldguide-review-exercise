using FieldGuide.Core.Domain;
using FieldGuide.Core.Util;

namespace FieldGuide.Api.Data;

public static class SeedData
{
    public static readonly Guid FilterProcedureId = Guid.Parse("8c1d6a52-3f0e-4a8e-9d41-0b7f5d2c1a01");
    public static readonly Guid PumpProcedureId = Guid.Parse("8c1d6a52-3f0e-4a8e-9d41-0b7f5d2c1a02");

    public static void Seed()
    {
        var filter = new Procedure(FilterProcedureId, "Replace HVAC air filter", 1, new List<Step>
        {
            new(Guid.Parse("a0000000-0000-0000-0000-000000000101"), 1, "Power down unit", "Switch the unit off at the service disconnect.", true, false),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000102"), 2, "Swap filter", "Remove the old filter and insert the new one, arrow facing the blower.", true, true),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000103"), 3, "Restore power", "Switch the unit back on and confirm airflow.", true, false),
        });

        var pump = new Procedure(PumpProcedureId, "Centrifugal pump seal inspection", 2, new List<Step>
        {
            new(Guid.Parse("a0000000-0000-0000-0000-000000000201"), 1, "Lock out and tag out", "Apply LOTO to the pump motor.", true, false),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000202"), 2, "Close isolation valves", "Close suction and discharge valves.", true, false),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000203"), 3, "Drain casing", "Open the casing drain and let it empty fully.", true, false),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000204"), 4, "Inspect mechanical seal", "Check faces for scoring or heat checking.", true, true),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000205"), 5, "Check shaft sleeve", "Look for wear grooves under the seal.", true, true),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000206"), 6, "Reassemble and restore", "Reassemble, open valves, remove LOTO.", true, false),
            new(Guid.Parse("a0000000-0000-0000-0000-000000000207"), 7, "Record vibration reading", "Optional: take a vibration reading after restart.", false, false),
        });

        foreach (var p in new[] { filter, pump })
        {
            Db.Exec("INSERT OR IGNORE INTO procedures (id, name, version, steps_json) VALUES ('"
                + p.Id + "', '" + p.Name + "', " + p.Version + ", '" + Helpers.ToJson(p.Steps) + "')");
        }
    }
}
