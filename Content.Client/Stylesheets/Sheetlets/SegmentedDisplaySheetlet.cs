using Content.Client.UserInterface.Controls;
using Robust.Client.UserInterface;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class SegmentedDisplaySheetlet : Sheetlet<PalettedStylesheet>
{
    public override StyleRule[] GetRules(PalettedStylesheet sheet, object config)
    {
        return
        [
            E<SegmentedDisplay>()
                .Prop(SegmentedDisplay.StylePropertyActiveColor, Color.FromHex("#4CB397"))// sheet.PositivePalette.Text)
                .Prop(SegmentedDisplay.StylePropertyInactiveColor, sheet.PositivePalette.TextDark)
                .Prop(SegmentedDisplay.StylePropertyBackgroundColor, sheet.SecondaryPalette.BackgroundDark)
                .Prop(SegmentedDisplay.StylePropertyDigitAspectRatio, 0.625f)
                .Prop(SegmentedDisplay.StylePropertyShowBackground, true)
                .Prop(SegmentedDisplay.StylePropertyShowInactiveSegments, true)
        ];
    }
}
