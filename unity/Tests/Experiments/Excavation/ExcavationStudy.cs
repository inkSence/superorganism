using System;
using Superorganism.Application;
using Superorganism.Domain;

// IDs are local to this 2 × 2 × 2 study. Zero always replays the shipping settings.
internal static class ExcavationStudy
{
    internal static ExcavationRules Rules(int id)
    {
        if (id == 0) return ExcavationSettings.Workers;
        if (id >= 1000) return Candidate(id - 1000);
        if (id > 10) return Finalists(id);
        if (id < 1 || id > 8) throw new ArgumentOutOfRangeException(nameof(id));
        int factors = id - 1;
        return ExcavationSettings.Create(trafficSensitivity: (factors & 1) == 0 ? .08 : .35,
            siteFidelity: (factors & 2) == 0 ? .12 : .40, approachStrides: (factors & 4) == 0 ? 8 : 36);
    }

    // Space-filling search over the chamber model. Halton points depend only on the
    // identifier, so every candidate can be replayed without a parameter file.
    private static ExcavationRules Candidate(int id)
    {
        double Halton(int radix)
        {
            double f = 1, value = 0;
            for (int i = id + 20; i > 0; i /= radix) value += (f /= radix) * (i % radix);
            return value;
        }
        double Between(double u, double a, double b) => a + (b - a) * u;
        var chambers = new ChamberResponse(
            initiation: .003 * Math.Pow(30, Halton(2)), growth: Between(Halton(3), .3, 1),
            interval: (int)Between(Halton(5), 3, 15), span: Between(Halton(7), 10, 34),
            pitch: Between(Halton(11), .1, .9), elongation: Between(Halton(31), .5, 1),
            crowding: .4 * Halton(13), outbound: .3 * Halton(43), roomCost: 0);
        return ExcavationSettings.Create(trafficSensitivity: .08, siteFidelity: Between(Halton(17), 0, .2),
            approachStrides: 36, chambers: chambers, gravityPitch: Between(Halton(19), 1.26, 1.36),
            stepsPerContact: (int)Between(Halton(23), 160, 240), explorationTendency: Between(Halton(29), .002, .012),
            forkWork: 0, descent: Between(Halton(37), .5, 1), reluctance: 1 + (int)(2 * Halton(41)));
    }

    // Rounded settings of the four best candidates from each of the last two search rounds.
    private static ExcavationRules Finalists(int id) => id switch
    {
        11 => ExcavationSettings.For(DiggingBehavior.Lobed),
        12 => Finalist(0.069, 0.55, 5, 30.6, 0.13, 0.87, 0.13, 0.039,
            0.07, 1.35, 155, 0.0183, 0.44, 1),
        13 => Finalist(0.0169, 0.81, 6, 17.9, 0.77, 0.46, 0.01, 0.131,
            0.25, 1.29, 216, 0.0071, 0.63, 1),
        14 => Finalist(0.0031, 0.58, 21, 14.5, 0.7, 0.44, 0.47, 0.12,
            0.23, 1.29, 210, 0.0066, 0.61, 1),
        15 => Finalist(0.0573, 0.49, 12, 25.3, 0.25, 0.99, 0.21, 0.258,
            0.05, 1.31, 188, 0.0045, 0.66, 1),
        16 => Finalist(0.0042, 0.97, 7, 27.4, 0.77, 0.95, 0.3, 0.161,
            0.19, 1.26, 209, 0.0045, 0.56, 2),
        17 => ExcavationSettings.For(DiggingBehavior.Steep),
        18 => Finalist(0.0663, 0.73, 5, 23.9, 0.7, 0.94, 0.27, 0.154,
            0.18, 1.36, 206, 0.0041, 0.54, 2),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    private static ExcavationRules Finalist(double initiation, double growth, int interval, double span,
        double pitch, double elongation, double crowding, double outbound, double fidelity, double gravityPitch,
        int stepsPerContact, double exploration, double descent, int reluctance) =>
        ExcavationSettings.Create(.08, fidelity, 36,
            new ChamberResponse(initiation, growth, interval, span, pitch, elongation, crowding, outbound, roomCost: 0),
            gravityPitch, stepsPerContact, exploration, forkWork: 0, descent: descent, reluctance: reluctance);
}
