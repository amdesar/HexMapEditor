using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HexMapEditor
{
    public sealed partial class MainWindow
    {
        void AttachFogAppearanceMenu()
        {
            foreach (var tool in new[] { EditorTool.FogBrush, EditorTool.FogBucket })
            {
                AttachAppearanceMenu(tool,"Wygląd mgły…",EditFogAppearance,"Prawy przycisk: Wygląd mgły.");
            }
        }
        void AttachAppearanceMenu(EditorTool tool,string caption,Action open,string tooltip)
        {
            var button=toolButtons[tool];
            var menu=new ContextMenuStrip{Renderer=new FitMenuRenderer(),BackColor=BackColor,ForeColor=ForeColor,
                ShowImageMargin=false,ShowCheckMargin=false};
            menu.Items.Add(caption,null,(s,e)=>open());MenuFence(menu);
            button.ContextMenuStrip=menu;button.Disposed+=(s,e)=>menu.Dispose();
            tips.SetToolTip(button,button.AccessibleName+". "+tooltip);
        }
        void EditFogAppearance()
        { try { EditFogAppearanceCore(); } finally { ArmCanvasInput(); } }
        void EditFogAppearanceCore()
        {
            using (var dialog = new AppearancePoolDialog("Wygląd mgły", null, map.FogPalette, true,
                map.Orientation == "FlatTop", "Zastosuj wygląd do obecnie zasłoniętych heksów"))
            {
                dialog.ChooseGraphic = ChooseTerrainGraphic;
                dialog.EditCrop = ShowTerrainCrop;
                dialog.CanAccept = () =>
                {
                    try { CheckTextureBudget(dialog.Fills.Select(f => f.Graphic)); }
                    catch (Exception ex) { MessageBox.Show(dialog, ex.Message, "Budżet grafik"); return false; }
                    return !dialog.ApplyToMap || GuardLayer(MapLayer.Fog, dialog);
                };
                var answer = RunModal(() => dialog.ShowDialog(this)); RememberModalClick(dialog);
                if (answer != DialogResult.OK) return;
                ChangeFogAppearance(dialog.Fills, dialog.ApplyToMap, dialog.PreserveLayout);
            }
        }
        bool ChangeFogAppearance(List<FillVariant> fills, bool apply)
        { return ChangeFogAppearance(fills, apply, true); }
        bool ChangeFogAppearance(List<FillVariant> fills, bool apply, bool preserve)
        {
            FillRules.ValidatePool(fills); CheckTextureBudget(fills.Select(f => f.Graphic)); EndCanvasGesture(true);
            var action = new EditAction { Label = "Wygląd mgły" };
            if (FillRules.Signature(map.FogPalette) != FillRules.Signature(fills))
            {
                action.BeforeFogPalette = FillRules.Copy(map.FogPalette); action.AfterFogPalette = FillRules.Copy(fills);
            }
            if (apply)
            {
                foreach (var cell in map.Cells.Where(c => c.Fog))
                {
                    var next = preserve ? fills.FirstOrDefault(f => f.Id == cell.FogFill.Id) : NextFill(fills);
                    if (next == null) continue;
                    if (FillRules.SurfaceSignature(new[] { next }) == FillRules.SurfaceSignature(new[] { cell.FogFill })) continue;
                    action.Layers.Add(new LayerChange { CellId = cell.Id, FogAppearance = true,
                        BeforeFill = cell.FogFill.Copy(), AfterFill = FillRules.Painted(next) });
                }
            }
            if (action.BeforeFogPalette == null && action.Layers.Count == 0) return false;
            ApplyAction(action, true); PushAction(action); MarkDirty(); return true;
        }
    }
}
