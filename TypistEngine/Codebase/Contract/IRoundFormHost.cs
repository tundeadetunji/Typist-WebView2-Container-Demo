using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypistEngine.Codebase.Contract {
    public interface IRoundFormHost {
        IntPtr Handle { get; } // for Win32 calls
        int Width { get; }
        int Height { get; }
        void Invalidate(); // to refresh form drawing
        Graphics CreateGraphics(); // for border drawing
    }
}
