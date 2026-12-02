using System;
using System.Drawing;
using System.Windows.Forms;
namespace HexMapEditor
{
    public sealed partial class MainWindow
    {
        Panel inkSettings;
        ScrubNumber inkSize,eraserSize;
        Label inkSizeLabel;
        Button inkColorButton,pointerColorButton;
        void BuildInkSettings(Control toolbox)
        {
            inkSettings=new Panel{Visible=false,BackColor=toolbox.BackColor};toolbox.Controls.Add(inkSettings);inkSettings.BringToFront();
            inkSizeLabel=new Label{TextAlign=ContentAlignment.MiddleLeft};inkSettings.Controls.Add(inkSizeLabel);
            inkSize=AddInkSizeField("Rozmiar rysika",inkToolSize,value=>inkToolSize=value);
            eraserSize=AddInkSizeField("Rozmiar gumki",eraserToolSize,value=>eraserToolSize=value);
            inkColorButton=SmallButton(inkSettings,"Kolor rysika",()=>ChooseInkColor(false),112);inkColorButton.Location=new Point(0,28);
            pointerColorButton=SmallButton(inkSettings,"Kolor wskaźnika",()=>ChooseInkColor(true),100);pointerColorButton.AccessibleName="Kolor chwilowego wskaźnika";tips.SetToolTip(pointerColorButton,pointerColorButton.AccessibleName);
            inkSettings.Layout+=(s,e)=>{int half=inkSettings.ClientSize.Width/2;inkSizeLabel.SetBounds(0,0,inkSettings.ClientSize.Width-ParameterWidth-5,26);inkSize.SetBounds(inkSizeLabel.Right+5,0,ParameterWidth,26);eraserSize.Bounds=inkSize.Bounds;inkColorButton.SetBounds(0,32,half-2,28);pointerColorButton.SetBounds(half+2,32,inkSettings.ClientSize.Width-half-2,28);};
            toolbox.Layout+=(s,e)=>inkSettings.SetBounds(0,86,toolbox.ClientSize.Width,62);
        }
        ScrubNumber AddInkSizeField(string label,float value,Action<float> apply)
        {
            var size=new ScrubNumber{Minimum=1,Maximum=200,Value=(decimal)value,UseLocalHistory=true,AccessibleName=label};
            size.ValueChanged+=(s,e)=>{if(updating)return;EndCanvasGesture(true);apply((float)size.Value);canvas.Invalidate();};
            inkSettings.Controls.Add(size);
            tips.SetToolTip(size,label+" w logicznych pikselach ekranu (1–200). Obrys na płótnie pokazuje średnicę.");
            return size;
        }
        void UpdateInkSettings()
        {
            if(inkSettings==null)return;bool visible=currentTool==EditorTool.Stylus||currentTool==EditorTool.Eraser;inkSettings.Visible=visible;
            if(!visible)return;
            bool eraser=currentTool==EditorTool.Eraser;
            inkSizeLabel.Text=eraser?"Rozmiar gumki":"Rozmiar rysika";
            inkSize.Visible=inkColorButton.Visible=pointerColorButton.Visible=!eraser;
            eraserSize.Visible=eraser;
            inkSettings.BringToFront();
        }
        void ChooseInkColor(bool pointer)
        {
            using(var d=new PaintPickerDialog(ColorTranslator.FromHtml(pointer?pointerColor:inkColor),pointer?pointerGradient:inkGradient,true){Text=pointer?"Kolor wskaźnika":"Kolor rysika"})if(RunModal(()=>d.ShowDialog(this))==DialogResult.OK){if(pointer){ClearPointerContext();pointerColor=d.Hex;pointerGradient=d.Gradient;pointerPalette=pointerGradient==null?null:new GradientSampler(pointerGradient);}else{inkColor=d.Hex;inkGradient=d.Gradient;}}
        }
    }
}
