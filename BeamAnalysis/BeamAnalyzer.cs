using System;

namespace BeamAnalysis
{
    public class BeamAnalyzer
    {
        // Rectangular cross section (mm^4).
        public double MomentOfInertia(Beam beam)
        {
            return beam.Width * Math.Pow(beam.Height, 3) / 12.0;
        }

        // Maximum bending stress at the fixed end (MPa).
        public double CalculateStress(Beam beam)
        {
            double moment = beam.Force * beam.Length;
            double c = beam.Height / 2.0;
            return moment * c / MomentOfInertia(beam);
        }

        // Maximum deflection at the free end (mm).
        public double CalculateDeflection(Beam beam)
        {
            return beam.Force * Math.Pow(beam.Length, 3) /
                (3.0 * beam.Material.ElasticModulus * MomentOfInertia(beam));
        }

        // Maximum bending stress at a distance x from the fixed end (MPa).
        // M(x) = P * (L - x), so stress = M(x) * c / I.
        public double CalculateStressAt(Beam beam, double x)
        {
            ValidatePosition(beam, x);
            return CalculateStress(beam) * ((beam.Length - x) / beam.Length);
        }

        // Downward deflection at a distance x from the fixed end (mm).
        // Equivalent to P * x^2 * (3L - x) / (6EI).
        public double CalculateDeflectionAt(Beam beam, double x)
        {
            ValidatePosition(beam, x);
            double r = x / beam.Length;
            return CalculateDeflection(beam) * (r * r * (3 - r) / 2);
        }

        private void ValidatePosition(Beam beam, double x)
        {
            if (!double.IsFinite(x) || x < 0 || x > beam.Length)
                throw new ArgumentException("Position must be between 0 and the beam length.");
        }

        public double CalculateFactorOfSafety(Beam beam)
        {
            double stress = CalculateStress(beam);
            if (stress == 0)
                return double.PositiveInfinity;

            return beam.Material.YieldStrength / stress;
        }
    }
}