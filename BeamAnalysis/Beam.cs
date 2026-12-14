using System;

namespace BeamAnalysis
{
    public class Beam
    {
        public double Length { get; }
        public double Width { get; }
        public double Height { get; }
        public double Force { get; }
        public Material Material { get; }

        // Dimensions are in mm and the force is in N.
        public Beam(double length, double width, double height, double force,
            Material material)
        {
            if (!double.IsFinite(length) || length <= 0)
                throw new ArgumentException("Length must be positive.");
            if (!double.IsFinite(width) || width <= 0)
                throw new ArgumentException("Width must be positive.");
            if (!double.IsFinite(height) || height <= 0)
                throw new ArgumentException("Height must be positive.");
            if (!double.IsFinite(force) || force < 0)
                throw new ArgumentException("Force cannot be negative or non-finite.");
            if (material == null)
                throw new ArgumentException("Select a material.");

            Length = length;
            Width = width;
            Height = height;
            Force = force;
            Material = material;
        }
    }
}
