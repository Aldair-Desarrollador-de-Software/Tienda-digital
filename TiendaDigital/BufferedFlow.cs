using System.Windows.Forms;

namespace TiendaDigital
{
    /// <summary>FlowLayoutPanel sin parpadeo y que puede recibir el foco (para la rueda del ratón).</summary>
    public class BufferedFlow : FlowLayoutPanel
    {
        public BufferedFlow()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.Selectable, true);
            TabStop = false;
        }
    }
}
