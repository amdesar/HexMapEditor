using System;
using System.Windows.Forms;

namespace HexMapEditor
{
    // Use only for the native WinForms branch. ElementHost owns a WPF
    // rendering surface that must not sit under WS_EX_COMPOSITED.
    internal sealed class DetailsOverlay : BufferedPanel
    {
        protected override CreateParams CreateParams
        {
            get
            {
                const int Composited = 0x02000000;
                var parameters = base.CreateParams;
                parameters.ExStyle |= Composited;
                return parameters;
            }
        }

    }
}
