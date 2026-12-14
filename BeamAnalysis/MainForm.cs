using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BeamAnalysis
{
    public partial class MainForm : Form
    {
        private List<Beam> designs = new List<Beam>();
        private BeamAnalyzer analyzer = new BeamAnalyzer();

        public MainForm()
        {
            InitializeComponent();

            // Example material properties (MPa), not design allowables.
            materialBox.DisplayMember = "Name";
            materialBox.Items.Add(new Material("Steel (250 MPa)", 200000, 250));
            materialBox.Items.Add(new Material("Aluminum 6061-T6", 69000, 276));
            materialBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            double length, width, height, force;

            if (!double.TryParse(lengthBox.Text, out length) ||
                !double.TryParse(widthBox.Text, out width) ||
                !double.TryParse(heightBox.Text, out height) ||
                !double.TryParse(forceBox.Text, out force))
            {
                MessageBox.Show("Enter a number in each input box.");
                return;
            }

            try
            {
                Material material = (Material)materialBox.SelectedItem;
                Beam beam = new Beam(length, width, height, force, material);

                // Reject results outside the range of a double.
                double stress = analyzer.CalculateStress(beam);
                double deflection = analyzer.CalculateDeflection(beam);
                double safety = analyzer.CalculateFactorOfSafety(beam);
                if (!double.IsFinite(stress) || !double.IsFinite(deflection) ||
                    (force > 0 && (stress <= 0 || deflection <= 0 ||
                    !double.IsFinite(safety) || safety <= 0)))
                    throw new ArgumentException("These inputs are outside the calculation range.");

                designs.Add(beam);
                DisplayDesigns();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid input");
            }
        }

        private void DisplayDesigns()
        {
            resultsGrid.Rows.Clear();

            for (int i = 0; i < designs.Count; i++)
            {
                Beam beam = designs[i];
                double stress = analyzer.CalculateStress(beam);
                double deflection = analyzer.CalculateDeflection(beam);
                double safety = analyzer.CalculateFactorOfSafety(beam);

                resultsGrid.Rows.Add(i + 1, beam.Material.Name, beam.Length,
                    beam.Width, beam.Height, beam.Force, stress, deflection,
                    beam.Force == 0 ? "N/A" : safety.ToString("G5"));
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            designs.Clear();
            DisplayDesigns();
        }
    }
}
