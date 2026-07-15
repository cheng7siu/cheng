using System;
using NXOpen;
using NXOpen.Features;

public class AutoBracketPlugin
{
    public static void Main(string[] args)
    {
        try
        {
            Session sess = Session.GetSession();
            ListingWindow lw = sess.ListingWindow;
            lw.Open();

            // Create a new part to ensure clean state
            string partName = "AutoBracket_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".prt";
            lw.WriteLine("Creating new part: " + partName);
            Part part = sess.Parts.NewDisplay(partName, NXOpen.Part.Units.Millimeters);

            lw.WriteLine("=== AutoBracketPlugin ===");

            lw.WriteLine("Step 1: Base plate");
            BlockFeatureBuilder bb = part.Features.CreateBlockFeatureBuilder(null);
            bb.SetOriginAndLengths(new Point3d(0, 0, 0), "120", "80", "12");
            bb.CommitFeature();
            bb.Destroy();
            lw.WriteLine("  Bodies: " + part.Bodies.ToArray().Length);

            lw.WriteLine("Step 2: Wall");
            Body b = part.Bodies.ToArray()[0];
            BlockFeatureBuilder bw = part.Features.CreateBlockFeatureBuilder(null);
            bw.SetOriginAndLengths(new Point3d(0, 65, 12), "120", "15", "100");
            bw.Target = b;
            bw.BooleanType = Feature.BooleanType.Unite;
            bw.CommitFeature();
            bw.Destroy();
            lw.WriteLine("  Bodies: " + part.Bodies.ToArray().Length);

            lw.WriteLine("Step 3: Ribs");
            b = part.Bodies.ToArray()[0];
            for (int i = 1; i <= 2; i++)
            {
                double xp = 40.0 * i - 5.0;
                BlockFeatureBuilder br = part.Features.CreateBlockFeatureBuilder(null);
                br.SetOriginAndLengths(new Point3d(xp, 57, 12), "10", "8", "60");
                br.Target = b;
                br.BooleanType = Feature.BooleanType.Unite;
                br.CommitFeature();
                br.Destroy();
            }
            lw.WriteLine("  Bodies: " + part.Bodies.ToArray().Length);

            lw.WriteLine("Step 4: Hole");
            b = part.Bodies.ToArray()[0];
            BlockFeatureBuilder hb = part.Features.CreateBlockFeatureBuilder(null);
            hb.SetOriginAndLengths(new Point3d(52, 32, -5), "16", "16", "25");
            hb.Target = b;
            hb.BooleanType = Feature.BooleanType.Subtract;
            hb.CommitFeature();
            hb.Destroy();
            lw.WriteLine("  Bodies: " + part.Bodies.ToArray().Length);

            lw.WriteLine("Step 5: Fit view");
            part.ModelingViews.WorkView.Fit();
            lw.WriteLine("SUCCESS!");
        }
        catch (Exception ex)
        {
            Session s = Session.GetSession();
            ListingWindow l = s.ListingWindow;
            l.Open();
            l.WriteLine("ERROR: " + ex.Message);
        }
    }
}
