using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HexMapEditor
{
    public sealed partial class MainWindow
    {
        EditAction objectGesture;
        Dictionary<string,MapObject> objectDragBefore;
        PointF objectDragStart;
        PointF? objectPreviousCursor;
        readonly List<PointF> selectionPath=new List<PointF>();
        bool objectSelecting,objectMoving,objectClick,selectionControl;
        string objectClickToClear;
        bool deferredObjectDetails;
        int selectionKind,skippedLocked;
        static bool SelectionTool(EditorTool tool){return tool==EditorTool.Select||tool==EditorTool.RectangleSelect||tool==EditorTool.Lasso;}
        PointF World(Point p){return new PointF((p.X-pan.X)/scale,(p.Y-pan.Y)/scale);}
        PointF Screen(PointF p){return new PointF(pan.X+p.X*scale,pan.Y+p.Y*scale);}
        bool HiddenPoint(PointF world){int at=ObjectGeometry.Hit(map,world);return CellMasked(at);}
        Region VisibleObjectRegion(RectangleF bounds,bool preview=false)
        {
            var region=new Region(bounds);
            if(previewWithoutFog&&hideDarkness&&!preview)return region;
            // A decoration only intersects nearby hexes. Repeat the same exact mask
            // polygons as before, including the small overlap at shared edges.
            const float radius=28.03f;
            bool flat=map.Orientation=="FlatTop";
            double width=28*Math.Sqrt(3);
            double stepX=flat?42:width,stepY=flat?width:42;
            int firstCol=Math.Max(0,(int)Math.Floor((bounds.Left-2*radius)/stepX));
            int lastCol=Math.Min(map.Columns-1,(int)Math.Ceiling((bounds.Right+radius)/stepX));
            int firstRow=Math.Max(0,(int)Math.Floor((bounds.Top-2*radius)/stepY));
            int lastRow=Math.Min(map.Rows-1,(int)Math.Ceiling((bounds.Bottom+radius)/stepY));
            for(int row=firstRow;row<=lastRow;row++)
            for(int col=firstCol;col<=lastCol;col++)
            {
                int index=row*map.Columns+col;
                var center=BrushGeometry.Center(map,col,row);
                if(center.X+radius<=bounds.Left||center.X-radius>=bounds.Right||
                    center.Y+radius<=bounds.Top||center.Y-radius>=bounds.Bottom||
                    !(preview?EraserDrawingMask(index):CellMasked(index)))continue;
                using(var path=ObjectGeometry.Hex(map,center,radius))region.Exclude(path);
            }
            return region;
        }
        bool ObjectVisible(MapObject o)
        {if(hideObjects)return false;using(var region=VisibleObjectRegion(ObjectBounds(o)))using(var matrix=new Matrix())return region.GetRegionScans(matrix).Any(r=>r.Width>.001f&&r.Height>.001f);}
        MapObject HitObject(PointF world)
        {if(hideObjects || HiddenPoint(world))return null;return map.Objects.LastOrDefault(o=>ObjectBounds(o).Contains(world));}
        void ChooseObject(MapObject hit,bool control)
        {ChooseObjectMember(hit,control,(ModifierKeys&Keys.Alt)!=0);}
        void ChooseObjectMember(MapObject hit,bool control,bool single)
        {ChooseObjectMemberCore(hit,control,single,true);}
        void ChooseObjectMemberCore(MapObject hit,bool control,bool single,bool refresh)
        {
            EndObjectPropertyEdit();textHistory.BreakGroups();var unit=single?new HashSet<string>{hit.Id}:ExpandedObjects(new[]{hit.Id});
            if(control){if(unit.IsSubsetOf(selectedObjects))selectedObjects.ExceptWith(unit);else selectedObjects.UnionWith(unit);}else if(single||!unit.IsSubsetOf(selectedObjects)){selectedObjects.Clear();groupSelectionOrder.Clear();selectedObjects.UnionWith(unit);}
            if(single){selectedGroupId=null;SelectedWholeGroups();}else ResolveSelectedGroup();selected=-1;if(refresh){rightPanelOpen=selectedObjects.Count>0;UpdateUI();}else canvas.Invalidate();
        }
        void BeginObjectMove(IEnumerable<string> ids,PointF point)
        {
            var targets=new HashSet<string>(ids);objectDragBefore=map.Objects.Where(o=>targets.Contains(o.Id)&&!GroupRules.Effective(map,o).Locked).ToDictionary(o=>o.Id,o=>o.Copy());objectDragStart=point;objectPreviousCursor=point;objectGesture=new EditAction{Label="Ruch obiektów"};objectMoving=true;skippedLocked=targets.Count-objectDragBefore.Count;
            if(skippedLocked>0)statusLabel.Text="Pominięto zablokowane obiekty: "+skippedLocked;
        }
        void DrawObjects(Graphics g,PointF origin,float zoom,bool export)
        {
            var state=g.Save();g.TranslateTransform(origin.X,origin.Y);g.ScaleTransform(zoom,zoom);
            var preview=export?null:EraserPreview;
            try{
                var frames = map.Groups.Where(group => group.FrameEnabled)
                    .SelectMany(group => group.Members.Select(id => new { Id = id, group.FrameColor }))
                    .ToDictionary(entry => entry.Id, entry => entry.FrameColor);
                foreach (var obj in map.Objects)
                {
                    if(preview!=null&&preview.Objects.Contains(obj.Id))continue;
                    var bounds = ObjectBounds(obj);
                    g.DrawImage(AssetBitmap(map.IconAssets.First(a => a.Id == obj.AssetId), false), bounds);
                    string color;
                    bool frameVisible=frames.TryGetValue(obj.Id,out color);
                    bool selectionVisible=!export&&selectedObjects.Contains(obj.Id);
                    if(!frameVisible&&!selectionVisible)continue;
                    float borderAllowance=Math.Max(8/scale,4/zoom);
                    var decorated=RectangleF.Inflate(bounds,borderAllowance,borderAllowance);
                    var decorationState = g.Save();
                    using(var visible=VisibleObjectRegion(decorated,preview!=null))g.SetClip(visible,CombineMode.Intersect);
                    if (frameVisible)
                    {
                        using (var pen = new Pen(ColorTranslator.FromHtml(color), 3 / zoom))
                        {
                            pen.DashStyle = DashStyle.Dash;
                            var frame = RectangleF.Inflate(bounds, 1 / zoom, 1 / zoom);
                            g.DrawRectangle(pen, frame.X, frame.Y, frame.Width, frame.Height);
                        }
                    }
                    if (selectionVisible)
                    {
                        var outline = RectangleF.Inflate(bounds, 6 / scale, 6 / scale);
                        using (var pen = new Pen(ChoiceStyle.ActiveBorder, 2 / scale))
                            g.DrawRectangle(pen, outline.X, outline.Y, outline.Width, outline.Height);
                    }
                    g.Restore(decorationState);
                }
            }finally{g.Restore(state);}
            if(!export&&objectSelecting&&selectionPath.Count>1)using(var pen=new Pen(ChoiceStyle.ActiveBorder,1.5f)){var points=selectionPath.Select(Screen).ToArray();if(selectionKind==1){g.DrawLines(pen,points);g.DrawLine(pen,points[points.Length-1],points[0]);}else{var r=SelectionRectangle(selectionPath[0],selectionPath[selectionPath.Count-1]);var a=Screen(r.Location);g.DrawRectangle(pen,a.X,a.Y,r.Width*scale,r.Height*scale);}}
        }
        static RectangleF SelectionRectangle(PointF a,PointF b){return RectangleF.FromLTRB(Math.Min(a.X,b.X),Math.Min(a.Y,b.Y),Math.Max(a.X,b.X),Math.Max(a.Y,b.Y));}
        bool ObjectMouseDown(MouseEventArgs e)
        {
            if(gestureTool==EditorTool.Brush&&objectMaterial){try{PlaceObject(World(e.Location));}catch(Exception ex){ShowEditorMessage(ex.Message,"Nie można umieścić obiektu",MessageBoxButtons.OK,MessageBoxIcon.Warning);}return true;}
            if(!SelectionTool(gestureTool)&&gestureTool!=EditorTool.Hand)return false;
            var point=World(e.Location);var hit=HitObject(point);selectionControl=(ModifierKeys&Keys.Control)!=0;objectClick=hit!=null;objectMoving=false;objectSelecting=false;
            if(gestureTool==EditorTool.Hand){if(hit==null)return false;BeginObjectMove(ExpandedObjects(new[]{hit.Id}),point);return true;}
            selectionKind=gestureTool==EditorTool.Lasso?1:0;
            if(hit!=null){
                if (!selectionControl && (ModifierKeys & Keys.Alt) == 0 && selectedObjects.SetEquals(ExpandedObjects(new[]{hit.Id})))
                    objectClickToClear = hit.Id;
                deferredObjectDetails=!rightPanelOpen;
                ChooseObjectMemberCore(hit,selectionControl,(ModifierKeys&Keys.Alt)!=0,!deferredObjectDetails);
                if(selectedObjects.Contains(hit.Id)){
                    BeginObjectMove(selectedObjects,point);
                }return true;
            }
            if(!selectionControl){selectedObjects.Clear();groupSelectionOrder.Clear();selectedGroupId=null;}objectSelecting=gestureTool!=EditorTool.Select;selectionPath.Clear();selectionPath.Add(point);canvas.Invalidate();return true;
        }
        bool ObjectMouseMove(MouseEventArgs e)
        {
            if(gestureTool==EditorTool.Brush&&objectMaterial)return true;
            if(!SelectionTool(gestureTool)&&gestureTool!=EditorTool.Hand)return false;
            if(!canvas.ClientRectangle.Contains(e.Location)){objectPreviousCursor=null;return true;}
            var p=World(e.Location);if(objectMoving&&objectDragBefore!=null){
                if(Math.Abs(e.X-dragOrigin.X)+Math.Abs(e.Y-dragOrigin.Y)<=3&&!dragging)return true;dragging=true;
                float dx=p.X-objectDragStart.X,dy=p.Y-objectDragStart.Y;
                if(objectDragBefore.Count>0){dx=Math.Max(objectDragBefore.Values.Max(o=>-10000000-o.X),Math.Min(objectDragBefore.Values.Min(o=>10000000-o.X),dx));dy=Math.Max(objectDragBefore.Values.Max(o=>-10000000-o.Y),Math.Min(objectDragBefore.Values.Min(o=>10000000-o.Y),dy));}
                foreach(var before in objectDragBefore.Values){var obj=map.Objects.First(o=>o.Id==before.Id);var from=objectPreviousCursor.HasValue?new PointF?(new PointF(obj.X,obj.Y)):null;obj.X=before.X+dx;obj.Y=before.Y+dy;
                    AddReveal(objectGesture,obj,from,apply:true);
                }
                objectPreviousCursor=p;InvalidateLight();canvas.Invalidate();return true;
            }
            if(objectSelecting){if(Math.Abs(e.X-dragOrigin.X)+Math.Abs(e.Y-dragOrigin.Y)>3)dragging=true;if(selectionKind==1){if(selectionPath.Count==1||Distance(selectionPath.Last(),p)>3/scale)selectionPath.Add(p);}else{if(selectionPath.Count==1)selectionPath.Add(p);else selectionPath[1]=p;}canvas.Invalidate();return true;}
            if(Math.Abs(e.X-dragOrigin.X)+Math.Abs(e.Y-dragOrigin.Y)>3)dragging=true;return true;
        }
        static double Distance(PointF a,PointF b){return Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));}
        bool ObjectMouseUp(MouseEventArgs e)
        {
            if(!SelectionTool(gestureTool)&&gestureTool!=EditorTool.Hand)return false;
            if(objectSelecting&&dragging){
                var matches=new List<MapObject>();if(selectionKind==1&&selectionPath.Count>=3){using(var path=new GraphicsPath()){path.AddPolygon(selectionPath.ToArray());matches=map.Objects.Where(o=>path.IsVisible(o.X,o.Y)&&ObjectVisible(o)).ToList();}}
                else if(selectionKind==0){var r=SelectionRectangle(selectionPath[0],World(e.Location));matches=map.Objects.Where(o=>r.Contains(o.X,o.Y)&&ObjectVisible(o)).ToList();}
                var targets=ExpandedObjects(matches.Select(o=>o.Id));if(!selectionControl){selectedObjects.Clear();selectedObjects.UnionWith(targets);}else foreach(var unit in targets.GroupBy(id=>{var g=GroupRules.For(map,id);return g==null?id:g.Id;})){var ids=new HashSet<string>(unit);if(ids.IsSubsetOf(selectedObjects))selectedObjects.ExceptWith(ids);else selectedObjects.UnionWith(ids);}ResolveSelectedGroup();selected=-1;rightPanelOpen=selectedObjects.Count>0;UpdateUI();return true;
            }
            if (objectClickToClear != null && !dragging &&
                Math.Abs(e.X - dragOrigin.X) + Math.Abs(e.Y - dragOrigin.Y) <= 3)
            {
                var hit = HitObject(World(e.Location));
                if (hit != null && hit.Id == objectClickToClear) CloseDetailsPanel();
            }
            if(objectClick)return true;return false;
        }
        void FinishObjectGesture(bool commit)
        {
            bool changed=false,show=commit&&deferredObjectDetails;
            deferredObjectDetails=false;
            if(objectGesture!=null&&objectDragBefore!=null){
                foreach(var before in objectDragBefore.Values){var now=map.Objects.FirstOrDefault(o=>o.Id==before.Id);if(now!=null&&(now.X!=before.X||now.Y!=before.Y))objectGesture.Objects.Add(new ObjectChange{Before=before,After=now.Copy(),Index=map.Objects.IndexOf(now)});}
                if(commit&&(objectGesture.Objects.Count>0||objectGesture.Layers.Count>0)){ReconcileFog(objectGesture,map,true);PushAction(objectGesture);changed=true;}
                else if(!commit){foreach(var before in objectDragBefore.Values){var index=map.Objects.FindIndex(o=>o.Id==before.Id);if(index>=0)map.Objects[index]=before.Copy();}foreach(var layer in objectGesture.Layers)layer.Apply(map.Cells.First(c=>c.Id==layer.CellId),false);}
            }
            InvalidateLight();objectGesture=null;objectDragBefore=null;objectMoving=false;objectSelecting=false;objectClick=false;objectClickToClear=null;objectPreviousCursor=null;selectionPath.Clear();
            if(show)rightPanelOpen=selectedObjects.Count>0;
            if(changed)MarkDirty();else if(show)UpdateUI();
            if(changed&&skippedLocked>0)statusLabel.Text="Pominięto zablokowane obiekty: "+skippedLocked;
            canvas.Invalidate();
        }
    }
}
