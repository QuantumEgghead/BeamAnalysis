using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BeamAnalysis
{
    public partial class MainForm : Form
    {
        private List<Beam> designs = new List<Beam>();
        private BeamAnalyzer analyzer = new BeamAnalyzer();
        private double? selectedPosition;
        private bool updatingGrid;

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
            updatingGrid = true;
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

            if (designs.Count > 0)
            {
                resultsGrid.ClearSelection();
                foreach (DataGridViewRow row in resultsGrid.Rows)
                {
                    if ((int)row.Cells[0].Value == designs.Count)
                    {
                        resultsGrid.CurrentCell = row.Cells[0];
                        row.Selected = true;
                        break;
                    }
                }
            }
            updatingGrid = false;
            ResultsGrid_SelectionChanged(this, EventArgs.Empty);
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            designs.Clear();
            DisplayDesigns();
        }

        // The design number stays with its row even if the table is sorted.
        private Beam GetSelectedBeam()
        {
            if (resultsGrid.SelectedRows.Count == 0)
                return null;

            object number = resultsGrid.SelectedRows[0].Cells[0].Value;
            if (!(number is int) || (int)number < 1 || (int)number > designs.Count)
                return null;

            return designs[(int)number - 1];
        }

        private void ResultsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (updatingGrid)
                return;

            Beam beam = GetSelectedBeam();
            selectedPosition = null;
            positionBox.Enabled = beam != null;
            pointButton.Enabled = beam != null;

            if (beam == null)
            {
                positionBox.Text = "";
                pointResultsLabel.Text = "Select a design to view its graphs.";
            }
            else
            {
                positionBox.Text = (beam.Length / 2).ToString();
                DisplayPoint(beam, beam.Length / 2);
            }

            graphPanel.Invalidate();
        }

        private void PositionBox_TextChanged(object sender, EventArgs e)
        {
            selectedPosition = null;
            if (GetSelectedBeam() != null)
                pointResultsLabel.Text = "Click Calculate at Point to update the results.";
            graphPanel.Invalidate();
        }

        private void PointButton_Click(object sender, EventArgs e)
        {
            Beam beam = GetSelectedBeam();
            if (beam == null)
                return;

            double x;
            if (!double.TryParse(positionBox.Text, out x))
            {
                MessageBox.Show("Enter a valid position in mm.");
                return;
            }

            try
            {
                DisplayPoint(beam, x);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid position");
            }
        }

        private void DisplayPoint(Beam beam, double x)
        {
            double stress = analyzer.CalculateStressAt(beam, x);
            double deflection = analyzer.CalculateDeflectionAt(beam, x);
            selectedPosition = x;
            pointResultsLabel.Text = "Design " + resultsGrid.SelectedRows[0].Cells[0].Value +
                $"   |   x = {x:G5} mm   |   Max bending stress = {stress:G5} MPa   |   Deflection = {deflection:G5} mm";
            graphPanel.Invalidate();
        }

        private void GraphPanel_Resize(object sender, EventArgs e)
        {
            graphPanel.Invalidate();
        }

        private void GraphPanel_Paint(object sender, PaintEventArgs e)
        {
            Beam beam = GetSelectedBeam();
            if (beam == null)
            {
                e.Graphics.DrawString("Add a design to display the graphs.", Font,
                    Brushes.Black, 12, 12);
                return;
            }

            int half = graphPanel.ClientSize.Width / 2;
            DrawGraph(e.Graphics, new Rectangle(0, 0, half, graphPanel.ClientSize.Height), beam, true);
            DrawGraph(e.Graphics, new Rectangle(half, 0, graphPanel.ClientSize.Width - half,
                graphPanel.ClientSize.Height), beam, false);
        }

        // Draw a graph by joining 51 calculated points along the beam.
        private void DrawGraph(Graphics g, Rectangle area, Beam beam, bool stressGraph)
        {
            int left = area.Left + 72;
            int right = area.Right - 24;
            int top = area.Top + 35;
            int bottom = area.Bottom - 48;
            if (right <= left || bottom <= top)
                return;

            double maximum = stressGraph ? analyzer.CalculateStress(beam) :
                analyzer.CalculateDeflection(beam);
            double scale = maximum > 0 ? maximum : 1;
            string title = stressGraph ? "Max Bending Stress (MPa)" : "Downward Deflection (mm)";
            Pen curvePen = stressGraph ? Pens.Firebrick : Pens.SteelBlue;

            g.DrawString(title, Font, Brushes.Black, area.Left + 12, area.Top + 8);

            // Axes and tick labels.
            for (int i = 0; i <= 4; i++)
            {
                int y = bottom - (bottom - top) * i / 4;
                g.DrawLine(Pens.Gainsboro, left, y, right, y);
                g.DrawString((scale * (i / 4.0)).ToString("G4"), Font, Brushes.Black, area.Left + 5, y - 8);
            }
            g.DrawLine(Pens.Black, left, top, left, bottom);
            g.DrawLine(Pens.Black, left, bottom, right, bottom);

            for (int i = 0; i <= 4; i++)
            {
                int xPixel = left + (right - left) * i / 4;
                string label = (beam.Length * (i / 4.0)).ToString("G4");
                g.DrawLine(Pens.Black, xPixel, bottom, xPixel, bottom + 4);
                g.DrawString(label, Font, Brushes.Black, xPixel - g.MeasureString(label, Font).Width / 2, bottom + 5);
            }
            g.DrawString("Distance from fixed end (mm)", Font, Brushes.Black, left, bottom + 25);

            PointF[] points = new PointF[51];
            for (int i = 0; i < points.Length; i++)
            {
                double x = beam.Length * (i / 50.0);
                double value = stressGraph ? analyzer.CalculateStressAt(beam, x) :
                    analyzer.CalculateDeflectionAt(beam, x);
                points[i] = new PointF(left + (right - left) * i / 50f,
                    bottom - (float)(value / scale * (bottom - top)));
            }
            g.DrawLines(curvePen, points);

            // Mark the position entered by the user.
            if (selectedPosition.HasValue)
            {
                double x = selectedPosition.Value;
                double value = stressGraph ? analyzer.CalculateStressAt(beam, x) :
                    analyzer.CalculateDeflectionAt(beam, x);
                float px = left + (float)(x / beam.Length * (right - left));
                float py = bottom - (float)(value / scale * (bottom - top));
                g.DrawLine(Pens.Gray, px, top, px, bottom);
                g.FillEllipse(Brushes.Black, px - 4, py - 4, 8, 8);
            }
        }
    }
}
