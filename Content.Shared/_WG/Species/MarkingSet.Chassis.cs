namespace Content.Shared.Humanoid.Markings;

public sealed partial class MarkingSet
{
    /// <summary>
    /// For a species with a chassis budget, keeps one chassis part on each body part: drops any extra on a part, then
    /// gives every part the budget's defaults name and nothing covers its default.
    /// </summary>
    public void EnsureChassis(Color? skinColor = null, Color? eyeColor = null, MarkingManager? markingManager = null)
    {
        if (!Points.TryGetValue(MarkingCategories.Chassis, out var points))
            return;

        IoCManager.Resolve(ref markingManager);

        var covered = new HashSet<HumanoidVisualLayers>();
        if (Markings.TryGetValue(MarkingCategories.Chassis, out var worn))
        {
            for (var i = 0; i < worn.Count; i++)
            {
                if (markingManager.TryGetMarking(worn[i], out var prototype) && covered.Add(prototype.BodyPart))
                    continue;

                Remove(MarkingCategories.Chassis, i);
                i--;
            }
        }

        foreach (var id in points.DefaultMarkings)
        {
            if (!markingManager.Markings.TryGetValue(id, out var prototype) || !covered.Add(prototype.BodyPart))
                continue;

            var colors = MarkingColoring.GetMarkingLayerColors(prototype, skinColor, eyeColor, this);
            AddBack(MarkingCategories.Chassis, new Marking(id, colors) { Forced = points.Points <= 0 });
        }
    }

    /// <summary>
    /// Horizon: the chassis parts still wearing the old skin colour take the new one, so the skin picker paints the
    /// whole body until the player colours a part by hand.
    /// </summary>
    public static List<Marking> RecolorChassis(IEnumerable<Marking> markings, Color oldSkin, Color newSkin, MarkingManager markingManager)
    {
        var result = new List<Marking>();
        foreach (var marking in markings)
        {
            var copy = new Marking(marking);
            result.Add(copy);
            if (!markingManager.TryGetMarking(copy, out var prototype) || prototype.MarkingCategory != MarkingCategories.Chassis)
                continue;

            for (var i = 0; i < copy.MarkingColors.Count; i++)
            {
                if (copy.MarkingColors[i].ToArgb() == oldSkin.ToArgb())
                    copy.SetColor(i, newSkin);
            }
        }

        return result;
    }
}
