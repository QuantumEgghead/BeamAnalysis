using System;
using BeamAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BeamAnalysis.Tests
{
    [TestClass]
    public class BeamAnalyzerTests
    {
        private BeamAnalyzer analyzer = new BeamAnalyzer();
        private Material steel = new Material("Steel", 200000, 250);
        private Material aluminum = new Material("Aluminum 6061-T6", 69000, 276);

        [TestMethod]
        public void MomentOfInertiaTest()
        {
            Beam beam = new Beam(1000, 30, 50, 100, steel);
            Assert.AreEqual(312500.0, analyzer.MomentOfInertia(beam), 0.001);
        }

        [TestMethod]
        public void SteelBeamTest()
        {
            Beam beam = new Beam(1000, 30, 50, 100, steel);
            Assert.AreEqual(8.0, analyzer.CalculateStress(beam), 0.001);
            Assert.AreEqual(0.533333, analyzer.CalculateDeflection(beam), 0.0001);
            Assert.AreEqual(31.25, analyzer.CalculateFactorOfSafety(beam), 0.001);
        }

        [TestMethod]
        public void AluminumBeamTest()
        {
            Beam beam = new Beam(1000, 30, 50, 100, aluminum);
            Assert.AreEqual(8.0, analyzer.CalculateStress(beam), 0.001);
            Assert.AreEqual(1.545894, analyzer.CalculateDeflection(beam), 0.0001);
            Assert.AreEqual(34.5, analyzer.CalculateFactorOfSafety(beam), 0.001);
        }

        [TestMethod]
        public void TallerBeamTest()
        {
            Beam beam = new Beam(1000, 30, 65, 100, aluminum);
            Assert.AreEqual(4.733728, analyzer.CalculateStress(beam), 0.0001);
            Assert.AreEqual(0.703638, analyzer.CalculateDeflection(beam), 0.001);
        }

        [TestMethod]
        public void ZeroLoadTest()
        {
            Beam beam = new Beam(1000, 30, 50, 0, steel);
            Assert.AreEqual(0.0, analyzer.CalculateStress(beam), 0.0001);
            Assert.AreEqual(0.0, analyzer.CalculateDeflection(beam), 0.0001);
            Assert.IsTrue(double.IsPositiveInfinity(analyzer.CalculateFactorOfSafety(beam)));
        }

        [TestMethod]
        public void StressAtPositionTest()
        {
            Beam beam = new Beam(1000, 30, 50, 100, steel);
            Assert.AreEqual(8.0, analyzer.CalculateStressAt(beam, 0), 0.0001);
            Assert.AreEqual(4.0, analyzer.CalculateStressAt(beam, 500), 0.0001);
            Assert.AreEqual(0.0, analyzer.CalculateStressAt(beam, 1000), 0.0001);
        }

        [TestMethod]
        public void DeflectionAtPositionTest()
        {
            Beam beam = new Beam(1000, 30, 50, 100, steel);
            Assert.AreEqual(0.0, analyzer.CalculateDeflectionAt(beam, 0), 0.0001);
            Assert.AreEqual(0.166667, analyzer.CalculateDeflectionAt(beam, 500), 0.0001);
            Assert.AreEqual(0.533333, analyzer.CalculateDeflectionAt(beam, 1000), 0.0001);
        }

        [TestMethod]
        public void ZeroLoadAtPositionTest()
        {
            Beam beam = new Beam(1000, 30, 50, 0, steel);
            Assert.AreEqual(0.0, analyzer.CalculateStressAt(beam, 500), 0.0001);
            Assert.AreEqual(0.0, analyzer.CalculateDeflectionAt(beam, 500), 0.0001);
        }

        [TestMethod]
        public void InvalidPositionTest()
        {
            Beam beam = new Beam(1000, 30, 50, 100, steel);
            Assert.ThrowsException<ArgumentException>(() => analyzer.CalculateStressAt(beam, -1));
            Assert.ThrowsException<ArgumentException>(() => analyzer.CalculateStressAt(beam, 1001));
            Assert.ThrowsException<ArgumentException>(() => analyzer.CalculateDeflectionAt(beam, double.NaN));
            Assert.ThrowsException<ArgumentException>(() => analyzer.CalculateDeflectionAt(beam, double.PositiveInfinity));
            Assert.ThrowsException<ArgumentException>(() => analyzer.CalculateDeflectionAt(beam, -1));
            Assert.ThrowsException<ArgumentException>(() => analyzer.CalculateDeflectionAt(beam, 1001));
        }

        [TestMethod]
        public void InvalidDimensionsTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Beam(0, 30, 50, 100, steel));
            Assert.ThrowsException<ArgumentException>(() => new Beam(1000, -30, 50, 100, steel));
            Assert.ThrowsException<ArgumentException>(() => new Beam(1000, 30, 0, 100, steel));
            Assert.ThrowsException<ArgumentException>(() => new Beam(1000, 30, double.NaN, 100, steel));
        }

        [TestMethod]
        public void InvalidLoadTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Beam(1000, 30, 50, -100, steel));
            Assert.ThrowsException<ArgumentException>(() => new Beam(1000, 30, 50, double.PositiveInfinity, steel));
        }

        [TestMethod]
        public void InvalidMaterialTest()
        {
            Assert.ThrowsException<ArgumentException>(() => new Material("Invalid", 0, 250));
            Assert.ThrowsException<ArgumentException>(() => new Material("Invalid", 200000, -1));
            Assert.ThrowsException<ArgumentException>(() => new Beam(1000, 30, 50, 100, null));
        }
    }
}