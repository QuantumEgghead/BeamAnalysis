# Beam Analysis

A simple C# Windows Forms program for comparing rectangular cantilever beams with a point load at the free end.

## Run in Visual Studio

1. Extract the ZIP. Open BeamAnalysis.sln in Visual Studio 2022.
2. Make sure the .NET desktop development workload and .NET 6 SDK/targeting packs are installed. .NET 6 is used to match the course environment; it is out of support and is not intended here for production deployment.
3. Restore NuGet packages if prompted. Set BeamAnalysis as the startup project if necessary. Press F5.
4. Enter the dimensions in mm and the force in N. Select a material and click Calculate and Add. Change the inputs and repeat to compare designs. Clear Results empties the table.
5. Open Test > Test Explorer and select Run All Tests (or run `dotnet test BeamAnalysis.sln` on Windows with the SDK installed).

The application has no external runtime libraries. The test project uses MSTest packages.

## Files

- Program.cs: starts the application.
- MainForm.cs: input validation, event handling and List<Beam> for comparison.
- MainForm.Designer.cs: standard Windows Forms controls.
- Material.cs: material name, elastic modulus and yield strength.
- Beam.cs: length, width, height, applied force and material.
- BeamAnalyzer.cs: moment of inertia, bending stress, deflection and factor of safety.
- BeamAnalyzerTests.cs: eight unit test methods for the calculations and invalid inputs.

## Equations and assumptions

I = b*h^3/12 (mm^4)

Stress = P*L*(h/2)/I (MPa)

Deflection = P*L^3/(3*E*I) (mm)

Factor of safety = yield strength / bending stress (dimensionless); zero load displays N/A.

Rectangular solid beam, ideal fixed support, concentrated tip load, constant cross section and material, linear elastic behavior and small deflections. Height is in the direction of bending. Shear, self-weight, buckling, stress concentrations, connection behavior and other failure modes are not evaluated. Large deflections or stress beyond yield are outside the model assumptions. This is an educational calculator, not a structural design certification tool.

Material presets use illustrative nominal values: steel E=200000 MPa, yield=250 MPa; aluminum 6061-T6 E=69000 MPa, yield=276 MPa. Actual properties depend on grade, product form and condition. Verify properties for real designs.

## Example comparison (expected values, not test execution results)

Length = 1000 mm; width = 30 mm; force = 100 N.

| Material | Height (mm) | Stress (MPa) | Deflection (mm) | Factor of safety |
|---|---:|---:|---:|---:|
| Steel | 50 | 8.000 | 0.5333 | 31.25 |
| Aluminum | 50 | 8.000 | 1.5459 | 34.50 |
| Aluminum | 65 | 4.7337 | 0.7036 | 58.305 |

## Source control

A .gitignore is included. Create your own Git repository from Visual Studio (Git > Create Git Repository), commit the initial code, and commit any subsequent changes. Push to GitHub if required. No remote repository or commit history is included in this ZIP.

## Verification status

The equations and expected results were independently checked numerically. The Windows application and C# tests have not been built or executed in the generation environment because the .NET SDK and Windows Forms runtime are unavailable there. Run the project and tests on Windows before submitting; report only actual test results.
