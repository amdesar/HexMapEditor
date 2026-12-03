using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HexMapEditor
{
    internal sealed class BufferedDetailTable : TableLayoutPanel
    {
        readonly bool compositeChildren;

        internal BufferedDetailTable(bool compositeChildren = false)
        {
            this.compositeChildren = compositeChildren;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                // Only the native hex header uses this. ElementHost must stay outside.
                if (compositeChildren) parameters.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return parameters;
            }
        }
    }

    internal sealed class DetailCaption : Label
    {
        internal bool Contrast;
        internal DetailCaption()
        {
            AutoEllipsis=true;
            TextAlign=ContentAlignment.MiddleLeft;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var bounds=ClientRectangle;
            var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding;
            if(Contrast)
            {
                var edge=ForeColor.GetBrightness()>.48f?Color.Black:Color.WhiteSmoke;
                foreach(var offset in new[] { new Point(-1,0),new Point(1,0),new Point(0,-1),new Point(0,1) })
                {
                    var at=bounds;at.Offset(offset);
                    TextRenderer.DrawText(e.Graphics,Text,Font,at,edge,flags);
                }
            }
            TextRenderer.DrawText(e.Graphics,Text,Font,bounds,Enabled?ForeColor:EditorTheme.DisabledText,flags);
        }
    }

    internal sealed class DraftNameBox : DarkTextBox
    {
        readonly List<string> history=new List<string>();
        int cursor;
        bool restoring;
        internal bool CanStep(bool repeat)
        {
            return repeat?cursor+1<history.Count:cursor>0;
        }
        internal void ResetDraft(string value)
        {
            restoring=true;
            try { Text=value;history.Clear();history.Add(value);cursor=0;ClearUndo(); }
            finally { restoring=false; }
        }
        internal void Step(bool repeat)
        {
            if(!CanStep(repeat))return;
            restoring=true;
            try { cursor+=repeat?1:-1;Text=history[cursor];SelectionStart=Text.Length; }
            finally { restoring=false; }
        }
        protected override void OnTextChanged(EventArgs e)
        {
            if(!restoring&&history.Count>0&&history[cursor]!=Text)
            {
                history.RemoveRange(cursor+1,history.Count-cursor-1);
                history.Add(Text);
                if(history.Count>256)history.RemoveAt(0);
                cursor=history.Count-1;
            }
            base.OnTextChanged(e);
        }
        protected override bool ProcessCmdKey(ref Message message,Keys keys)
        {
            if(keys==(Keys.Control|Keys.Z)||keys==(Keys.Control|Keys.Y))
            {
                Step(keys==(Keys.Control|Keys.Y));return true;
            }
            return base.ProcessCmdKey(ref message,keys);
        }
        protected override void WndProc(ref Message message)
        {
            // Native textbox context menu Undo.
            if(message.Msg==0x304||message.Msg==0xC7){Step(false);return;}
            base.WndProc(ref message);
        }
    }

    internal sealed class DetailNameHeader : BufferedPanel
    {
        readonly DetailCaption title = new DetailCaption { Dock=DockStyle.Fill, Margin=Padding.Empty };
        readonly Label suffix = new Label { AutoSize=true, Anchor=AnchorStyles.Left, ForeColor=Color.Silver };
        readonly DraftNameBox input = new DraftNameBox { MaxLength=200, Anchor=AnchorStyles.Left|AnchorStyles.Right };
        readonly Button pencil, accept, cancel;
        readonly Action<string> commit;
        string identity, value;
        bool editing, available, allowEmpty;

        internal DetailNameHeader(string label, Action<string> commit, ToolTip tips, bool allowEmpty=false)
        {
            this.commit=commit;this.allowEmpty=allowEmpty;
            Height=54;MinimumSize=new Size(0,54);Dock=DockStyle.Fill;
            title.Font=new Font("Segoe UI",29,FontStyle.Bold);
            Disposed+=(s,e)=>title.Font.Dispose();
            input.Font=title.Font;input.ForeColor=ChoiceStyle.ActiveBorder;input.AccessibleName=label;input.AutoSize=false;
            pencil=ActionButton("",label+" — edytuj",ChoiceStyle.ActiveBorder,Begin,tips);
            pencil.Image=EditorIcons.Small("pencil");
            accept=ActionButton("✓","Zatwierdź nazwę",Color.LightGreen,Accept,tips);
            cancel=ActionButton("×","Anuluj edycję nazwy",Color.LightCoral,Cancel,tips);
            title.Dock=DockStyle.None;
            Controls.AddRange(new Control[]{title,input,suffix,pencil,accept,cancel});
            input.KeyDown+=(s,e)=>{
                if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Accept();}
                else if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;Cancel();}
            };
            RefreshControls();
        }
        static Button ActionButton(string text,string label,Color color,Action action,ToolTip tips)
        {
            var button=new EditorButton{Text=text,AccessibleName=label,ForeColor=color,Width=28,Height=27,Anchor=AnchorStyles.Left,Margin=new Padding(1)};
            tips.SetToolTip(button,label);button.Click+=(s,e)=>action();return button;
        }
        internal void Display(string key,string raw,string heading,string coordinate,Color color,bool enabled,bool contrast=false)
        {
            if(identity!=key||!enabled)Cancel();
            identity=key;value=raw;available=enabled;title.Text=heading;title.ForeColor=color;title.Contrast=contrast;
            suffix.Text=coordinate??"";RefreshControls();
        }
        void RefreshControls()
        {
            title.Visible=!editing;input.Visible=editing;suffix.Visible=!editing&&suffix.Text.Length!=0;
            pencil.Visible=!editing&&available;accept.Visible=cancel.Visible=editing;
            PerformLayout();
        }
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if(pencil==null||cancel==null||accept==null)return;
            int height=ClientSize.Height,right=ClientSize.Width;
            int buttonY=Math.Max(0,(height-27)/2);
            if(editing)
            {
                cancel.SetBounds(Math.Max(0,right-28),buttonY,28,27);
                accept.SetBounds(Math.Max(0,right-58),buttonY,28,27);
                int inputHeight=Math.Max(0,Math.Min(height,input.PreferredHeight));
                input.SetBounds(0,(height-inputHeight)/2,Math.Max(1,right-62),inputHeight);
            }
            else
            {
                if(available)pencil.SetBounds(Math.Max(0,right-28),buttonY,28,27);
                int space=Math.Max(0,right-(available?32:0));
                int suffixWidth=suffix.Text.Length==0?0:Math.Min(space,TextRenderer.MeasureText(suffix.Text,suffix.Font).Width);
                int titleWidth=Math.Min(Math.Max(0,space-suffixWidth),TextRenderer.MeasureText(title.Text,title.Font,Size.Empty,TextFormatFlags.NoPadding).Width+4);
                title.SetBounds(0,0,titleWidth,height);
                int titleBaseline=(height-title.Font.Height)/2+Ascent(title.Font);
                suffix.SetBounds(titleWidth,Math.Max(0,titleBaseline-Ascent(suffix.Font)),suffixWidth,suffix.PreferredHeight);
            }
        }
        static int Ascent(Font font)
        {
            var family=font.FontFamily;
            return (int)Math.Round(font.Height*(double)family.GetCellAscent(font.Style)/family.GetLineSpacing(font.Style));
        }
        void Begin()
        {
            editing=true;input.ResetDraft(value??"");RefreshControls();input.Focus();input.SelectAll();
        }
        void Accept()
        {
            if(!editing)return;
            string proposed=allowEmpty?input.Text:input.Text.Trim();
            if(!allowEmpty&&proposed.Length==0)return;
            Cancel();commit(proposed);
        }
        internal void CancelIf(bool condition) { if(condition)Cancel(); }
        internal void Cancel()
        {
            if(!editing)return;
            editing=false;input.ClearUndo();RefreshControls();
        }
    }

    internal sealed class MatrixMember
    {
        internal string Id, Name;
        internal bool Hidden;
        internal bool FogAvailable=true;
        internal GroupProperty Value;
    }

    internal sealed class MemberMatrix : TableLayoutPanel
    {
        readonly Dictionary<string, SwitchBox[]> switches=new Dictionary<string, SwitchBox[]>();
        readonly Dictionary<string, SwitchBox> rowTotals=new Dictionary<string, SwitchBox>();
        SwitchBox all;
        readonly string actionName;
        bool syncing;
        internal Action<GroupProperty> ColumnClicked;
        internal Action<string> MemberClicked;
        internal Action<string,GroupProperty,bool> ValueChanged;

        internal MemberMatrix(string actionName, bool resizeWithGrip = false)
        {
            this.actionName=actionName;
            if (resizeWithGrip)
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
            AutoSize=true;AutoSizeMode=AutoSizeMode.GrowAndShrink;ColumnCount=6;
            BackColor=Color.FromArgb(34,38,48);AccessibleName=actionName;
        }
        internal static int PropertyWidth(Font font)
        {
            return GroupRules.ColumnNames.Concat(new[]{"Wszystko"}).Max(name=>
                TextRenderer.MeasureText(name,font,Size.Empty,TextFormatFlags.NoPadding|TextFormatFlags.SingleLine).Width)+8;
        }
        internal void SetMembers(MatrixMember[] members,bool keep=false)
        {
            syncing=true;SuspendLayout();
            try
            {
                foreach(Control c in Controls.Cast<Control>().ToArray())c.Dispose();
                RowStyles.Clear();switches.Clear();rowTotals.Clear();all=null;
                ColumnCount=keep?7:6;
                ColumnStyles.Clear();
                ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
                for(int i=1;i<ColumnCount;i++)ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,PropertyWidth(Font)));
                AddCell(new Label{Text="Członek",AutoEllipsis=true},0,0);
                for(int col=0;col<GroupRules.Columns.Length;col++)
                {
                    var property=GroupRules.Columns[col];
                    var head=new Label{Text=GroupRules.ColumnNames[col],TextAlign=ContentAlignment.MiddleCenter};
                    if(!keep||members.Any(m=>!m.Hidden&&(m.Value&property)!=0))
                    {
                        var link=new LinkLabel{Text=head.Text,LinkColor=Color.LightSteelBlue,ActiveLinkColor=Color.White,TextAlign=ContentAlignment.MiddleCenter,
                            AccessibleName="Przełącz całą kolumnę "+head.Text};
                        link.LinkClicked+=(s,e)=>{if(keep)Toggle(switches.Values.Select(cells=>cells[Array.IndexOf(GroupRules.Columns,property)]));
                            else if(ColumnClicked!=null)ColumnClicked(property);};
                        head.Dispose();head=link;
                    }
                    AddCell(head,col+1,0);
                }
                if(keep)
                {
                    all=TotalSwitch("Zachowaj wszystkie kwalifikujące się wartości",()=>Toggle(switches.Values.SelectMany(cells=>cells)));
                    var top=new FlowLayoutPanel{FlowDirection=FlowDirection.TopDown,WrapContents=false,Margin=Padding.Empty};
                    top.Controls.Add(new Label{Text="Wszystko",TextAlign=ContentAlignment.MiddleCenter,Width=PropertyWidth(Font),Height=18,Margin=Padding.Empty});
                    all.Width=PropertyWidth(Font);all.Margin=Padding.Empty;top.Controls.Add(all);
                    AddCell(top,6,0);
                }
                int row=0;
                foreach(var member in members)
                {
                    row++;
                    var items=new SwitchBox[5];switches.Add(member.Id,items);
                    Label name=new DetailCaption{Text=member.Name,ForeColor=member.Hidden?EditorTheme.DisabledText:ForeColor};
                    if(!keep&&!member.Hidden)
                    {
                        var link=new LinkLabel{Text=member.Name,LinkColor=Color.LightSteelBlue,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft};
                        string id=member.Id;link.LinkClicked+=(s,e)=>{if(MemberClicked!=null)MemberClicked(id);};
                        name.Dispose();name=link;
                    }
                    AddCell(name,0,row);
                    for(int col=0;col<items.Length;col++)
                    {
                        var property=GroupRules.Columns[col];
                        var box=new SwitchBox { CenterTrack=true,AccessibleName=actionName+" — "+member.Name+" — "+GroupRules.ColumnNames[col],
                            Enabled=!member.Hidden&&(keep?(member.Value&property)!=0:property!=GroupProperty.Fog||member.FogAvailable) };
                        if(keep&&(member.Value&property)==0){box.Dispose();AddCell(new Label(),col+1,row);continue;}
                        items[col]=box;
                        string id=member.Id;
                        box.CheckedChanged+=(s,e)=>{if(syncing)return;if(keep)UpdateTotals();else if(ValueChanged!=null)ValueChanged(id,property,box.Checked);};
                        AddCell(box,col+1,row);
                    }
                    if(keep)
                    {
                        var total=TotalSwitch("Zachowaj wszystko — "+member.Name,()=>Toggle(items));
                        rowTotals.Add(member.Id,total);AddCell(total,6,row);
                    }
                }
                RowCount=row+1;
                for(int i=0;i<RowCount;i++)RowStyles.Add(new RowStyle(SizeType.Absolute,i==0&&keep?43:25));
            }
            finally { ResumeLayout(true);syncing=false; }
            if(keep)UpdateTotals();
        }
        SwitchBox TotalSwitch(string name,Action toggle)
        {
            var box=new SwitchBox{CenterTrack=true,AccessibleName=name,AutoCheck=false};
            box.Click+=(s,e)=>toggle();return box;
        }
        internal void Toggle(IEnumerable<SwitchBox> candidates)
        {
            var eligible=candidates.Where(box=>box!=null&&box.Enabled).ToArray();
            bool on=eligible.Any(box=>!box.Checked);
            syncing=true;
            try { foreach(var box in eligible)box.Checked=on; }
            finally { syncing=false; }
            UpdateTotals();
        }
        void UpdateTotals()
        {
            foreach(var pair in rowTotals)SetTotal(pair.Value,switches[pair.Key]);
            if(all!=null)SetTotal(all,switches.Values.SelectMany(row=>row));
        }
        static void SetTotal(SwitchBox total,IEnumerable<SwitchBox> cells)
        {
            var eligible=cells.Where(box=>box!=null&&box.Enabled).ToArray();
            total.Enabled=eligible.Length!=0;
            total.Checked=eligible.Length!=0&&eligible.All(box=>box.Checked);
        }
        void AddCell(Control c,int column,int row)
        {
            c.Margin=Padding.Empty;c.Dock=DockStyle.Fill;c.Height=25;
            c.MouseEnter+=(s,e)=>Highlight(column,row);
            c.MouseLeave+=(s,e)=>Highlight(-1,-1);
            Controls.Add(c,column,row);
        }
        void Highlight(int column,int row)
        {
            var tint=Color.FromArgb(46,56,72);
            foreach(Control c in Controls)
                c.BackColor=GetColumn(c)==column||GetRow(c)==row?tint:BackColor;
        }
        internal void SetValues(IEnumerable<MatrixMember> members)
        {
            syncing=true;
            try
            {
                foreach(var member in members) for(int i=0;i<5;i++)
                {
                    var box=switches[member.Id][i];
                    if(box==null)continue;
                    var property=GroupRules.Columns[i];
                    box.Enabled=!member.Hidden&&(property!=GroupProperty.Fog||member.FogAvailable);
                    box.Checked=!member.Hidden&&(member.Value&property)!=0;
                }
            }
            finally { syncing=false; }
        }
        internal GroupProperty Read(string id)
        {
            GroupProperty result=0;
            for(int i=0;i<5;i++)if(switches[id][i]!=null&&switches[id][i].Checked)result|=GroupRules.Columns[i];
            return result;
        }
    }
}
