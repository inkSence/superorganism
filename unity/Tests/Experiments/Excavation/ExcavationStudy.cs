using System;
using Superorganism.Application;
using Superorganism.Domain;

// IDs are local to this 2 × 2 × 2 study. Zero always replays the shipping settings.
internal static class ExcavationStudy
{
    internal static ExcavationRules Rules(int id)
    {
        if (id == 0) return ExcavationSettings.Workers;
        if (id < 1 || id > 8) throw new ArgumentOutOfRangeException(nameof(id));
        int factors = id - 1;
        return ExcavationSettings.Create(trafficSensitivity: (factors & 1) == 0 ? .08 : .35,
            siteFidelity: (factors & 2) == 0 ? .12 : .40, approachStrides: (factors & 4) == 0 ? 8 : 36);
    }
}
