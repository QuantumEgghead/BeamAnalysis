using System;

namespace BeamAnalysis
{
    public class Material
    {
        public string Name { get; }
        public double ElasticModulus { get; }
        public double YieldStrength { get; }

        // Both material properties are in MPa.
        public Material(string name, double elasticModulus, double yieldStrength)
        {
            if (!double.IsFinite(elasticModulus) || elasticModulus <= 0)
                throw new ArgumentException("Elastic modulus must be positive.");
            if (!double.IsFinite(yieldStrength) || yieldStrength <= 0)
                throw new ArgumentException("Yield strength must be positive.");

            Name = name;
            ElasticModulus = elasticModulus;
            YieldStrength = yieldStrength;
        }
    }
}
