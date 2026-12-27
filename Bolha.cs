﻿using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

// Bolha - Pastas estilo Android com visual Windows 11 Fluent na Area de Trabalho
// Arquivo unico C#, WinForms .NET Framework 4.x, sem dependencias externas.
// Autor: Matheus Galdino (https://github.com/Mathiw-sudo/bolha)

static class Win32
{
    public const int WS_EX_LAYERED = 0x00080000;
    public const int WS_EX_TOOLWINDOW = 0x00000080;
    public const int ULW_ALPHA = 0x00000002;
    public const byte AC_SRC_OVER = 0x00;
    public const byte AC_SRC_ALPHA = 0x01;

    public const uint SHGFI_SYSICONINDEX = 0x000004000;
    public const uint SHGFI_ICON = 0x000000100;
    public const uint SHGFI_LARGEICON = 0x000000000;
    public const int SHIL_EXTRALARGE = 0x02;
    public const int ILD_TRANSPARENT = 0x00000001;

    public const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;
    public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    public const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
    public const int DWMWCP_ROUND = 2;
    public const int DWMWCP_ROUNDSMALL = 3;
    public const int DWMSBT_MAINWINDOW = 2;

    // ListView do Desktop (SysListView32) e IPC para empurrar icones
    public const int LVM_GETITEMCOUNT = 0x1004;
    public const int LVM_GETITEMRECT = 0x100E;
    public const int LVM_GETITEMPOSITION = 0x1010;
    public const int LVM_SETITEMPOSITION32 = 0x1031;
    public const int LVM_GETITEMSPACING = 0x1033;
    public const uint PROCESS_VM_OPERATION = 0x0008;
    public const uint PROCESS_VM_READ = 0x0010;
    public const uint PROCESS_VM_WRITE = 0x0020;
    public const uint MEM_COMMIT = 0x1000;
    public const uint MEM_RESERVE = 0x2000;
    public const uint MEM_RELEASE = 0x8000;
    public const uint PAGE_READWRITE = 0x04;

    public const int SHCNE_UPDATEDIR = 0x00001000;
    public const int SHCNE_ASSOCCHANGED = 0x08000000;
    public const uint SHCNF_IDLIST = 0x0000;
    public const uint SHCNF_PATHW = 0x0005;

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X; public int Y; public POINT(int x, int y) { X = x; Y = y; } }

    [StructLayout(LayoutKind.Sequential)]
    public struct SIZE { public int CX; public int CY; public SIZE(int cx, int cy) { CX = cx; CY = cy; } }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct BLENDFUNCTION
    {
        public byte BlendOp;
        public byte BlendFlags;
        public byte SourceConstantAlpha;
        public byte AlphaFormat;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct SHFILEINFO
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
        public string szTypeName;
    }

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
        IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    public static extern IntPtr GetDC(IntPtr hWnd);

    [DllImport("user32.dll", ExactSpelling = true)]
    public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
    public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

    [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
    public static extern bool DeleteDC(IntPtr hdc);

    [DllImport("gdi32.dll", ExactSpelling = true)]
    public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

    [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
    public static extern bool DeleteObject(IntPtr hObject);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool DestroyIcon(IntPtr hIcon);

    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

    [DllImport("shell32.dll", EntryPoint = "#727")]
    public static extern int SHGetImageList(int iImageList, ref Guid riid, out IntPtr ppv);

    [DllImport("comctl32.dll", SetLastError = true)]
    public static extern IntPtr ImageList_GetIcon(IntPtr himl, int i, int flags);

    [DllImport("dwmapi.dll")]
    public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

    [DllImport("user32.dll")]
    public static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flAllocationType, uint flProtect);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint dwFreeType);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesRead);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesWritten);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr hObject);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    public static extern void SHChangeNotify(int wEventId, uint uFlags, string dwItem1, IntPtr dwItem2);

    [DllImport("shell32.dll")]
    public static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

    public static void AplicarAtributosWin11(IntPtr hwnd, bool escuro, bool cantosPequenos)
    {
        if (hwnd == IntPtr.Zero) return;
        try
        {
            int vEscuro = escuro ? 1 : 0;
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref vEscuro, 4);
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref vEscuro, 4);
        }
        catch { }

        try
        {
            int prefCanto = cantosPequenos ? DWMWCP_ROUNDSMALL : DWMWCP_ROUND;
            DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref prefCanto, 4);
        }
        catch { }

        try
        {
            int mica = DWMSBT_MAINWINDOW;
            DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref mica, 4);
        }
        catch { }
    }

    public static Bitmap ExtrairIconeNitido(string caminho)
    {
        try
        {
            SHFILEINFO shfi = new SHFILEINFO();
            IntPtr res = SHGetFileInfo(caminho, 0, ref shfi, (uint)Marshal.SizeOf(shfi), SHGFI_SYSICONINDEX);
            if (res != IntPtr.Zero)
            {
                Guid iidImageList = new Guid("46EB5926-582E-4017-9FDF-E8998DAA0950");
                IntPtr himl;
                if (SHGetImageList(SHIL_EXTRALARGE, ref iidImageList, out himl) == 0 && himl != IntPtr.Zero)
                {
                    IntPtr hIcon = ImageList_GetIcon(himl, shfi.iIcon, ILD_TRANSPARENT);
                    if (hIcon != IntPtr.Zero)
                    {
                        try
                        {
                            using (Icon ico = Icon.FromHandle(hIcon))
                                return new Bitmap(ico.ToBitmap());
                        }
                        finally { DestroyIcon(hIcon); }
                    }
                }
            }
        }
        catch { }

        try
        {
            SHFILEINFO shfi = new SHFILEINFO();
            IntPtr res = SHGetFileInfo(caminho, 0, ref shfi, (uint)Marshal.SizeOf(shfi), SHGFI_ICON | SHGFI_LARGEICON);
            if (res != IntPtr.Zero && shfi.hIcon != IntPtr.Zero)
            {
                try
                {
                    using (Icon ico = Icon.FromHandle(shfi.hIcon))
                        return new Bitmap(ico.ToBitmap());
                }
                finally { DestroyIcon(shfi.hIcon); }
            }
        }
        catch { }

        try
        {
            if (File.Exists(caminho))
            {
                using (Icon ico = Icon.ExtractAssociatedIcon(caminho))
                    if (ico != null) return new Bitmap(ico.ToBitmap());
            }
        }
        catch { }

        return null;
    }

    public static void DesenharLogoBolha(Graphics g, RectangleF area)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float raio = area.Width * 0.30f;

        using (GraphicsPath fundo = Graficos.Squircle(area, raio))
        using (LinearGradientBrush pincel = new LinearGradientBrush(
            area,
            Graficos.Cor(255, 46, 56, 76),
            Graficos.Cor(255, 24, 30, 44),
            45f))
        using (Pen borda = new Pen(Graficos.Cor(150, 255, 255, 255), Math.Max(1.2f, area.Width * 0.04f)))
        {
            g.FillPath(pincel, fundo);
            g.DrawPath(borda, fundo);
        }

        Color[] cores = new Color[] {
            Graficos.Cor(255, 96, 205, 255),
            Graficos.Cor(255, 118, 228, 162),
            Graficos.Cor(255, 255, 198, 102),
            Graficos.Cor(255, 246, 134, 178)
        };
        float pad = area.Width * 0.22f;
        float gap = area.Width * 0.09f;
        float tam = (area.Width - pad * 2f - gap) / 2f;
        for (int i = 0; i < 4; i++)
        {
            int col = i % 2;
            int lin = i / 2;
            RectangleF r = new RectangleF(area.X + pad + col * (tam + gap), area.Y + pad + lin * (tam + gap), tam, tam);
            using (GraphicsPath p = Graficos.Squircle(r, tam * 0.34f))
            using (SolidBrush b = new SolidBrush(cores[i]))
                g.FillPath(b, p);
        }
    }

    public static Icon CriarIconeBandeja()
    {
        using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);
            DesenharLogoBolha(g, new RectangleF(2, 2, 28, 28));
            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using (Icon temp = Icon.FromHandle(hIcon))
                    return (Icon)temp.Clone();
            }
            finally { DestroyIcon(hIcon); }
        }
    }

    public static void CriarAtalhoLnk(string caminhoLnk, string destinoExe, string pastaTrabalho, string descricao)
    {
        try
        {
            string dir = Path.GetDirectoryName(caminhoLnk);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            object atalho = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { caminhoLnk });
            Type scType = atalho.GetType();
            scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, atalho, new object[] { destinoExe });
            scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, atalho, new object[] { pastaTrabalho });
            scType.InvokeMember("Description", BindingFlags.SetProperty, null, atalho, new object[] { descricao });
            scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, atalho, new object[] { destinoExe + ",0" });
            scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, atalho, null);
        }
        catch { }
    }
}

// Grade unificada da Area de Trabalho + Interacao com SysListView32 do Explorer (empurrar icones e bolhas)
static class DesktopGrid
{
    public static void CalcularMetricasGrade(Rectangle wa, out int cols, out int lins, out int origemX, out int origemY)
    {
        cols = Math.Max(1, (wa.Width - 16) / PastaForm.LarguraFechada);
        lins = Math.Max(1, (wa.Height - 12) / PastaForm.AlturaFechada);
        origemX = wa.Left + (wa.Width - cols * PastaForm.LarguraFechada) / 2;
        origemY = wa.Top + 8;
    }

    public static Point PontoParaCelula(Point pt, Rectangle wa)
    {
        int cols, lins, ox, oy;
        CalcularMetricasGrade(wa, out cols, out lins, out ox, out oy);
        int col = (int)Math.Round((double)(pt.X - ox) / PastaForm.LarguraFechada);
        int lin = (int)Math.Round((double)(pt.Y - oy) / PastaForm.AlturaFechada);
        if (col < 0) col = 0;
        if (col >= cols) col = cols - 1;
        if (lin < 0) lin = 0;
        if (lin >= lins) lin = lins - 1;
        return new Point(col, lin);
    }

    public static Point CelulaParaPonto(int col, int lin, Rectangle wa)
    {
        int cols, lins, ox, oy;
        CalcularMetricasGrade(wa, out cols, out lins, out ox, out oy);
        if (col < 0) col = 0;
        if (col >= cols) col = cols - 1;
        if (lin < 0) lin = 0;
        if (lin >= lins) lin = lins - 1;
        return new Point(ox + col * PastaForm.LarguraFechada, oy + lin * PastaForm.AlturaFechada);
    }

    public static Point AjustarNaGrade(Point pt)
    {
        Rectangle wa = Screen.FromPoint(pt).WorkingArea;
        Point cel = PontoParaCelula(pt, wa);
        return CelulaParaPonto(cel.X, cel.Y, wa);
    }

    public static bool PosicoesColidem(Point a, Point b)
    {
        return Math.Abs(a.X - b.X) < (PastaForm.LarguraFechada - 14) &&
               Math.Abs(a.Y - b.Y) < (PastaForm.AlturaFechada - 14);
    }

    // Item 1: sempre cria novas bolhas do lado DIREITO da Area de Trabalho (coluna da direita para a esquerda, de cima para baixo)
    public static Point ProximaPosicaoLivreDireita(List<Point> ocupadas)
    {
        Rectangle wa = Screen.PrimaryScreen.WorkingArea;
        int cols, lins, ox, oy;
        CalcularMetricasGrade(wa, out cols, out lins, out ox, out oy);

        for (int col = cols - 1; col >= 0; col--)
        {
            for (int lin = 0; lin < lins; lin++)
            {
                Point cand = new Point(ox + col * PastaForm.LarguraFechada, oy + lin * PastaForm.AlturaFechada);
                bool livre = true;
                if (ocupadas != null)
                {
                    foreach (Point op in ocupadas)
                    {
                        if (PosicoesColidem(cand, op)) { livre = false; break; }
                    }
                }
                if (livre) return cand;
            }
        }
        return new Point(ox + (cols - 1) * PastaForm.LarguraFechada, oy);
    }

    // Item 3: encontra a celula vizinha livre mais natural para empurrar outra bolha pro lado
    public static Point CelulaVizinhaLivreParaEmpurrar(Point posAlvo, Point origemMovimento, List<Point> ocupadas)
    {
        Rectangle wa = Screen.FromPoint(posAlvo).WorkingArea;
        int cols, lins, ox, oy;
        CalcularMetricasGrade(wa, out cols, out lins, out ox, out oy);
        Point cel = PontoParaCelula(posAlvo, wa);

        bool metadeDireita = (posAlvo.X + PastaForm.LarguraFechada / 2) >= (wa.Left + wa.Width / 2);
        int dirLadoPrimaria = metadeDireita ? -1 : 1; // Na direita empurra p/ esquerda; na esquerda empurra p/ direita

        int dyMov = posAlvo.Y - origemMovimento.Y;
        int dirVertical = dyMov < 0 ? 1 : -1;

        // Ordem de preferencia imediata: pro lado (dentro da tela), lado oposto, baixo, cima
        Point[] imediatos = new Point[] {
            new Point(cel.X + dirLadoPrimaria, cel.Y),
            new Point(cel.X - dirLadoPrimaria, cel.Y),
            new Point(cel.X, cel.Y + 1),
            new Point(cel.X, cel.Y - 1),
            new Point(cel.X, cel.Y + dirVertical)
        };

        foreach (Point c in imediatos)
        {
            if (c.X < 0 || c.X >= cols || c.Y < 0 || c.Y >= lins) continue;
            Point pt = new Point(ox + c.X * PastaForm.LarguraFechada, oy + c.Y * PastaForm.AlturaFechada);
            if (!ColideComLista(pt, ocupadas)) return pt;
        }

        // Aneis concentricos caso os 4 vizinhos imediatos estejam cheios
        int maxRaio = Math.Max(cols, lins);
        for (int r = 1; r <= maxRaio; r++)
        {
            for (int dc = -r; dc <= r; dc++)
            {
                for (int dl = -r; dl <= r; dl++)
                {
                    if (Math.Max(Math.Abs(dc), Math.Abs(dl)) != r) continue;
                    int nc = cel.X + (dc == 0 ? 0 : (metadeDireita ? -dc : dc));
                    int nl = cel.Y + dl;
                    if (nc < 0 || nc >= cols || nl < 0 || nl >= lins) continue;
                    Point pt = new Point(ox + nc * PastaForm.LarguraFechada, oy + nl * PastaForm.AlturaFechada);
                    if (!ColideComLista(pt, ocupadas)) return pt;
                }
            }
        }

        return posAlvo;
    }

    private static bool ColideComLista(Point cand, List<Point> ocupadas)
    {
        if (ocupadas == null) return false;
        foreach (Point p in ocupadas)
            if (PosicoesColidem(cand, p)) return true;
        return false;
    }

    public static IntPtr ObterListViewDesktop()
    {
        try
        {
            IntPtr progman = Win32.FindWindow("Progman", null);
            if (progman != IntPtr.Zero)
            {
                IntPtr defView = Win32.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (defView != IntPtr.Zero)
                {
                    IntPtr lv = Win32.FindWindowEx(defView, IntPtr.Zero, "SysListView32", null);
                    if (lv != IntPtr.Zero) return lv;
                }
            }

            IntPtr worker = IntPtr.Zero;
            while ((worker = Win32.FindWindowEx(IntPtr.Zero, worker, "WorkerW", null)) != IntPtr.Zero)
            {
                IntPtr defView = Win32.FindWindowEx(worker, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (defView != IntPtr.Zero)
                {
                    IntPtr lv = Win32.FindWindowEx(defView, IntPtr.Zero, "SysListView32", null);
                    if (lv != IntPtr.Zero) return lv;
                }
            }
        }
        catch { }
        return IntPtr.Zero;
    }

    // Item 2: Empurra icones reais da Area de Trabalho do Windows quando uma bolha fica por cima deles
    public static void EmpurrarIconesDesktopSobBolhas(List<Rectangle> bolhasTela)
    {
        if (bolhasTela == null || bolhasTela.Count == 0) return;

        IntPtr hwndLV = ObterListViewDesktop();
        if (hwndLV == IntPtr.Zero) return;

        int qtd = (int)Win32.SendMessage(hwndLV, Win32.LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt64();
        if (qtd <= 0 || qtd > 2500) return;

        long sp = Win32.SendMessage(hwndLV, Win32.LVM_GETITEMSPACING, IntPtr.Zero, IntPtr.Zero).ToInt64();
        int sx = (int)(sp & 0xFFFF);
        int sy = (int)((sp >> 16) & 0xFFFF);
        if (sx < 48 || sx > 300) sx = 76;
        if (sy < 48 || sy > 300) sy = 104;

        uint pid;
        Win32.GetWindowThreadProcessId(hwndLV, out pid);
        if (pid == 0) return;

        IntPtr hProc = Win32.OpenProcess(Win32.PROCESS_VM_OPERATION | Win32.PROCESS_VM_READ | Win32.PROCESS_VM_WRITE, false, pid);
        if (hProc == IntPtr.Zero) return;

        IntPtr mem = IntPtr.Zero;
        try
        {
            mem = Win32.VirtualAllocEx(hProc, IntPtr.Zero, new UIntPtr(32), Win32.MEM_COMMIT | Win32.MEM_RESERVE, Win32.PAGE_READWRITE);
            if (mem == IntPtr.Zero) return;

            Point[] posCliente = new Point[qtd];
            Point[] centroTela = new Point[qtd];
            byte[] buf8 = new byte[8];
            byte[] buf16 = new byte[16];
            byte[] zeroRect = new byte[16]; // LVIR_BOUNDS = 0

            for (int i = 0; i < qtd; i++)
            {
                IntPtr lidos;
                Win32.SendMessage(hwndLV, Win32.LVM_GETITEMPOSITION, (IntPtr)i, mem);
                if (Win32.ReadProcessMemory(hProc, mem, buf8, 8, out lidos))
                {
                    posCliente[i] = new Point(BitConverter.ToInt32(buf8, 0), BitConverter.ToInt32(buf8, 4));
                }

                IntPtr escritos;
                Win32.WriteProcessMemory(hProc, mem, zeroRect, 16, out escritos);
                bool temRect = Win32.SendMessage(hwndLV, Win32.LVM_GETITEMRECT, (IntPtr)i, mem) != IntPtr.Zero &&
                               Win32.ReadProcessMemory(hProc, mem, buf16, 16, out lidos);

                Win32.POINT ptCentro;
                if (temRect)
                {
                    int l = BitConverter.ToInt32(buf16, 0);
                    int t = BitConverter.ToInt32(buf16, 4);
                    int r = BitConverter.ToInt32(buf16, 8);
                    int b = BitConverter.ToInt32(buf16, 12);
                    ptCentro = new Win32.POINT((l + r) / 2, (t + b) / 2);
                }
                else
                {
                    ptCentro = new Win32.POINT(posCliente[i].X + sx / 2, posCliente[i].Y + sy / 2);
                }
                Win32.ClientToScreen(hwndLV, ref ptCentro);
                centroTela[i] = new Point(ptCentro.X, ptCentro.Y);
            }

            bool moveuAlgum = false;

            for (int i = 0; i < qtd; i++)
            {
                Rectangle bolhaColidida;
                if (!IconeColideComAlgumaBolha(centroTela[i], bolhasTela, sx, sy, out bolhaColidida))
                    continue;

                Rectangle wa = Screen.FromPoint(centroTela[i]).WorkingArea;
                bool bolhaNaDireita = (bolhaColidida.X + bolhaColidida.Width / 2) >= (wa.Left + wa.Width / 2);
                int dirLado = bolhaNaDireita ? -1 : 1; // Empurra icone pro lado livre da tela

                Point melhorDelta = Point.Empty;
                bool achou = false;

                // Testa primeiro os vizinhos laterais/verticais diretos, depois expande em aneis
                List<Point> candidatos = new List<Point>();
                candidatos.Add(new Point(dirLado, 0));
                candidatos.Add(new Point(-dirLado, 0));
                candidatos.Add(new Point(0, 1));
                candidatos.Add(new Point(0, -1));
                candidatos.Add(new Point(dirLado, 1));
                candidatos.Add(new Point(dirLado, -1));

                for (int dist = 2; dist <= 22; dist++)
                {
                    for (int dc = -dist; dc <= dist; dc++)
                    {
                        int cOrd = bolhaNaDireita ? -dc : dc;
                        for (int dl = -dist; dl <= dist; dl++)
                        {
                            if (Math.Max(Math.Abs(cOrd), Math.Abs(dl)) != dist) continue;
                            candidatos.Add(new Point(cOrd, dl));
                        }
                    }
                }

                foreach (Point cand in candidatos)
                {
                    Point novoCentro = new Point(centroTela[i].X + cand.X * sx, centroTela[i].Y + cand.Y * sy);
                    if (novoCentro.X < wa.Left + 24 || novoCentro.X > wa.Right - 24 ||
                        novoCentro.Y < wa.Top + 24 || novoCentro.Y > wa.Bottom - 28)
                        continue;

                    Rectangle dummy;
                    if (IconeColideComAlgumaBolha(novoCentro, bolhasTela, sx, sy, out dummy))
                        continue;

                    bool bateEmOutroIcone = false;
                    for (int j = 0; j < qtd; j++)
                    {
                        if (j == i) continue;
                        if (Math.Abs(novoCentro.X - centroTela[j].X) < (int)(sx * 0.65) &&
                            Math.Abs(novoCentro.Y - centroTela[j].Y) < (int)(sy * 0.65))
                        {
                            bateEmOutroIcone = true;
                            break;
                        }
                    }
                    if (bateEmOutroIcone) continue;

                    melhorDelta = cand;
                    achou = true;
                    break;
                }

                if (achou)
                {
                    Point novaPosCli = new Point(posCliente[i].X + melhorDelta.X * sx, posCliente[i].Y + melhorDelta.Y * sy);
                    byte[] payload = new byte[8];
                    Array.Copy(BitConverter.GetBytes(novaPosCli.X), 0, payload, 0, 4);
                    Array.Copy(BitConverter.GetBytes(novaPosCli.Y), 0, payload, 4, 4);
                    IntPtr escritos;
                    if (Win32.WriteProcessMemory(hProc, mem, payload, 8, out escritos))
                    {
                        Win32.SendMessage(hwndLV, Win32.LVM_SETITEMPOSITION32, (IntPtr)i, mem);
                        moveuAlgum = true;

                        // Le posicao real apos snap do Explorer para os proximos icones nao empilharem
                        IntPtr lidos;
                        Win32.SendMessage(hwndLV, Win32.LVM_GETITEMPOSITION, (IntPtr)i, mem);
                        if (Win32.ReadProcessMemory(hProc, mem, buf8, 8, out lidos))
                        {
                            Point lida = new Point(BitConverter.ToInt32(buf8, 0), BitConverter.ToInt32(buf8, 4));
                            centroTela[i] = new Point(
                                centroTela[i].X + (lida.X - posCliente[i].X),
                                centroTela[i].Y + (lida.Y - posCliente[i].Y));
                            posCliente[i] = lida;
                        }
                        else
                        {
                            centroTela[i] = new Point(centroTela[i].X + melhorDelta.X * sx, centroTela[i].Y + melhorDelta.Y * sy);
                            posCliente[i] = novaPosCli;
                        }
                    }
                }
            }

            if (moveuAlgum)
                Win32.InvalidateRect(hwndLV, IntPtr.Zero, false);
        }
        catch { }
        finally
        {
            if (mem != IntPtr.Zero) Win32.VirtualFreeEx(hProc, mem, UIntPtr.Zero, Win32.MEM_RELEASE);
            Win32.CloseHandle(hProc);
        }
    }

    private static bool IconeColideComAlgumaBolha(Point centroIcone, List<Rectangle> bolhas, int sx, int sy, out Rectangle bolhaBatida)
    {
        int limX = Math.Min(Math.Max(PastaForm.LarguraFechada / 2 + 4, (int)(sx * 0.60)), Math.Max(48, sx - 10));
        int limY = Math.Min(Math.Max(PastaForm.AlturaFechada / 2 + 4, (int)(sy * 0.60)), Math.Max(54, sy - 10));

        foreach (Rectangle rb in bolhas)
        {
            int cbX = rb.X + rb.Width / 2;
            int cbY = rb.Y + rb.Height / 2;
            if (Math.Abs(centroIcone.X - cbX) < limX && Math.Abs(centroIcone.Y - cbY) < limY)
            {
                bolhaBatida = rb;
                return true;
            }
        }
        bolhaBatida = Rectangle.Empty;
        return false;
    }

    public static void AtualizarExplorerDesktop()
    {
        try
        {
            string deskUser = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string deskPub = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
            if (!string.IsNullOrEmpty(deskUser))
                Win32.SHChangeNotify(Win32.SHCNE_UPDATEDIR, Win32.SHCNF_PATHW, deskUser, IntPtr.Zero);
            if (!string.IsNullOrEmpty(deskPub))
                Win32.SHChangeNotify(Win32.SHCNE_UPDATEDIR, Win32.SHCNF_PATHW, deskPub, IntPtr.Zero);
            Win32.SHChangeNotify(Win32.SHCNE_ASSOCCHANGED, Win32.SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }
        catch { }
    }
}

// Item 4: Move itens da Area de Trabalho para dentro da bolha para sumirem do Desktop
static class RemovedorDesktop
{
    public static bool EhCaminhoDesktopPublico(string caminho)
    {
        try
        {
            string pub = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
            if (string.IsNullOrEmpty(pub)) return false;
            string prefixo = Path.GetFullPath(pub).TrimEnd('\\', '/') + "\\";
            string alvo = Path.GetFullPath(caminho);
            return alvo.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    private static void CopiarPastaRecursiva(string origem, string destino)
    {
        Directory.CreateDirectory(destino);
        foreach (string arq in Directory.GetFiles(origem))
            File.Copy(arq, Path.Combine(destino, Path.GetFileName(arq)), true);
        foreach (string dir in Directory.GetDirectories(origem))
            CopiarPastaRecursiva(dir, Path.Combine(destino, Path.GetFileName(dir)));
    }

    public static bool MoverItemParaBolha(string origem, string pastaBolha, List<string> pendentesPublicos)
    {
        if (string.IsNullOrEmpty(origem)) return false;
        string nome = Path.GetFileName(origem.TrimEnd('\\', '/'));
        if (string.IsNullOrEmpty(nome)) return false;

        Directory.CreateDirectory(pastaBolha);
        string destino = Path.Combine(pastaBolha, nome);
        if (string.Equals(Path.GetFullPath(origem), Path.GetFullPath(destino), StringComparison.OrdinalIgnoreCase))
            return true;

        if (Directory.Exists(origem))
        {
            if (Directory.Exists(destino))
                destino = Desinstalador.GerarCaminhoUnicoPasta(destino);

            try
            {
                Directory.Move(origem, destino);
                return true;
            }
            catch { }

            CopiarPastaRecursiva(origem, destino);
            if (!Directory.Exists(destino)) return false;

            try
            {
                Directory.Delete(origem, true);
                return true;
            }
            catch
            {
                if (EhCaminhoDesktopPublico(origem) && pendentesPublicos != null && !pendentesPublicos.Contains(origem))
                    pendentesPublicos.Add(origem);
                return true;
            }
        }
        else if (File.Exists(origem))
        {
            File.Copy(origem, destino, true);
            if (!File.Exists(destino)) return false;

            try { File.SetAttributes(origem, FileAttributes.Normal); }
            catch { }

            try
            {
                File.Delete(origem);
                return true;
            }
            catch
            {
                if (EhCaminhoDesktopPublico(origem) && pendentesPublicos != null && !pendentesPublicos.Contains(origem))
                    pendentesPublicos.Add(origem);
                return true;
            }
        }
        return false;
    }

    public static void FinalizarRemocaoDesktop(List<string> pendentesPublicos)
    {
        if (pendentesPublicos != null && pendentesPublicos.Count > 0)
        {
            try
            {
                string arqTemp = Path.Combine(Path.GetTempPath(), "bolha_limpar_pub_" + Guid.NewGuid().ToString("N") + ".txt");
                File.WriteAllLines(arqTemp, pendentesPublicos.ToArray());

                ProcessStartInfo psi = new ProcessStartInfo(Application.ExecutablePath);
                psi.Arguments = "--limpar-publicos \"" + arqTemp + "\"";
                psi.Verb = "runas";
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                Process pr = Process.Start(psi);
                if (pr != null) pr.WaitForExit(10000);

                if (File.Exists(arqTemp))
                    try { File.Delete(arqTemp); } catch { }
            }
            catch { }
            pendentesPublicos.Clear();
        }
        DesktopGrid.AtualizarExplorerDesktop();
    }

    public static void ExecutarLimpezaPublicosElevado(string arquivoLista)
    {
        try
        {
            if (string.IsNullOrEmpty(arquivoLista) || !File.Exists(arquivoLista)) return;
            foreach (string linha in File.ReadAllLines(arquivoLista))
            {
                string cam = (linha ?? "").Trim();
                if (cam.Length == 0 || !EhCaminhoDesktopPublico(cam)) continue;
                try
                {
                    if (File.Exists(cam))
                    {
                        try { File.SetAttributes(cam, FileAttributes.Normal); } catch { }
                        File.Delete(cam);
                    }
                    else if (Directory.Exists(cam))
                    {
                        Directory.Delete(cam, true);
                    }
                }
                catch { }
            }
            try { File.Delete(arquivoLista); } catch { }
            DesktopGrid.AtualizarExplorerDesktop();
        }
        catch { }
    }
}

static class Graficos
{
    public static int Byte255(int v)
    {
        if (v < 0) return 0;
        if (v > 255) return 255;
        return v;
    }

    public static Color Cor(int a, int r, int g, int b)
    {
        return Color.FromArgb(Byte255(a), Byte255(r), Byte255(g), Byte255(b));
    }

    public static Color Cor(int r, int g, int b)
    {
        return Color.FromArgb(255, Byte255(r), Byte255(g), Byte255(b));
    }

    public static Color CorAlpha(int a, Color baseCor)
    {
        return Color.FromArgb(Byte255(a), Byte255(baseCor.R), Byte255(baseCor.G), Byte255(baseCor.B));
    }

    public static GraphicsPath Squircle(RectangleF r, float raio)
    {
        GraphicsPath p = new GraphicsPath();
        if (r.Width <= 0 || r.Height <= 0) return p;
        float d = Math.Min(raio * 2f, Math.Min(r.Width, r.Height));
        if (d <= 1f) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void DesenharSombra(Graphics g, RectangleF caixa, float raio, int camadas, float deslocamentoY, int alphaMax)
    {
        for (int i = camadas; i >= 1; i--)
        {
            float exp = i * 1.9f;
            RectangleF rs = new RectangleF(caixa.X - exp, caixa.Y - exp * 0.55f + deslocamentoY, caixa.Width + exp * 2f, caixa.Height + exp * 2f);
            int a = Byte255(Math.Max(3, alphaMax / (i + 1)));
            using (GraphicsPath ps = Squircle(rs, raio + exp * 0.7f))
            using (SolidBrush bs = new SolidBrush(Cor(a, 0, 0, 0)))
                g.FillPath(bs, ps);
        }
    }

    // Desenha o texto completo (quebrando linhas e reduzindo a fonte se precisar), NUNCA corta com reticencias.
    public static void DesenharTextoCompleto(
        Graphics g,
        string texto,
        string nomeFonte,
        FontStyle estilo,
        float tamMax,
        float tamMin,
        RectangleF caixa,
        Color corTexto,
        int alphaTexto,
        bool comSombra,
        int alphaSombra,
        bool centralizarVertical)
    {
        if (string.IsNullOrEmpty(texto) || caixa.Width <= 4 || caixa.Height <= 4) return;

        using (StringFormat sf = new StringFormat())
        {
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = centralizarVertical ? StringAlignment.Center : StringAlignment.Near;
            sf.Trimming = StringTrimming.Character;
            sf.FormatFlags = StringFormatFlags.NoClip;

            float melhorTam = tamMin;
            int largMedida = Math.Max(12, (int)Math.Floor(caixa.Width));

            for (float t = tamMax; t >= tamMin; t -= 0.45f)
            {
                using (Font fTeste = new Font(nomeFonte, t, estilo))
                {
                    SizeF medido = g.MeasureString(texto, fTeste, largMedida, sf);
                    if (medido.Height <= caixa.Height + 1.5f && medido.Width <= caixa.Width + 2.5f)
                    {
                        melhorTam = t;
                        break;
                    }
                }
            }

            using (Font fFinal = new Font(nomeFonte, melhorTam, estilo))
            using (SolidBrush bTxt = new SolidBrush(CorAlpha(alphaTexto, corTexto)))
            {
                if (comSombra && alphaSombra > 0)
                {
                    RectangleF rSombra = new RectangleF(caixa.X + 0.9f, caixa.Y + 1.0f, caixa.Width, caixa.Height);
                    using (SolidBrush bSmb = new SolidBrush(Cor(alphaSombra, 0, 0, 0)))
                        g.DrawString(texto, fFinal, bSmb, rSombra, sf);
                }
                g.DrawString(texto, fFinal, bTxt, caixa, sf);
            }
        }
    }
}

static class Config
{
    public static double Transparencia = 0.92;
    public static string ModoTema = "sistema";
    public static Color CorFundo = Color.FromArgb(32, 34, 42);
    public static Color CorTexto = Color.White;
    public static int VelocidadeAnim = 240;
    public static int TamanhoIcone = 52;
    public static bool Instalado = false;
    public static bool PrimeiraConfigConcluida = false;

    public static string CaminhoArquivo
    {
        get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.txt"); }
    }

    public static void RestaurarPadrao()
    {
        Transparencia = 0.92;
        ModoTema = "sistema";
        CorFundo = Color.FromArgb(32, 34, 42);
        CorTexto = Color.White;
        VelocidadeAnim = 240;
        TamanhoIcone = 52;
    }

    public static void Carregar()
    {
        CarregarDe(CaminhoArquivo);
    }

    public static void CarregarDe(string caminho)
    {
        try
        {
            if (!File.Exists(caminho)) return;
            foreach (string l in File.ReadAllLines(caminho))
            {
                int idx = l.IndexOf('=');
                if (idx <= 0) continue;
                string chave = l.Substring(0, idx).Trim();
                string val = l.Substring(idx + 1).Trim();
                try
                {
                    if (chave == "transparencia")
                    {
                        double tr = double.Parse(val.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                        if (tr > 1.0) tr = tr / 100.0;
                        if (double.IsNaN(tr) || double.IsInfinity(tr)) tr = 0.92;
                        Transparencia = Math.Max(0.35, Math.Min(1.0, tr));
                    }
                    else if (chave == "modoTema")
                    {
                        if (val == "sistema" || val == "escuro" || val == "claro" || val == "personalizado")
                            ModoTema = val;
                    }
                    else if (chave == "corFundo")
                    {
                        Color cf = Color.FromArgb(int.Parse(val));
                        CorFundo = Graficos.Cor(255, cf.R, cf.G, cf.B);
                    }
                    else if (chave == "corTexto")
                    {
                        Color ct = Color.FromArgb(int.Parse(val));
                        CorTexto = Graficos.Cor(255, ct.R, ct.G, ct.B);
                    }
                    else if (chave == "velocidade")
                    {
                        VelocidadeAnim = Math.Max(60, Math.Min(1000, int.Parse(val)));
                    }
                    else if (chave == "icone")
                    {
                        TamanhoIcone = Math.Max(32, Math.Min(80, int.Parse(val)));
                    }
                    else if (chave == "instalado")
                    {
                        Instalado = (val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase));
                    }
                    else if (chave == "primeiraConfigConcluida")
                    {
                        PrimeiraConfigConcluida = (val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase));
                    }
                }
                catch { }
            }
        }
        catch { }
    }

    public static void Salvar()
    {
        SalvarEm(CaminhoArquivo);
    }

    public static void SalvarEm(string caminho)
    {
        try
        {
            File.WriteAllLines(caminho, new string[] {
                "transparencia=" + Transparencia.ToString(System.Globalization.CultureInfo.InvariantCulture),
                "modoTema=" + ModoTema,
                "corFundo=" + CorFundo.ToArgb(),
                "corTexto=" + CorTexto.ToArgb(),
                "velocidade=" + VelocidadeAnim,
                "icone=" + TamanhoIcone,
                "instalado=" + (Instalado ? "1" : "0"),
                "primeiraConfigConcluida=" + (PrimeiraConfigConcluida ? "1" : "0")
            });
        }
        catch { }
    }
}

static class TemaWin11
{
    public static bool SistemaEmModoEscuro()
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
            {
                if (k != null)
                {
                    object val = k.GetValue("AppsUseLightTheme");
                    if (val != null) return Convert.ToInt32(val) == 0;
                }
            }
        }
        catch { }
        return true;
    }

    public static bool UsarEscuroJanelas()
    {
        if (Config.ModoTema == "escuro") return true;
        if (Config.ModoTema == "claro") return false;
        return SistemaEmModoEscuro();
    }

    public static bool UsarEscuroBolha()
    {
        if (Config.ModoTema == "escuro") return true;
        if (Config.ModoTema == "claro") return false;
        if (Config.ModoTema == "personalizado")
        {
            double lum = 0.299 * Config.CorFundo.R + 0.587 * Config.CorFundo.G + 0.114 * Config.CorFundo.B;
            return lum < 145.0;
        }
        return SistemaEmModoEscuro();
    }

    public static Color CorFundoBolhaEfetiva()
    {
        if (Config.ModoTema == "personalizado") return Config.CorFundo;
        return UsarEscuroBolha() ? Graficos.Cor(30, 33, 41) : Graficos.Cor(243, 246, 251);
    }

    public static Color CorTextoBolhaAbertaEfetiva()
    {
        if (Config.ModoTema == "personalizado") return Config.CorTexto;
        return UsarEscuroBolha() ? Graficos.Cor(248, 249, 252) : Graficos.Cor(24, 26, 32);
    }

    public static Color CorTextoDesktopEfetiva()
    {
        if (Config.ModoTema == "personalizado") return Config.CorTexto;
        return Color.White;
    }

    public static Color FundoJanela(bool esc) { return esc ? Graficos.Cor(32, 32, 35) : Graficos.Cor(243, 243, 246); }
    public static Color FundoCartao(bool esc) { return esc ? Graficos.Cor(44, 44, 48) : Graficos.Cor(251, 251, 253); }
    public static Color FundoInput(bool esc) { return esc ? Graficos.Cor(36, 36, 40) : Color.White; }
    public static Color BordaCartao(bool esc) { return esc ? Graficos.Cor(64, 64, 70) : Graficos.Cor(224, 225, 230); }
    public static Color TextoPrimario(bool esc) { return esc ? Graficos.Cor(246, 246, 248) : Graficos.Cor(24, 25, 28); }
    public static Color TextoSecundario(bool esc) { return esc ? Graficos.Cor(176, 178, 186) : Graficos.Cor(96, 98, 106); }
    public static Color Destaque(bool esc) { return esc ? Graficos.Cor(0, 120, 212) : Graficos.Cor(0, 103, 192); }
    public static Color DestaqueClaro(bool esc) { return esc ? Graficos.Cor(96, 205, 255) : Graficos.Cor(0, 90, 175); }

    public static void AplicarEmForm(Form f)
    {
        bool esc = UsarEscuroJanelas();
        f.BackColor = FundoJanela(esc);
        f.ForeColor = TextoPrimario(esc);
        f.Font = new Font("Segoe UI", 9.5f);
        if (f.IsHandleCreated)
            Win32.AplicarAtributosWin11(f.Handle, esc, false);
        else
            f.HandleCreated += (s, e) => Win32.AplicarAtributosWin11(f.Handle, UsarEscuroJanelas(), false);
    }

    public static ContextMenuStrip CriarMenuFluent()
    {
        ContextMenuStrip m = new ContextMenuStrip();
        m.ShowImageMargin = false;
        m.Font = new Font("Segoe UI", 9.5f);
        m.Padding = new Padding(4);
        m.Opening += (s, e) =>
        {
            bool esc = UsarEscuroJanelas();
            m.Renderer = new MenuFluentRenderer(esc);
            m.BackColor = FundoCartao(esc);
            m.ForeColor = TextoPrimario(esc);
            Win32.AplicarAtributosWin11(m.Handle, esc, true);
        };
        return m;
    }
}

class MenuFluentRenderer : ToolStripProfessionalRenderer
{
    private bool escuro;
    public MenuFluentRenderer(bool escuro) : base(new CoresMenuFluent(escuro)) { this.escuro = escuro; RoundedEdges = true; }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        if (e.Item.Selected && e.Item.Enabled)
        {
            Rectangle r = new Rectangle(4, 1, e.Item.Width - 8, e.Item.Height - 2);
            Color c = escuro ? Graficos.Cor(255, 62, 64, 72) : Graficos.Cor(255, 234, 236, 242);
            using (GraphicsPath p = Graficos.Squircle(r, 5f))
            using (SolidBrush b = new SolidBrush(c))
                e.Graphics.FillPath(b, p);
        }
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? TemaWin11.TextoPrimario(escuro) : TemaWin11.TextoSecundario(escuro);
        base.OnRenderItemText(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        int y = e.Item.Height / 2;
        using (Pen p = new Pen(TemaWin11.BordaCartao(escuro), 1f))
            e.Graphics.DrawLine(p, 10, y, e.Item.Width - 10, y);
    }
}

class CoresMenuFluent : ProfessionalColorTable
{
    private bool esc;
    public CoresMenuFluent(bool esc) { this.esc = esc; }
    public override Color ToolStripDropDownBackground { get { return TemaWin11.FundoCartao(esc); } }
    public override Color MenuBorder { get { return TemaWin11.BordaCartao(esc); } }
    public override Color MenuItemBorder { get { return Color.Transparent; } }
    public override Color ImageMarginGradientBegin { get { return TemaWin11.FundoCartao(esc); } }
    public override Color ImageMarginGradientMiddle { get { return TemaWin11.FundoCartao(esc); } }
    public override Color ImageMarginGradientEnd { get { return TemaWin11.FundoCartao(esc); } }
}

class PainelCartaoFluent : Panel
{
    public bool DestaqueSutil = false;
    public PainelCartaoFluent()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Padding = new Padding(14);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        bool esc = TemaWin11.UsarEscuroJanelas();
        RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        Color fundo = DestaqueSutil
            ? (esc ? Graficos.Cor(38, 48, 62) : Graficos.Cor(238, 246, 255))
            : TemaWin11.FundoCartao(esc);
        Color borda = DestaqueSutil
            ? (esc ? Graficos.Cor(64, 110, 160) : Graficos.Cor(180, 212, 248))
            : TemaWin11.BordaCartao(esc);

        using (GraphicsPath p = Graficos.Squircle(r, 8f))
        using (SolidBrush b = new SolidBrush(fundo))
        using (Pen pen = new Pen(borda, 1f))
        {
            e.Graphics.FillPath(b, p);
            e.Graphics.DrawPath(pen, p);
        }
        base.OnPaint(e);
    }
}

class BotaoFluent : Button
{
    public bool Primario = false;
    public bool Perigo = false;
    private bool hover = false;
    private bool press = false;

    public BotaoFluent()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        DoubleBuffered = true;
        MouseEnter += (s, e) => { hover = true; Invalidate(); };
        MouseLeave += (s, e) => { hover = false; press = false; Invalidate(); };
        MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { press = true; Invalidate(); } };
        MouseUp += (s, e) => { press = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        bool esc = TemaWin11.UsarEscuroJanelas();

        Color corPai = Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : TemaWin11.FundoJanela(esc);
        if (Parent is PainelCartaoFluent)
        {
            PainelCartaoFluent pc = (PainelCartaoFluent)Parent;
            corPai = pc.DestaqueSutil
                ? (esc ? Graficos.Cor(38, 48, 62) : Graficos.Cor(238, 246, 255))
                : TemaWin11.FundoCartao(esc);
        }
        g.Clear(corPai);

        Color fundo, borda, texto;
        if (Primario)
        {
            Color baseD = TemaWin11.Destaque(esc);
            int delta = press ? -14 : (hover ? 16 : 0);
            fundo = Enabled ? Graficos.Cor(baseD.R + delta, baseD.G + delta, baseD.B + delta) : Graficos.Cor(110, 110, 115);
            borda = Graficos.Cor(45, 255, 255, 255);
            texto = Color.White;
        }
        else if (Perigo)
        {
            fundo = hover
                ? (esc ? Graficos.Cor(78, 36, 38) : Graficos.Cor(253, 232, 232))
                : (esc ? Graficos.Cor(56, 34, 36) : Graficos.Cor(250, 242, 242));
            borda = esc ? Graficos.Cor(130, 62, 64) : Graficos.Cor(228, 175, 175);
            texto = esc ? Graficos.Cor(255, 138, 138) : Graficos.Cor(185, 32, 32);
        }
        else
        {
            int bVal = esc ? (press ? 48 : (hover ? 64 : 54)) : (press ? 232 : (hover ? 244 : 252));
            fundo = Graficos.Cor(bVal, bVal, bVal + (esc ? 4 : 1));
            borda = TemaWin11.BordaCartao(esc);
            texto = Enabled ? TemaWin11.TextoPrimario(esc) : TemaWin11.TextoSecundario(esc);
        }

        RectangleF r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        using (GraphicsPath p = Graficos.Squircle(r, 6f))
        using (SolidBrush b = new SolidBrush(fundo))
        using (Pen pen = new Pen(borda, 1f))
        {
            g.FillPath(b, p);
            g.DrawPath(pen, p);
        }

        Font fUsada = Primario ? new Font("Segoe UI Semibold", Font.Size, FontStyle.Bold) : Font;
        TextRenderer.DrawText(g, Text, fUsada, new Rectangle(4, 0, Width - 8, Height), texto,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        if (Primario) fUsada.Dispose();
    }
}

static class Desinstalador
{
    public const string ChaveUninstall = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\Bolha";

    public static void MoverDiretorioSeguro(string origem, string destino)
    {
        try
        {
            Directory.Move(origem, destino);
            return;
        }
        catch { }

        Directory.CreateDirectory(destino);
        foreach (string arq in Directory.GetFiles(origem))
        {
            string destArq = GerarCaminhoUnicoArquivo(Path.Combine(destino, Path.GetFileName(arq)));
            File.Copy(arq, destArq, false);
            File.Delete(arq);
        }
        foreach (string sub in Directory.GetDirectories(origem))
            MoverDiretorioSeguro(sub, Path.Combine(destino, Path.GetFileName(sub)));
        Directory.Delete(origem, true);
    }

    public static string GerarCaminhoUnicoArquivo(string caminhoDesejado)
    {
        if (!File.Exists(caminhoDesejado) && !Directory.Exists(caminhoDesejado))
            return caminhoDesejado;

        string pasta = Path.GetDirectoryName(caminhoDesejado);
        string nome = Path.GetFileNameWithoutExtension(caminhoDesejado);
        string ext = Path.GetExtension(caminhoDesejado);
        int n = 2;
        while (true)
        {
            string tentativa = Path.Combine(pasta, nome + " (" + n + ")" + ext);
            if (!File.Exists(tentativa) && !Directory.Exists(tentativa))
                return tentativa;
            n++;
        }
    }

    public static string GerarCaminhoUnicoPasta(string caminhoDesejado)
    {
        if (!Directory.Exists(caminhoDesejado) && !File.Exists(caminhoDesejado))
            return caminhoDesejado;

        string pai = Path.GetDirectoryName(caminhoDesejado);
        string nome = Path.GetFileName(caminhoDesejado);
        int n = 2;
        while (true)
        {
            string tentativa = Path.Combine(pai, nome + " (" + n + ")");
            if (!Directory.Exists(tentativa) && !File.Exists(tentativa))
                return tentativa;
            n++;
        }
    }

    public static void DevolverItemParaDesktop(string origem)
    {
        string nome = Path.GetFileName(origem);
        if (nome.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
        {
            try { if (File.Exists(origem)) File.Delete(origem); } catch { }
            return;
        }

        string userDesktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string publicDesktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);

        if (Directory.Exists(origem))
        {
            string destino = GerarCaminhoUnicoPasta(Path.Combine(userDesktop, nome));
            MoverDiretorioSeguro(origem, destino);
        }
        else if (File.Exists(origem))
        {
            string ext = Path.GetExtension(origem).ToLowerInvariant();
            bool ehAtalho = (ext == ".lnk" || ext == ".url");
            string destinoDireto = Path.Combine(userDesktop, nome);

            if (ehAtalho)
            {
                bool jaExisteNoDesktop = File.Exists(destinoDireto) ||
                    (!string.IsNullOrEmpty(publicDesktop) && File.Exists(Path.Combine(publicDesktop, nome)));
                if (jaExisteNoDesktop)
                    File.Delete(origem);
                else
                {
                    File.Copy(origem, destinoDireto, false);
                    File.Delete(origem);
                }
            }
            else
            {
                string destino = GerarCaminhoUnicoArquivo(destinoDireto);
                File.Copy(origem, destino, false);
                File.Delete(origem);
            }
        }
    }

    public static int DevolverConteudoPasta(string pastaBolha)
    {
        int devolvidos = 0;
        if (!Directory.Exists(pastaBolha)) return 0;
        foreach (string entrada in Directory.GetFileSystemEntries(pastaBolha))
        {
            DevolverItemParaDesktop(entrada);
            devolvidos++;
        }
        DesktopGrid.AtualizarExplorerDesktop();
        return devolvidos;
    }

    public static void ExecutarComConfirmacao(GerenciadorBolhas app)
    {
        string baseApp = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        string dirPastas = Path.Combine(baseApp, "Pastas");
        int totalItens = 0;
        if (Directory.Exists(dirPastas))
        {
            foreach (string sub in Directory.GetDirectories(dirPastas))
            {
                foreach (string e in Directory.GetFileSystemEntries(sub))
                    if (!Path.GetFileName(e).Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
                        totalItens++;
            }
        }

        string msg = "Deseja desinstalar o Bolha?\n\n" +
            "• Todos os itens dentro das suas bolhas (" + totalItens + ") voltarao para a Area de Trabalho.\n" +
            "• Os atalhos da Inicializacao e Menu Iniciar serao removidos.\n" +
            "• Os arquivos do Bolha serao apagados.";

        if (MessageBox.Show(msg, "Desinstalar Bolha", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        ExecutarDireto(app, true);
    }

    public static void ExecutarDireto(GerenciadorBolhas app, bool mostrarMensagemFinal)
    {
        string baseApp = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        string dirPastas = Path.Combine(baseApp, "Pastas");

        if (Directory.Exists(dirPastas))
        {
            foreach (string sub in Directory.GetDirectories(dirPastas))
            {
                DevolverConteudoPasta(sub);
                try { Directory.Delete(sub, true); } catch { }
            }
            try { Directory.Delete(dirPastas, true); } catch { }
        }
        DesktopGrid.AtualizarExplorerDesktop();

        try
        {
            string startup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Bolha.lnk");
            if (File.Exists(startup)) File.Delete(startup);
        }
        catch { }

        try
        {
            string menuIniciar = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Bolha.lnk");
            if (File.Exists(menuIniciar)) File.Delete(menuIniciar);
        }
        catch { }

        try { Registry.CurrentUser.DeleteSubKeyTree(ChaveUninstall, false); }
        catch { }

        if (app != null) app.EncerrarParaDesinstalacao();

        foreach (string arqConfig in new string[] { "config.txt", "posicoes.txt", "erro.txt" })
        {
            try
            {
                string c = Path.Combine(baseApp, arqConfig);
                if (File.Exists(c)) File.Delete(c);
            }
            catch { }
        }

        if (mostrarMensagemFinal)
        {
            MessageBox.Show("Pronto! Seus programas e arquivos voltaram para a Area de Trabalho.\nO Bolha sera fechado e removido.",
                "Bolha desinstalado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        try
        {
            string exeAtual = Application.ExecutablePath;
            bool pastaCodigoFonte = File.Exists(Path.Combine(baseApp, "Bolha.cs"));
            string cmdLimpeza = "/c timeout /t 2 /nobreak >nul & del /f /q \"" + exeAtual + "\"";
            if (!pastaCodigoFonte)
            {
                string batInst = Path.Combine(baseApp, "instalar.bat");
                string batComp = Path.Combine(baseApp, "compilar.bat");
                cmdLimpeza += " & (if exist \"" + batInst + "\" del /f /q \"" + batInst + "\")" +
                              " & (if exist \"" + batComp + "\" del /f /q \"" + batComp + "\")" +
                              " & rmdir \"" + baseApp + "\"";
            }
            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", cmdLimpeza);
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.WorkingDirectory = Path.GetTempPath();
            Process.Start(psi);
        }
        catch { }

        Application.Exit();
        Environment.Exit(0);
    }
}

// Assistente de Instalacao Passo a Passo estilo Windows 11 Moderno
class InstaladorForm : Form
{
    public const string UrlRepositorio = "https://github.com/Mathiw-sudo/bolha";
    public const string UrlApoioAutor = "https://github.com/Mathiw-sudo";

    private int etapa = 0;
    private Panel containerEtapas;
    private Panel[] paineis = new Panel[4];
    private Label lblIndicadorEtapas;
    private BotaoFluent btnVoltar;
    private BotaoFluent btnAvancar;
    private LinkLabel lnkPortatil;

    private TextBox txtPastaDestino;
    private CheckBox chkIniciarWindows;
    private CheckBox chkMenuIniciar;
    private CheckBox chkReconfigurarBolhas;
    private CheckBox chkAbrirAgora;
    private Label lblInfoExistente;
    private Label lblResumoFinal;

    private string pastaInstaladaFinal = "";
    public bool ModoPortatilEscolhido = false;

    public InstaladorForm()
    {
        Text = "Instalador do Bolha";
        Size = new Size(600, 475);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        TemaWin11.AplicarEmForm(this);

        bool esc = TemaWin11.UsarEscuroJanelas();
        try { Icon = Win32.CriarIconeBandeja(); } catch { }

        lblIndicadorEtapas = new Label();
        lblIndicadorEtapas.Location = new Point(24, 14);
        lblIndicadorEtapas.Size = new Size(536, 22);
        lblIndicadorEtapas.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
        lblIndicadorEtapas.ForeColor = TemaWin11.DestaqueClaro(esc);
        Controls.Add(lblIndicadorEtapas);

        containerEtapas = new Panel();
        containerEtapas.Location = new Point(24, 42);
        containerEtapas.Size = new Size(536, 332);
        containerEtapas.BackColor = Color.Transparent;
        Controls.Add(containerEtapas);

        MontarEtapa0BoasVindas(esc);
        MontarEtapa1PastaOpcoes(esc);
        MontarEtapa2Apoio(esc);
        MontarEtapa3Concluido(esc);

        Panel barraRodape = new Panel();
        barraRodape.Location = new Point(0, 382);
        barraRodape.Size = new Size(600, 60);
        barraRodape.BackColor = TemaWin11.FundoCartao(esc);
        Controls.Add(barraRodape);

        lnkPortatil = new LinkLabel();
        lnkPortatil.Text = "Executar sem instalar (portatil)";
        lnkPortatil.Location = new Point(24, 18);
        lnkPortatil.AutoSize = true;
        lnkPortatil.LinkColor = TemaWin11.TextoSecundario(esc);
        lnkPortatil.ActiveLinkColor = TemaWin11.DestaqueClaro(esc);
        lnkPortatil.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkPortatil.Click += (s, e) =>
        {
            ModoPortatilEscolhido = true;
            DialogResult = DialogResult.Retry;
            Close();
        };
        barraRodape.Controls.Add(lnkPortatil);

        btnVoltar = new BotaoFluent();
        btnVoltar.Text = "Voltar";
        btnVoltar.Size = new Size(106, 34);
        btnVoltar.Location = new Point(332, 11);
        btnVoltar.Click += (s, e) => { if (etapa > 0 && etapa < 3) MostrarEtapa(etapa - 1); };
        barraRodape.Controls.Add(btnVoltar);

        btnAvancar = new BotaoFluent();
        btnAvancar.Primario = true;
        btnAvancar.Text = "Avancar";
        btnAvancar.Size = new Size(116, 34);
        btnAvancar.Location = new Point(446, 11);
        btnAvancar.Click += AoClicarAvancar;
        barraRodape.Controls.Add(btnAvancar);
        AcceptButton = btnAvancar;

        MostrarEtapa(0);
    }

    private string PastaRecomendadaPadrao()
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Desinstalador.ChaveUninstall))
            {
                if (k != null)
                {
                    object loc = k.GetValue("InstallLocation");
                    if (loc != null && loc.ToString().Trim().Length > 0)
                        return loc.ToString().Trim();
                }
            }
        }
        catch { }

        string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrEmpty(localApp))
            localApp = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(localApp, "Bolha");
    }

    private void MontarEtapa0BoasVindas(bool esc)
    {
        Panel p = new Panel();
        p.Dock = DockStyle.Fill;

        PictureBox logo = new PictureBox();
        logo.Size = new Size(64, 64);
        logo.Location = new Point(4, 6);
        Bitmap bmpLogo = new Bitmap(64, 64, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(bmpLogo))
            Win32.DesenharLogoBolha(g, new RectangleF(2, 2, 60, 60));
        logo.Image = bmpLogo;
        p.Controls.Add(logo);

        Label tit = new Label();
        tit.Text = "Bem-vindo ao Bolha";
        tit.Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold);
        tit.Location = new Point(80, 6);
        tit.Size = new Size(450, 34);
        p.Controls.Add(tit);

        Label sub = new Label();
        sub.Text = "Pastas estilo Android com visual Windows 11 Fluent na sua Area de Trabalho.";
        sub.ForeColor = TemaWin11.TextoSecundario(esc);
        sub.Font = new Font("Segoe UI", 10f);
        sub.Location = new Point(82, 42);
        sub.Size = new Size(450, 24);
        p.Controls.Add(sub);

        PainelCartaoFluent card = new PainelCartaoFluent();
        card.Location = new Point(0, 86);
        card.Size = new Size(536, 178);
        p.Controls.Add(card);

        string[] destaques = new string[] {
            "•  Limpa a tela de verdade: seus atalhos entram nas bolhas na lateral direita da tela.",
            "•  Comportamento natural: bolhas empurram icones e outras bolhas para o lado sem sobrepor.",
            "•  Discreto na bandeja: fica junto ao relogio (como a Steam), sem ocupar a barra de tarefas.",
            "•  Desinstalacao segura: se desinstalar, todos os seus programas voltam para a Area de Trabalho."
        };
        int y = 16;
        foreach (string item in destaques)
        {
            Label l = new Label();
            l.Text = item;
            l.Location = new Point(16, y);
            l.Size = new Size(504, 36);
            card.Controls.Add(l);
            y += 38;
        }

        Label rod = new Label();
        rod.Text = "Clique em Avancar para revisar a pasta recomendada ou instalar em poucos cliques.";
        rod.ForeColor = TemaWin11.TextoSecundario(esc);
        rod.Location = new Point(2, 282);
        rod.Size = new Size(532, 24);
        p.Controls.Add(rod);

        paineis[0] = p;
        containerEtapas.Controls.Add(p);
    }

    private void MontarEtapa1PastaOpcoes(bool esc)
    {
        Panel p = new Panel();
        p.Dock = DockStyle.Fill;

        Label tit = new Label();
        tit.Text = "Onde guardar suas bolhas e dados?";
        tit.Font = new Font("Segoe UI Semibold", 15f, FontStyle.Bold);
        tit.Location = new Point(0, 2);
        tit.Size = new Size(536, 30);
        p.Controls.Add(tit);

        Label sub = new Label();
        sub.Text = "A pasta padrao recomendada ja esta preenchida — voce pode mudar ou apenas clicar em Avancar.";
        sub.ForeColor = TemaWin11.TextoSecundario(esc);
        sub.Location = new Point(0, 34);
        sub.Size = new Size(536, 22);
        p.Controls.Add(sub);

        PainelCartaoFluent cardPasta = new PainelCartaoFluent();
        cardPasta.Location = new Point(0, 64);
        cardPasta.Size = new Size(536, 112);
        p.Controls.Add(cardPasta);

        Label lblCampo = new Label();
        lblCampo.Text = "Pasta de instalacao, bolhas e configuracoes:";
        lblCampo.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        lblCampo.Location = new Point(16, 12);
        lblCampo.Size = new Size(500, 20);
        cardPasta.Controls.Add(lblCampo);

        txtPastaDestino = new TextBox();
        txtPastaDestino.Text = PastaRecomendadaPadrao();
        txtPastaDestino.BackColor = TemaWin11.FundoInput(esc);
        txtPastaDestino.ForeColor = TemaWin11.TextoPrimario(esc);
        txtPastaDestino.BorderStyle = BorderStyle.FixedSingle;
        txtPastaDestino.Font = new Font("Segoe UI", 10f);
        txtPastaDestino.Location = new Point(16, 38);
        txtPastaDestino.Size = new Size(388, 27);
        txtPastaDestino.TextChanged += (s, e) => AtualizarAvisoPastaExistente();
        cardPasta.Controls.Add(txtPastaDestino);

        BotaoFluent btnProcurar = new BotaoFluent();
        btnProcurar.Text = "Procurar...";
        btnProcurar.Location = new Point(412, 36);
        btnProcurar.Size = new Size(108, 30);
        btnProcurar.Click += (s, e) =>
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Escolha onde o Bolha vai guardar o programa e suas bolhas:";
                fbd.SelectedPath = txtPastaDestino.Text;
                if (fbd.ShowDialog(this) == DialogResult.OK)
                {
                    string escolhida = fbd.SelectedPath;
                    if (!Path.GetFileName(escolhida.TrimEnd('\\', '/')).Equals("Bolha", StringComparison.OrdinalIgnoreCase))
                        escolhida = Path.Combine(escolhida, "Bolha");
                    txtPastaDestino.Text = escolhida;
                }
            }
        };
        cardPasta.Controls.Add(btnProcurar);

        Label dicaPasta = new Label();
        dicaPasta.Text = "Recomendado: pasta local do usuario (nao exige administrador e evita conflitos com OneDrive).";
        dicaPasta.ForeColor = TemaWin11.TextoSecundario(esc);
        dicaPasta.Font = new Font("Segoe UI", 8.5f);
        dicaPasta.Location = new Point(16, 74);
        dicaPasta.Size = new Size(504, 28);
        cardPasta.Controls.Add(dicaPasta);

        PainelCartaoFluent cardOpcoes = new PainelCartaoFluent();
        cardOpcoes.Location = new Point(0, 186);
        cardOpcoes.Size = new Size(536, 138);
        p.Controls.Add(cardOpcoes);

        chkIniciarWindows = new CheckBox();
        chkIniciarWindows.Text = "Iniciar o Bolha junto com o Windows (recomendado)";
        chkIniciarWindows.Checked = true;
        chkIniciarWindows.Location = new Point(16, 14);
        chkIniciarWindows.Size = new Size(500, 24);
        cardOpcoes.Controls.Add(chkIniciarWindows);

        chkMenuIniciar = new CheckBox();
        chkMenuIniciar.Text = "Criar atalho no Menu Iniciar";
        chkMenuIniciar.Checked = true;
        chkMenuIniciar.Location = new Point(16, 42);
        chkMenuIniciar.Size = new Size(500, 24);
        cardOpcoes.Controls.Add(chkMenuIniciar);

        chkReconfigurarBolhas = new CheckBox();
        chkReconfigurarBolhas.Text = "Abrir assistente para escolher itens / Auto Sorter ao abrir";
        chkReconfigurarBolhas.Checked = false;
        chkReconfigurarBolhas.Location = new Point(16, 70);
        chkReconfigurarBolhas.Size = new Size(500, 24);
        cardOpcoes.Controls.Add(chkReconfigurarBolhas);

        lblInfoExistente = new Label();
        lblInfoExistente.ForeColor = TemaWin11.DestaqueClaro(esc);
        lblInfoExistente.Font = new Font("Segoe UI", 8.5f);
        lblInfoExistente.Location = new Point(16, 98);
        lblInfoExistente.Size = new Size(504, 32);
        cardOpcoes.Controls.Add(lblInfoExistente);

        AtualizarAvisoPastaExistente();

        paineis[1] = p;
        containerEtapas.Controls.Add(p);
    }

    private void AtualizarAvisoPastaExistente()
    {
        try
        {
            string dir = (txtPastaDestino.Text ?? "").Trim();
            string dirPastas = Path.Combine(dir, "Pastas");
            int qtdBolhas = Directory.Exists(dirPastas) ? Directory.GetDirectories(dirPastas).Length : 0;
            if (qtdBolhas > 0)
            {
                chkReconfigurarBolhas.Visible = true;
                lblInfoExistente.Text = "Versao anterior detectada (" + qtdBolhas + " bolhas). O executavel antigo sera substituido mantendo suas bolhas e posicoes.";
            }
            else
            {
                chkReconfigurarBolhas.Visible = false;
                chkReconfigurarBolhas.Checked = true;
                lblInfoExistente.Text = "Primeira instalacao nesta pasta: o seletor de itens e Auto Sorter abrira automaticamente ao concluir.";
            }
        }
        catch { }
    }

    private void MontarEtapa2Apoio(bool esc)
    {
        Panel p = new Panel();
        p.Dock = DockStyle.Fill;

        Label badge = new Label();
        badge.Text = "PROJETO INDEPENDENTE • GRATUITO & OPEN SOURCE";
        badge.Font = new Font("Segoe UI Semibold", 8.25f, FontStyle.Bold);
        badge.ForeColor = TemaWin11.DestaqueClaro(esc);
        badge.Location = new Point(0, 2);
        badge.Size = new Size(536, 18);
        p.Controls.Add(badge);

        Label tit = new Label();
        tit.Text = "Apoie o projeto Bolha";
        tit.Font = new Font("Segoe UI Semibold", 15f, FontStyle.Bold);
        tit.Location = new Point(0, 22);
        tit.Size = new Size(536, 30);
        p.Controls.Add(tit);

        Label sub = new Label();
        sub.Text = "Tudo pronto para instalar! Enquanto isso, conheca como apoiar este projeto gratuito.";
        sub.ForeColor = TemaWin11.TextoSecundario(esc);
        sub.Location = new Point(0, 54);
        sub.Size = new Size(536, 22);
        p.Controls.Add(sub);

        PainelCartaoFluent card = new PainelCartaoFluent();
        card.DestaqueSutil = true;
        card.Location = new Point(0, 84);
        card.Size = new Size(536, 198);
        p.Controls.Add(card);

        Label autor = new Label();
        autor.Text = "Desenvolvido por Matheus Galdino (@Mathiw-sudo)";
        autor.Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);
        autor.Location = new Point(18, 16);
        autor.Size = new Size(500, 24);
        card.Controls.Add(autor);

        Label msg = new Label();
        msg.Text = "O Bolha foi criado para ser leve, portatil e sem propagandas na sua area de trabalho.\n\n" +
            "Se ele ajudar a organizar o seu PC, deixar uma estrela no repositorio do GitHub ou acompanhar os projetos do autor e a melhor forma gratuita de incentivar novas atualizacoes!";
        msg.Location = new Point(18, 46);
        msg.Size = new Size(500, 84);
        card.Controls.Add(msg);

        BotaoFluent btnStar = new BotaoFluent();
        btnStar.Text = "★  Deixar uma estrela no GitHub";
        btnStar.Location = new Point(18, 140);
        btnStar.Size = new Size(242, 38);
        btnStar.Click += (s, e) => AbrirUrl(UrlRepositorio);
        card.Controls.Add(btnStar);

        BotaoFluent btnAutor = new BotaoFluent();
        btnAutor.Text = "Conhecer projetos de @Mathiw-sudo";
        btnAutor.Location = new Point(272, 140);
        btnAutor.Size = new Size(246, 38);
        btnAutor.Click += (s, e) => AbrirUrl(UrlApoioAutor);
        card.Controls.Add(btnAutor);

        Label nota = new Label();
        nota.Text = "100% opcional — basta clicar em Instalar abaixo para concluir agora mesmo.";
        nota.ForeColor = TemaWin11.TextoSecundario(esc);
        nota.Font = new Font("Segoe UI", 8.75f);
        nota.Location = new Point(2, 294);
        nota.Size = new Size(532, 22);
        p.Controls.Add(nota);

        paineis[2] = p;
        containerEtapas.Controls.Add(p);
    }

    private void MontarEtapa3Concluido(bool esc)
    {
        Panel p = new Panel();
        p.Dock = DockStyle.Fill;

        Label tit = new Label();
        tit.Text = "Bolha instalado com sucesso!";
        tit.Font = new Font("Segoe UI Semibold", 17f, FontStyle.Bold);
        tit.Location = new Point(0, 12);
        tit.Size = new Size(536, 34);
        p.Controls.Add(tit);

        PainelCartaoFluent card = new PainelCartaoFluent();
        card.Location = new Point(0, 58);
        card.Size = new Size(536, 200);
        p.Controls.Add(card);

        lblResumoFinal = new Label();
        lblResumoFinal.Location = new Point(18, 18);
        lblResumoFinal.Size = new Size(500, 120);
        card.Controls.Add(lblResumoFinal);

        chkAbrirAgora = new CheckBox();
        chkAbrirAgora.Text = "Abrir o Bolha agora";
        chkAbrirAgora.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
        chkAbrirAgora.Checked = true;
        chkAbrirAgora.Location = new Point(18, 150);
        chkAbrirAgora.Size = new Size(490, 28);
        card.Controls.Add(chkAbrirAgora);

        paineis[3] = p;
        containerEtapas.Controls.Add(p);
    }

    private void AbrirUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch { }
    }

    private void MostrarEtapa(int nova)
    {
        etapa = nova;
        for (int i = 0; i < paineis.Length; i++)
            paineis[i].Visible = (i == etapa);

        string[] nomes = new string[] {
            "Passo 1 de 3  •  Boas-vindas",
            "Passo 2 de 3  •  Local das bolhas e opcoes",
            "Passo 3 de 3  •  Apoie o projeto e instale",
            "Concluido  •  Pronto para usar"
        };
        lblIndicadorEtapas.Text = nomes[etapa];

        btnVoltar.Visible = (etapa > 0 && etapa < 3);
        lnkPortatil.Visible = (etapa == 0);

        if (etapa == 0 || etapa == 1) btnAvancar.Text = "Avancar";
        else if (etapa == 2) btnAvancar.Text = "Instalar";
        else btnAvancar.Text = "Concluir";

        btnAvancar.Focus();
    }

    private void AoClicarAvancar(object sender, EventArgs e)
    {
        if (etapa == 0)
        {
            AtualizarAvisoPastaExistente();
            MostrarEtapa(1);
        }
        else if (etapa == 1)
        {
            string dir = (txtPastaDestino.Text ?? "").Trim();
            if (dir.Length < 3)
            {
                MessageBox.Show("Escolha uma pasta valida para instalar o Bolha.", "Instalador do Bolha");
                return;
            }
            MostrarEtapa(2);
        }
        else if (etapa == 2)
        {
            ExecutarInstalacaoReal();
        }
        else if (etapa == 3)
        {
            if (chkAbrirAgora.Checked && !string.IsNullOrEmpty(pastaInstaladaFinal))
            {
                try
                {
                    string exeFinal = Path.Combine(pastaInstaladaFinal, "Bolha.exe");
                    if (File.Exists(exeFinal))
                    {
                        ProcessStartInfo psi = new ProcessStartInfo(exeFinal);
                        psi.WorkingDirectory = pastaInstaladaFinal;
                        if (chkReconfigurarBolhas.Checked)
                            psi.Arguments = "--assistente";
                        psi.UseShellExecute = true;
                        Process.Start(psi);
                    }
                }
                catch { }
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void FecharInstanciasAntigas()
    {
        int meuPid = Process.GetCurrentProcess().Id;
        foreach (string nomeProc in new string[] { "Bolha", "BolhaSetup" })
        {
            try
            {
                foreach (Process pr in Process.GetProcessesByName(nomeProc))
                {
                    if (pr.Id == meuPid) continue;
                    try { pr.Kill(); pr.WaitForExit(2500); } catch { }
                }
            }
            catch { }
        }
    }

    private void ExecutarInstalacaoReal()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            btnAvancar.Enabled = false;
            btnVoltar.Enabled = false;

            string pastaDestino = Path.GetFullPath(txtPastaDestino.Text.Trim());
            Directory.CreateDirectory(pastaDestino);
            Directory.CreateDirectory(Path.Combine(pastaDestino, "Pastas"));

            FecharInstanciasAntigas();

            string exeAtual = Path.GetFullPath(Application.ExecutablePath);
            string exeDestino = Path.Combine(pastaDestino, "Bolha.exe");

            string pastaAntigaDesktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Bolha");
            string exeAntigoDesktop = Path.Combine(pastaAntigaDesktop, "Bolha.exe");
            if (!string.Equals(pastaAntigaDesktop, pastaDestino, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(exeAntigoDesktop, exeAtual, StringComparison.OrdinalIgnoreCase) &&
                File.Exists(exeAntigoDesktop))
            {
                try { File.Delete(exeAntigoDesktop); } catch { }
            }

            if (!string.Equals(exeAtual, exeDestino, StringComparison.OrdinalIgnoreCase))
            {
                if (File.Exists(exeDestino))
                    File.Delete(exeDestino);
                File.Copy(exeAtual, exeDestino, true);
            }

            string cfgDestino = Path.Combine(pastaDestino, "config.txt");
            Config.RestaurarPadrao();
            if (File.Exists(cfgDestino))
                Config.CarregarDe(cfgDestino);
            Config.Instalado = true;
            if (Directory.GetDirectories(Path.Combine(pastaDestino, "Pastas")).Length == 0)
            {
                Config.PrimeiraConfigConcluida = false;
                string posAntigo = Path.Combine(pastaDestino, "posicoes.txt");
                if (File.Exists(posAntigo))
                    try { File.Delete(posAntigo); } catch { }
            }
            Config.SalvarEm(cfgDestino);

            string lnkStartup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Bolha.lnk");
            if (chkIniciarWindows.Checked)
                Win32.CriarAtalhoLnk(lnkStartup, exeDestino, pastaDestino, "Bolha - Pastas na Area de Trabalho");
            else if (File.Exists(lnkStartup))
                try { File.Delete(lnkStartup); } catch { }

            string lnkPrograms = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Bolha.lnk");
            if (chkMenuIniciar.Checked)
                Win32.CriarAtalhoLnk(lnkPrograms, exeDestino, pastaDestino, "Bolha - Pastas na Area de Trabalho");

            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Desinstalador.ChaveUninstall))
                {
                    if (k != null)
                    {
                        k.SetValue("DisplayName", "Bolha");
                        k.SetValue("DisplayVersion", "2.1");
                        k.SetValue("Publisher", "Matheus Galdino");
                        k.SetValue("DisplayIcon", exeDestino);
                        k.SetValue("InstallLocation", pastaDestino);
                        k.SetValue("UninstallString", "\"" + exeDestino + "\" --desinstalar");
                        k.SetValue("URLInfoAbout", UrlRepositorio);
                        k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                        k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                    }
                }
            }
            catch { }

            pastaInstaladaFinal = pastaDestino;
            int qtdBolhas = Directory.GetDirectories(Path.Combine(pastaDestino, "Pastas")).Length;
            lblResumoFinal.Text =
                "• Pasta instalada:\n   " + pastaDestino + "\n\n" +
                "• Bandeja do sistema: o icone do Bolha ficara junto ao relogio do Windows.\n" +
                (qtdBolhas == 0
                    ? "• Ao abrir agora, voce podera escolher os itens da sua primeira bolha ou usar o Auto Sorter!"
                    : "• Suas " + qtdBolhas + " bolhas existentes e posicoes foram preservadas.");

            Cursor = Cursors.Default;
            btnAvancar.Enabled = true;
            MostrarEtapa(3);
        }
        catch (Exception ex)
        {
            Cursor = Cursors.Default;
            btnAvancar.Enabled = true;
            btnVoltar.Enabled = true;
            MessageBox.Show("Nao foi possivel concluir a instalacao:\n" + ex.Message, "Instalador do Bolha", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

class ItemBolha
{
    public string Caminho;
    public string NomeExibicao;
    public bool EhPasta;
    public Bitmap Icone;
}

class EditorTituloForm : Form
{
    private TextBox caixa;
    public string NovoTexto { get { return caixa.Text; } }
    public bool Confirmado = false;

    public EditorTituloForm(Rectangle boundsTela, string textoAtual, Color corFundo, Color corTexto, bool escuro)
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Bounds = boundsTela;
        int delta = escuro ? 18 : -14;
        BackColor = Graficos.Cor(corFundo.R + delta, corFundo.G + delta, corFundo.B + delta);
        TopMost = true;
        HandleCreated += (s, e) => Win32.AplicarAtributosWin11(Handle, escuro, true);

        caixa = new TextBox();
        caixa.Text = textoAtual;
        caixa.ForeColor = Graficos.Cor(corTexto.R, corTexto.G, corTexto.B);
        caixa.BackColor = BackColor;
        caixa.BorderStyle = BorderStyle.None;
        caixa.Font = new Font("Segoe UI Semibold", 13f, FontStyle.Bold);
        caixa.TextAlign = HorizontalAlignment.Center;
        caixa.Width = Width - 20;
        caixa.Location = new Point(10, Math.Max(2, (Height - caixa.PreferredHeight) / 2));
        Controls.Add(caixa);

        caixa.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Confirmado = true;
                Close();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                Confirmado = false;
                Close();
            }
        };

        Deactivate += (s, e) =>
        {
            if (!IsDisposed && Visible)
            {
                Confirmado = true;
                Close();
            }
        };

        Shown += (s, e) => { caixa.Focus(); caixa.SelectAll(); };
    }
}

class PastaForm : Form
{
    public const int LarguraFechada = 94;
    public const int AlturaFechada = 110;
    private const int LarguraAberta = 488;
    private const int AlturaAberta = 516;
    private const int ColunasGrade = 4;
    private const int LinhasGrade = 3;
    private const int ItensPorPagina = ColunasGrade * LinhasGrade;

    private GerenciadorBolhas gerenciador;
    private string pasta;
    private string nome;
    private bool aberta = false;

    private Point mouseDownPos;
    private Point formDownPos;
    private Point itemDragDownPos;
    private int indiceMouseDown = -1;
    private bool arrastou = false;
    private bool hoverBolha = false;
    private bool hoverTitulo = false;
    private int hoverItem = -1;
    private int paginaAtual = 0;
    private bool bloqueiaFecharDeactivate = false;

    private Point posicaoOriginal;
    private static string arquivoPosicoes = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "posicoes.txt");

    private List<ItemBolha> itens = new List<ItemBolha>();
    private Form overlay;
    private ContextMenuStrip menuPasta;
    private ToolTip dica;

    private System.Windows.Forms.Timer anim;
    private System.Windows.Forms.Timer animEmpurrao;
    private Rectangle animDe, animPara;
    private double progressoAbertura = 0.0;
    private bool animAbrindo;
    private Stopwatch relogio;

    public string CaminhoPasta { get { return pasta; } }
    public string NomeBolha { get { return nome; } }
    public Point PosicaoOriginal { get { return posicaoOriginal; } }

    public Rectangle RetanguloFechado
    {
        get { return new Rectangle(posicaoOriginal.X, posicaoOriginal.Y, LarguraFechada, AlturaFechada); }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= Win32.WS_EX_LAYERED | Win32.WS_EX_TOOLWINDOW;
            return cp;
        }
    }

    public static bool TemPosicaoSalva(string nomeBolha, out Point posSalva)
    {
        posSalva = Point.Empty;
        try
        {
            if (File.Exists(arquivoPosicoes))
            {
                foreach (string linha in File.ReadAllLines(arquivoPosicoes))
                {
                    string[] p = linha.Split(';');
                    if (p.Length == 3 && p[0] == nomeBolha)
                    {
                        posSalva = new Point(int.Parse(p[1]), int.Parse(p[2]));
                        return true;
                    }
                }
            }
        }
        catch { }
        return false;
    }

    public static void LimparPosicoesOrfas(string baseDir)
    {
        try
        {
            if (!File.Exists(arquivoPosicoes)) return;
            HashSet<string> existentes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (Directory.Exists(baseDir))
            {
                foreach (string d in Directory.GetDirectories(baseDir))
                    existentes.Add(Path.GetFileName(d));
            }
            List<string> manter = new List<string>();
            foreach (string linha in File.ReadAllLines(arquivoPosicoes))
            {
                string[] p = linha.Split(';');
                if (p.Length == 3 && existentes.Contains(p[0]))
                    manter.Add(linha);
            }
            File.WriteAllLines(arquivoPosicoes, manter.ToArray());
        }
        catch { }
    }

    public PastaForm(GerenciadorBolhas gerenciador, string caminho, Point posInicial, bool gravarPosInicial)
    {
        this.gerenciador = gerenciador;
        pasta = caminho;
        nome = Path.GetFileName(caminho);

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Point ajustada = DesktopGrid.AjustarNaGrade(posInicial);
        Location = ajustada;
        posicaoOriginal = ajustada;
        Size = new Size(LarguraFechada, AlturaFechada);
        KeyPreview = true;

        if (gravarPosInicial)
            SalvarPosicao(null);

        dica = new ToolTip();
        dica.InitialDelay = 450;

        MontarMenuPasta();
        CarregarItens();

        MouseDown += AoMouseDown;
        MouseMove += AoMouseMove;
        MouseUp += AoMouseUp;
        MouseLeave += (s, e) =>
        {
            if (hoverBolha || hoverTitulo || hoverItem != -1)
            {
                hoverBolha = false;
                hoverTitulo = false;
                hoverItem = -1;
                Cursor = Cursors.Default;
                dica.SetToolTip(this, null);
                AtualizarCamada();
            }
        };
        MouseWheel += AoMouseWheel;
        KeyDown += (s, e) =>
        {
            if (!aberta) return;
            if (e.KeyCode == Keys.Escape) Alternar();
            else if (e.KeyCode == Keys.Right) MudarPagina(paginaAtual + 1);
            else if (e.KeyCode == Keys.Left) MudarPagina(paginaAtual - 1);
        };

        AllowDrop = true;
        System.Windows.Forms.Timer hoverTimer = new System.Windows.Forms.Timer();
        hoverTimer.Interval = 600;
        hoverTimer.Tick += (s2, e) => { hoverTimer.Stop(); if (!aberta) Alternar(); };
        DragEnter += (s2, e) =>
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Move;
                if (!aberta) hoverTimer.Start();
            }
        };
        DragLeave += (s2, e) => hoverTimer.Stop();
        DragDrop += (s2, e) =>
        {
            hoverTimer.Stop();
            string[] arquivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            MoverParaDentro(arquivos);
        };

        Deactivate += (s, e) =>
        {
            if (aberta && !bloqueiaFecharDeactivate && (anim == null || !anim.Enabled))
                Alternar();
        };

        Shown += (s, e) => AtualizarCamada();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (animEmpurrao != null) { animEmpurrao.Stop(); animEmpurrao.Dispose(); animEmpurrao = null; }
        FecharOverlay();
        LimparIconesCache();
        if (dica != null) dica.Dispose();
        base.OnFormClosed(e);
    }

    // Item 3: Recebe empurrao suave de outra bolha quando sobreposta, atualizando e salvando posicaoOriginal imediatamente
    public void EmpurrarPara(Point novoDestino, bool animar)
    {
        Point origemSlide = Location;
        posicaoOriginal = novoDestino;
        SalvarPosicao(null);

        if (aberta) return;

        if (!animar || !Visible || !IsHandleCreated || origemSlide == novoDestino)
        {
            Location = novoDestino;
            AtualizarCamada();
            return;
        }

        if (animEmpurrao != null) { animEmpurrao.Stop(); animEmpurrao.Dispose(); animEmpurrao = null; }
        Stopwatch sw = Stopwatch.StartNew();
        animEmpurrao = new System.Windows.Forms.Timer();
        animEmpurrao.Interval = 10;
        animEmpurrao.Tick += (s, e) =>
        {
            if (aberta || IsDisposed)
            {
                animEmpurrao.Stop();
                animEmpurrao.Dispose();
                animEmpurrao = null;
                return;
            }
            double t = Math.Min(1.0, sw.ElapsedMilliseconds / 140.0);
            double ease = 1.0 - Math.Pow(1.0 - t, 3.0);
            Location = new Point(
                (int)Math.Round(origemSlide.X + (novoDestino.X - origemSlide.X) * ease),
                (int)Math.Round(origemSlide.Y + (novoDestino.Y - origemSlide.Y) * ease));
            if (t >= 1.0)
            {
                Location = posicaoOriginal;
                animEmpurrao.Stop();
                animEmpurrao.Dispose();
                animEmpurrao = null;
            }
        };
        animEmpurrao.Start();
    }

    private void MontarMenuPasta()
    {
        menuPasta = TemaWin11.CriarMenuFluent();
        menuPasta.Opening += (s, e) => bloqueiaFecharDeactivate = true;
        menuPasta.Closed += (s, e) => bloqueiaFecharDeactivate = false;

        menuPasta.Items.Add("Abrir", null, (s2, e) => { if (!aberta) Alternar(); });
        menuPasta.Items.Add("Nova bolha / Auto Sorter...", null, (s2, e) => gerenciador.CriarNovaBolhaInterativa());
        menuPasta.Items.Add("Configuracoes...", null, (s2, e) => AbrirConfiguracoes());
        menuPasta.Items.Add("Abrir no Explorer", null, (s2, e) =>
        {
            try { Process.Start("explorer.exe", "\"" + pasta + "\""); } catch { }
        });
        menuPasta.Items.Add(new ToolStripSeparator());
        menuPasta.Items.Add("Excluir esta bolha (devolver icones)", null, (s2, e) => ExcluirEstaBolha());
    }

    private void AbrirConfiguracoes()
    {
        bloqueiaFecharDeactivate = true;
        try
        {
            using (ConfigForm cf = new ConfigForm(gerenciador))
                cf.ShowDialog(this);
        }
        finally { bloqueiaFecharDeactivate = false; }
    }

    private void ExcluirEstaBolha()
    {
        bloqueiaFecharDeactivate = true;
        try
        {
            if (MessageBox.Show(
                "Excluir a bolha \"" + nome + "\"?\n\nOs programas e arquivos dentro dela voltarao para a Area de Trabalho.",
                "Excluir bolha", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (aberta) FecharImediato();
            Desinstalador.DevolverConteudoPasta(pasta);
            try { Directory.Delete(pasta, true); } catch { }
            RemoverPosicaoSalva(nome);
            gerenciador.RemoverDaLista(this);
            Close();
        }
        finally { bloqueiaFecharDeactivate = false; }
    }

    private void MoverParaDentro(string[] caminhos)
    {
        if (caminhos == null) return;
        List<string> pendentesPub = new List<string>();
        foreach (string arq in caminhos)
        {
            try { RemovedorDesktop.MoverItemParaBolha(arq, pasta, pendentesPub); }
            catch { }
        }
        RemovedorDesktop.FinalizarRemocaoDesktop(pendentesPub);
        CarregarItens();
        AtualizarCamada();
    }

    private void LimparIconesCache()
    {
        foreach (ItemBolha it in itens)
            if (it.Icone != null) { it.Icone.Dispose(); it.Icone = null; }
        itens.Clear();
    }

    public void CarregarItens()
    {
        LimparIconesCache();
        if (!Directory.Exists(pasta)) return;

        string[] entradas = Directory.GetFileSystemEntries(pasta);
        Array.Sort(entradas, StringComparer.CurrentCultureIgnoreCase);
        foreach (string ent in entradas)
        {
            string nomeArq = Path.GetFileName(ent);
            if (nomeArq.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
            bool ehDir = Directory.Exists(ent);
            ItemBolha item = new ItemBolha();
            item.Caminho = ent;
            item.EhPasta = ehDir;
            item.NomeExibicao = ehDir ? nomeArq : Path.GetFileNameWithoutExtension(ent);
            item.Icone = Win32.ExtrairIconeNitido(ent);
            itens.Add(item);
        }

        int maxPag = Math.Max(0, TotalPaginas() - 1);
        if (paginaAtual > maxPag) paginaAtual = maxPag;
    }

    private int TotalPaginas()
    {
        if (itens.Count == 0) return 1;
        return (itens.Count + ItensPorPagina - 1) / ItensPorPagina;
    }

    private void MudarPagina(int nova)
    {
        int total = TotalPaginas();
        if (nova < 0 || nova >= total || nova == paginaAtual) return;
        paginaAtual = nova;
        hoverItem = -1;
        AtualizarCamada();
    }

    private Rectangle RetanguloCartaoAberto()
    {
        return new Rectangle(12, 10, Width - 24, Height - 24);
    }

    private Rectangle RetanguloTituloAberto()
    {
        Rectangle c = RetanguloCartaoAberto();
        return new Rectangle(c.X + 28, c.Y + 10, c.Width - 56, 44);
    }

    private Rectangle RetanguloCelulaItem(int indiceNaPagina)
    {
        Rectangle c = RetanguloCartaoAberto();
        int gradeX = c.X + 16;
        int gradeY = c.Y + 62;
        int largCelula = (c.Width - 32) / ColunasGrade;
        int altCelula = 132;
        int col = indiceNaPagina % ColunasGrade;
        int lin = indiceNaPagina / ColunasGrade;
        return new Rectangle(gradeX + col * largCelula, gradeY + lin * altCelula, largCelula, altCelula);
    }

    private int IndiceItemEm(Point pt)
    {
        if (!aberta) return -1;
        int inicio = paginaAtual * ItensPorPagina;
        int fim = Math.Min(itens.Count, inicio + ItensPorPagina);
        for (int i = inicio; i < fim; i++)
        {
            Rectangle r = RetanguloCelulaItem(i - inicio);
            if (r.Contains(pt)) return i;
        }
        return -1;
    }

    private int IndicePontoPaginaEm(Point pt)
    {
        int total = TotalPaginas();
        if (!aberta || total <= 1) return -1;
        Rectangle c = RetanguloCartaoAberto();
        int yCentro = c.Bottom - 20;
        int largTotal = total * 16;
        int xInicio = c.X + (c.Width - largTotal) / 2;
        for (int p = 0; p < total; p++)
        {
            Rectangle rp = new Rectangle(xInicio + p * 16 - 3, yCentro - 8, 18, 16);
            if (rp.Contains(pt)) return p;
        }
        return -1;
    }

    private void AoMouseWheel(object sender, MouseEventArgs e)
    {
        if (!aberta) return;
        if (e.Delta < 0) MudarPagina(paginaAtual + 1);
        else if (e.Delta > 0) MudarPagina(paginaAtual - 1);
    }

    private void AoMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        if (!aberta && animEmpurrao != null)
        {
            animEmpurrao.Stop();
            animEmpurrao.Dispose();
            animEmpurrao = null;
            Location = posicaoOriginal;
        }
        mouseDownPos = Cursor.Position;
        formDownPos = Location;
        arrastou = false;
        indiceMouseDown = aberta ? IndiceItemEm(e.Location) : -1;
        itemDragDownPos = Cursor.Position;
    }

    private void AoMouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            if (!aberta)
            {
                int dx = Cursor.Position.X - mouseDownPos.X;
                int dy = Cursor.Position.Y - mouseDownPos.Y;
                if (arrastou || Math.Abs(dx) > 4 || Math.Abs(dy) > 4)
                {
                    arrastou = true;
                    Location = new Point(formDownPos.X + dx, formDownPos.Y + dy);
                }
            }
            else if (indiceMouseDown >= 0 && indiceMouseDown < itens.Count)
            {
                int dx = Math.Abs(Cursor.Position.X - itemDragDownPos.X);
                int dy = Math.Abs(Cursor.Position.Y - itemDragDownPos.Y);
                if (dx > 6 || dy > 6)
                {
                    string caminho = itens[indiceMouseDown].Caminho;
                    indiceMouseDown = -1;
                    arrastou = true;
                    bloqueiaFecharDeactivate = true;
                    try
                    {
                        DataObject dados = new DataObject(DataFormats.FileDrop, new string[] { caminho });
                        DoDragDrop(dados, DragDropEffects.Move | DragDropEffects.Copy);
                    }
                    finally { bloqueiaFecharDeactivate = false; }
                    CarregarItens();
                    AtualizarCamada();
                    gerenciador.RecarregarItensTodas();
                }
            }
            return;
        }

        if (!aberta)
        {
            bool dentro = new Rectangle(8, 2, LarguraFechada - 16, AlturaFechada - 4).Contains(e.Location);
            if (dentro != hoverBolha)
            {
                hoverBolha = dentro;
                Cursor = dentro ? Cursors.Hand : Cursors.Default;
                AtualizarCamada();
            }
        }
        else
        {
            bool sobreTit = RetanguloTituloAberto().Contains(e.Location);
            int idx = sobreTit ? -1 : IndiceItemEm(e.Location);
            int idxPag = (sobreTit || idx >= 0) ? -1 : IndicePontoPaginaEm(e.Location);

            Cursor = (sobreTit || idx >= 0 || idxPag >= 0) ? Cursors.Hand : Cursors.Default;

            if (sobreTit != hoverTitulo || idx != hoverItem)
            {
                hoverTitulo = sobreTit;
                hoverItem = idx;
                if (sobreTit)
                    dica.SetToolTip(this, "Clique para renomear a bolha");
                else
                    dica.SetToolTip(this, null);
                AtualizarCamada();
            }
        }
    }

    private void AoMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
        {
            if (aberta)
            {
                int idx = IndiceItemEm(e.Location);
                if (idx >= 0 && idx < itens.Count)
                {
                    MostrarMenuAtalho(itens[idx]);
                    return;
                }
            }
            bloqueiaFecharDeactivate = true;
            menuPasta.Show(Cursor.Position);
            return;
        }

        if (e.Button != MouseButtons.Left) return;

        if (!aberta)
        {
            if (arrastou)
            {
                Point posAntes = posicaoOriginal;
                Location = DesktopGrid.AjustarNaGrade(Location);
                posicaoOriginal = Location;
                SalvarPosicao(null);

                // Item 3: Se soltou sobre outra bolha, empurra a outra bolha pro lado!
                gerenciador.ResolverColisoesAposMover(this, posAntes);

                // Item 2: Se soltou sobre um icone da Area de Trabalho, empurra o icone pro lado!
                gerenciador.EmpurrarIconesDesktopAgora();

                AtualizarCamada();
            }
            else
            {
                Alternar();
            }
            return;
        }

        if (arrastou)
        {
            indiceMouseDown = -1;
            return;
        }

        if (!RetanguloCartaoAberto().Contains(e.Location))
        {
            Alternar();
            return;
        }

        if (RetanguloTituloAberto().Contains(e.Location))
        {
            EditarTituloInline();
            return;
        }

        int pontoPag = IndicePontoPaginaEm(e.Location);
        if (pontoPag >= 0)
        {
            MudarPagina(pontoPag);
            return;
        }

        int clicado = IndiceItemEm(e.Location);
        if (clicado >= 0 && clicado == indiceMouseDown && clicado < itens.Count)
        {
            AbrirItem(itens[clicado].Caminho);
        }
        indiceMouseDown = -1;
    }

    private void MostrarMenuAtalho(ItemBolha item)
    {
        ContextMenuStrip menu = TemaWin11.CriarMenuFluent();
        menu.Opening += (s, e) => bloqueiaFecharDeactivate = true;
        menu.Closed += (s, e) => bloqueiaFecharDeactivate = false;

        string caminho = item.Caminho;
        menu.Items.Add("Abrir", null, (s, e) => AbrirItem(caminho));
        menu.Items.Add("Devolver para a Area de Trabalho", null, (s, e) =>
        {
            try
            {
                Desinstalador.DevolverItemParaDesktop(caminho);
                DesktopGrid.AtualizarExplorerDesktop();
                CarregarItens();
                AtualizarCamada();
                gerenciador.AgendarEmpurrarIconesDesktop(380);
            }
            catch { }
        });
        menu.Items.Add("Abrir local do arquivo", null, (s, e) =>
        {
            try { Process.Start("explorer.exe", "/select,\"" + caminho + "\""); } catch { }
        });
        menu.Items.Add("Copiar caminho", null, (s, e) =>
        {
            try { Clipboard.SetText(caminho); } catch { }
        });
        bloqueiaFecharDeactivate = true;
        menu.Show(Cursor.Position);
    }

    private void EditarTituloInline()
    {
        if (!aberta) return;
        Rectangle rt = RetanguloTituloAberto();
        Rectangle naTela = new Rectangle(Left + rt.X, Top + rt.Y + 4, rt.Width, rt.Height - 8);
        bloqueiaFecharDeactivate = true;
        try
        {
            Color cf = TemaWin11.CorFundoBolhaEfetiva();
            Color ct = TemaWin11.CorTextoBolhaAbertaEfetiva();
            bool esc = TemaWin11.UsarEscuroBolha();
            using (EditorTituloForm ed = new EditorTituloForm(naTela, nome, cf, ct, esc))
            {
                ed.ShowDialog(this);
                if (ed.Confirmado)
                    Renomear(ed.NovoTexto);
            }
        }
        finally
        {
            bloqueiaFecharDeactivate = false;
            if (aberta) Activate();
            AtualizarCamada();
        }
    }

    public void SalvarPosicao(string nomeAntigo)
    {
        try
        {
            List<string> linhas = new List<string>();
            if (File.Exists(arquivoPosicoes))
            {
                foreach (string linha in File.ReadAllLines(arquivoPosicoes))
                {
                    if (linha.StartsWith(nome + ";")) continue;
                    if (!string.IsNullOrEmpty(nomeAntigo) && linha.StartsWith(nomeAntigo + ";")) continue;
                    linhas.Add(linha);
                }
            }
            linhas.Add(nome + ";" + posicaoOriginal.X + ";" + posicaoOriginal.Y);
            File.WriteAllLines(arquivoPosicoes, linhas.ToArray());
        }
        catch { }
    }

    private void RemoverPosicaoSalva(string nomeAlvo)
    {
        try
        {
            if (!File.Exists(arquivoPosicoes)) return;
            List<string> linhas = new List<string>();
            foreach (string linha in File.ReadAllLines(arquivoPosicoes))
                if (!linha.StartsWith(nomeAlvo + ";")) linhas.Add(linha);
            File.WriteAllLines(arquivoPosicoes, linhas.ToArray());
        }
        catch { }
    }

    private void MostrarOverlay()
    {
        FecharOverlay();
        Rectangle tela = Screen.FromPoint(posicaoOriginal).Bounds;
        overlay = new Form();
        overlay.FormBorderStyle = FormBorderStyle.None;
        overlay.ShowInTaskbar = false;
        overlay.BackColor = Color.Black;
        overlay.Opacity = 0;
        overlay.StartPosition = FormStartPosition.Manual;
        overlay.Bounds = tela;
        overlay.TopMost = false;
        overlay.Click += (s, e) => { if (aberta) Alternar(); };
        overlay.AllowDrop = true;
        overlay.DragEnter += (s, e) =>
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Move;
        };
        overlay.DragDrop += (s, e) =>
        {
            string[] arquivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (arquivos != null)
            {
                foreach (string arq in arquivos)
                {
                    try { Desinstalador.DevolverItemParaDesktop(arq); }
                    catch { }
                }
                DesktopGrid.AtualizarExplorerDesktop();
                gerenciador.AgendarEmpurrarIconesDesktop(380);
            }
            CarregarItens();
            AtualizarCamada();
        };
        overlay.Show();
        BringToFront();
    }

    private void FecharOverlay()
    {
        if (overlay != null)
        {
            try { overlay.Close(); overlay.Dispose(); } catch { }
            overlay = null;
        }
    }

    public void FecharImediato()
    {
        if (anim != null) { anim.Stop(); anim.Dispose(); anim = null; }
        aberta = false;
        progressoAbertura = 0.0;
        FecharOverlay();
        Bounds = new Rectangle(posicaoOriginal.X, posicaoOriginal.Y, LarguraFechada, AlturaFechada);
        AtualizarCamada();
    }

    public void Alternar()
    {
        if (anim != null && anim.Enabled) return;
        if (animEmpurrao != null) { animEmpurrao.Stop(); animEmpurrao.Dispose(); animEmpurrao = null; }

        animAbrindo = !aberta;

        if (animAbrindo)
        {
            CarregarItens();
            paginaAtual = 0;
            hoverBolha = false;
            MostrarOverlay();
            animDe = new Rectangle(posicaoOriginal.X, posicaoOriginal.Y, LarguraFechada, AlturaFechada);
            Rectangle tela = Screen.FromPoint(posicaoOriginal).WorkingArea;
            animPara = new Rectangle(
                tela.Left + (tela.Width - LarguraAberta) / 2,
                tela.Top + (tela.Height - AlturaAberta) / 2,
                LarguraAberta,
                AlturaAberta);
        }
        else
        {
            hoverItem = -1;
            hoverTitulo = false;
            dica.SetToolTip(this, null);
            animDe = Bounds;
            animPara = new Rectangle(posicaoOriginal.X, posicaoOriginal.Y, LarguraFechada, AlturaFechada);
        }

        relogio = Stopwatch.StartNew();
        anim = new System.Windows.Forms.Timer();
        anim.Interval = 10;
        anim.Tick += (s, e) =>
        {
            double dur = Math.Max(60, Config.VelocidadeAnim);
            double t = Math.Min(1.0, relogio.ElapsedMilliseconds / dur);
            double ease = 1.0 - Math.Pow(1.0 - t, 3.0);

            progressoAbertura = animAbrindo ? ease : (1.0 - ease);

            Bounds = new Rectangle(
                (int)Math.Round(animDe.X + (animPara.X - animDe.X) * ease),
                (int)Math.Round(animDe.Y + (animPara.Y - animDe.Y) * ease),
                (int)Math.Round(animDe.Width + (animPara.Width - animDe.Width) * ease),
                (int)Math.Round(animDe.Height + (animPara.Height - animDe.Height) * ease));

            if (overlay != null && !overlay.IsDisposed)
                overlay.Opacity = Math.Max(0.0, Math.Min(1.0, 0.48 * progressoAbertura));

            AtualizarCamada();

            if (t >= 1.0)
            {
                anim.Stop();
                anim.Dispose();
                anim = null;
                aberta = animAbrindo;
                progressoAbertura = aberta ? 1.0 : 0.0;

                if (aberta)
                {
                    Bounds = animPara;
                    Activate();
                    BringToFront();
                }
                else
                {
                    FecharOverlay();
                    Bounds = new Rectangle(posicaoOriginal.X, posicaoOriginal.Y, LarguraFechada, AlturaFechada);
                }
                AtualizarCamada();
            }
        };
        anim.Start();
    }

    private void Renomear(string textoDigitado)
    {
        string novo = (textoDigitado ?? "").Trim();
        foreach (char c in Path.GetInvalidFileNameChars()) novo = novo.Replace(c, '-');
        if (novo.Length == 0 || novo == nome) return;

        try
        {
            string nomeAntigo = nome;
            string destino = Path.Combine(Path.GetDirectoryName(pasta), novo);
            Directory.Move(pasta, destino);
            pasta = destino;
            nome = novo;
            SalvarPosicao(nomeAntigo);
            AtualizarCamada();
        }
        catch { }
    }

    public void AplicarConfig()
    {
        AtualizarCamada();
    }

    private void AbrirItem(string caminho)
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo(caminho);
            psi.UseShellExecute = true;
            Process.Start(psi);
        }
        catch { }
        if (aberta) Alternar();
    }

    public void AtualizarCamada()
    {
        if (!IsHandleCreated || IsDisposed || Width <= 0 || Height <= 0) return;

        using (Bitmap bmp = new Bitmap(Width, Height, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            DesenharCenaAndroidWin11(g);

            IntPtr screenDc = Win32.GetDC(IntPtr.Zero);
            IntPtr memDc = Win32.CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr hOldBitmap = IntPtr.Zero;
            try
            {
                hBitmap = bmp.GetHbitmap(Color.FromArgb(0));
                hOldBitmap = Win32.SelectObject(memDc, hBitmap);

                Win32.SIZE size = new Win32.SIZE(Width, Height);
                Win32.POINT pointSource = new Win32.POINT(0, 0);
                Win32.POINT topPos = new Win32.POINT(Left, Top);
                Win32.BLENDFUNCTION blend = new Win32.BLENDFUNCTION();
                blend.BlendOp = Win32.AC_SRC_OVER;
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = Win32.AC_SRC_ALPHA;

                Win32.UpdateLayeredWindow(Handle, screenDc, ref topPos, ref size, memDc, ref pointSource, 0, ref blend, Win32.ULW_ALPHA);
            }
            finally
            {
                if (hOldBitmap != IntPtr.Zero) Win32.SelectObject(memDc, hOldBitmap);
                if (hBitmap != IntPtr.Zero) Win32.DeleteObject(hBitmap);
                if (memDc != IntPtr.Zero) Win32.DeleteDC(memDc);
                if (screenDc != IntPtr.Zero) Win32.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }
    }

    private void DesenharCenaAndroidWin11(Graphics g)
    {
        float p = (float)Math.Max(0.0, Math.Min(1.0, progressoAbertura));
        bool escuro = TemaWin11.UsarEscuroBolha();

        if (p < 0.05f)
        {
            using (SolidBrush hit = new SolidBrush(Color.FromArgb(1, 0, 0, 0)))
                g.FillRectangle(hit, 0, 0, Width, Height);
        }

        RectangleF rFechado = new RectangleF((LarguraFechada - 62f) / 2f, 3f, 62f, 62f);
        RectangleF rAberto = new RectangleF(12f, 10f, Width - 24f, Height - 24f);

        RectangleF rCartao = new RectangleF(
            rFechado.X + (rAberto.X - rFechado.X) * p,
            rFechado.Y + (rAberto.Y - rFechado.Y) * p,
            rFechado.Width + (rAberto.Width - rFechado.Width) * p,
            rFechado.Height + (rAberto.Height - rFechado.Height) * p);
        float raio = 19.5f + (26f - 19.5f) * p;

        Graficos.DesenharSombra(g, rCartao, raio, p > 0.3f ? 5 : 3, 2.5f + 3f * p, p > 0.3f ? (escuro ? 58 : 38) : 40);

        int alphaFechado = hoverBolha ? 234 : 216;
        double tr = Math.Max(0.35, Math.Min(1.0, Config.Transparencia));
        int alphaAberto = Graficos.Byte255((int)Math.Round(tr * 246));
        int alphaAtual = Graficos.Byte255((int)Math.Round(alphaFechado + (alphaAberto - alphaFechado) * p));

        Color baseCor = TemaWin11.CorFundoBolhaEfetiva();
        int brilhoHover = (!aberta && hoverBolha) ? (escuro ? 14 : -6) : 0;
        Color topoCor = Graficos.Cor(alphaAtual,
            baseCor.R + (escuro ? 12 : 6) + brilhoHover,
            baseCor.G + (escuro ? 13 : 6) + brilhoHover,
            baseCor.B + (escuro ? 18 : 8) + brilhoHover);
        Color baixoCor = Graficos.Cor(alphaAtual,
            baseCor.R - (escuro ? 4 : 6) + brilhoHover,
            baseCor.G - (escuro ? 4 : 6) + brilhoHover,
            baseCor.B - (escuro ? 2 : 4) + brilhoHover);

        using (GraphicsPath caminhoCartao = Graficos.Squircle(rCartao, raio))
        {
            using (LinearGradientBrush grad = new LinearGradientBrush(
                new RectangleF(rCartao.X, rCartao.Y, Math.Max(1f, rCartao.Width), Math.Max(1f, rCartao.Height)),
                topoCor, baixoCor, 90f))
            {
                g.FillPath(grad, caminhoCartao);
            }

            Color corBorda = escuro
                ? Graficos.Cor(hoverBolha && p < 0.1f ? 92 : 52, 255, 255, 255)
                : Graficos.Cor(hoverBolha && p < 0.1f ? 80 : 48, 0, 0, 0);
            using (Pen borda = new Pen(corBorda, 1.15f))
                g.DrawPath(borda, caminhoCartao);
        }

        if (p < 0.45f)
        {
            float opacidadeFechada = Math.Max(0f, 1f - (p / 0.40f));
            DesenharPreviaFechada(g, rCartao, opacidadeFechada);
        }

        if (p > 0.25f)
        {
            float opacidadeAberta = Math.Min(1f, (p - 0.25f) / 0.75f);
            DesenharConteudoAberto(g, rCartao, opacidadeAberta, escuro);
        }
    }

    private void DesenharPreviaFechada(Graphics g, RectangleF rSquircle, float opacidade)
    {
        if (opacidade <= 0.01f) return;
        float opLim = Math.Max(0f, Math.Min(1f, opacidade));

        float pad = rSquircle.Width * 0.165f;
        float gap = rSquircle.Width * 0.09f;
        float tamSlot = (rSquircle.Width - pad * 2f - gap) / 2f;

        bool temMaisDeQuatro = itens.Count > 4;
        int limiteDireto = temMaisDeQuatro ? 3 : Math.Min(4, itens.Count);

        for (int i = 0; i < limiteDireto; i++)
        {
            int col = i % 2;
            int lin = i / 2;
            RectangleF slot = new RectangleF(
                rSquircle.X + pad + col * (tamSlot + gap),
                rSquircle.Y + pad + lin * (tamSlot + gap),
                tamSlot, tamSlot);
            DesenharBitmapComOpacidade(g, itens[i].Icone, slot, opLim, itens[i].EhPasta);
        }

        if (temMaisDeQuatro)
        {
            RectangleF slot4 = new RectangleF(
                rSquircle.X + pad + (tamSlot + gap),
                rSquircle.Y + pad + (tamSlot + gap),
                tamSlot, tamSlot);
            float subGap = 2f;
            float subTam = (slot4.Width - subGap) / 2f;
            for (int j = 0; j < 4 && (3 + j) < itens.Count; j++)
            {
                int sc = j % 2;
                int sl = j / 2;
                RectangleF sub = new RectangleF(
                    slot4.X + sc * (subTam + subGap),
                    slot4.Y + sl * (subTam + subGap),
                    subTam, subTam);
                DesenharBitmapComOpacidade(g, itens[3 + j].Icone, sub, opLim, itens[3 + j].EhPasta);
            }
        }

        RectangleF rTexto = new RectangleF(2f, rSquircle.Bottom + 3f, LarguraFechada - 4f, AlturaFechada - rSquircle.Bottom - 4f);
        Graficos.DesenharTextoCompleto(
            g,
            nome,
            "Segoe UI",
            FontStyle.Regular,
            9.0f,
            5.6f,
            rTexto,
            TemaWin11.CorTextoDesktopEfetiva(),
            (int)Math.Round(255 * opLim),
            true,
            (int)Math.Round(195 * opLim),
            false);
    }

    private void DesenharConteudoAberto(Graphics g, RectangleF rCartao, float opacidade, bool escuro)
    {
        if (opacidade <= 0.01f) return;
        float opLim = Math.Max(0f, Math.Min(1f, opacidade));
        Color corTxt = TemaWin11.CorTextoBolhaAbertaEfetiva();

        Rectangle rt = RetanguloTituloAberto();
        if (hoverTitulo && aberta)
        {
            Color cHovTit = escuro
                ? Graficos.Cor((int)Math.Round(26 * opLim), 255, 255, 255)
                : Graficos.Cor((int)Math.Round(18 * opLim), 0, 0, 0);
            using (GraphicsPath pilulaTit = Graficos.Squircle(rt, 12f))
            using (SolidBrush bHover = new SolidBrush(cHovTit))
                g.FillPath(bHover, pilulaTit);
        }

        Graficos.DesenharTextoCompleto(
            g,
            nome,
            "Segoe UI Semibold",
            FontStyle.Bold,
            13.75f,
            8.2f,
            rt,
            corTxt,
            (int)Math.Round(255 * opLim),
            false,
            0,
            true);

        Color corDiv = escuro
            ? Graficos.Cor((int)Math.Round(24 * opLim), 255, 255, 255)
            : Graficos.Cor((int)Math.Round(22 * opLim), 0, 0, 0);
        using (Pen pLinha = new Pen(corDiv, 1f))
            g.DrawLine(pLinha, rCartao.X + 24f, rt.Bottom + 3f, rCartao.Right - 24f, rt.Bottom + 3f);

        if (itens.Count == 0)
        {
            Graficos.DesenharTextoCompleto(
                g,
                "Arraste programas ou arquivos para ca",
                "Segoe UI",
                FontStyle.Regular,
                10.5f,
                8f,
                rCartao,
                corTxt,
                (int)Math.Round(145 * opLim),
                false,
                0,
                true);
            return;
        }

        int inicio = paginaAtual * ItensPorPagina;
        int fim = Math.Min(itens.Count, inicio + ItensPorPagina);
        int tamIco = Math.Max(32, Math.Min(68, Config.TamanhoIcone));

        for (int i = inicio; i < fim; i++)
        {
            Rectangle cel = RetanguloCelulaItem(i - inicio);

            if (aberta && hoverItem == i)
            {
                RectangleF rHover = new RectangleF(cel.X + 3, cel.Y + 2, cel.Width - 6, cel.Height - 4);
                Color cHover = escuro
                    ? Graficos.Cor((int)Math.Round(28 * opLim), 255, 255, 255)
                    : Graficos.Cor((int)Math.Round(18 * opLim), 0, 0, 0);
                using (GraphicsPath pHover = Graficos.Squircle(rHover, 14f))
                using (SolidBrush bHover = new SolidBrush(cHover))
                    g.FillPath(bHover, pHover);
            }

            RectangleF rIcone = new RectangleF(
                cel.X + (cel.Width - tamIco) / 2f,
                cel.Y + 6f + (56f - tamIco) / 2f,
                tamIco,
                tamIco);
            DesenharBitmapComOpacidade(g, itens[i].Icone, rIcone, opLim, itens[i].EhPasta);

            RectangleF rLbl = new RectangleF(cel.X + 3f, cel.Y + 66f, cel.Width - 6f, cel.Height - 69f);
            Graficos.DesenharTextoCompleto(
                g,
                itens[i].NomeExibicao,
                "Segoe UI",
                FontStyle.Regular,
                8.75f,
                5.6f,
                rLbl,
                corTxt,
                (int)Math.Round(244 * opLim),
                false,
                0,
                false);
        }

        int totalPag = TotalPaginas();
        if (totalPag > 1)
        {
            float yPontos = rCartao.Bottom - 20f;
            float largTotal = totalPag * 16f;
            float xAtual = rCartao.X + (rCartao.Width - largTotal) / 2f;

            for (int p = 0; p < totalPag; p++)
            {
                bool ativa = (p == paginaAtual);
                RectangleF rp = ativa
                    ? new RectangleF(xAtual, yPontos - 3.5f, 14f, 7f)
                    : new RectangleF(xAtual + 3.5f, yPontos - 3.5f, 7f, 7f);

                using (GraphicsPath pp = Graficos.Squircle(rp, 3.5f))
                using (SolidBrush bp = new SolidBrush(Graficos.CorAlpha(
                    (int)Math.Round((ativa ? 235 : 85) * opLim), corTxt)))
                {
                    g.FillPath(bp, pp);
                }
                xAtual += 16f;
            }
        }
    }

    private void DesenharBitmapComOpacidade(Graphics g, Bitmap bmp, RectangleF destino, float opacidade, bool ehPasta)
    {
        float opLim = Math.Max(0f, Math.Min(1f, opacidade));
        if (bmp == null)
        {
            using (GraphicsPath p = Graficos.Squircle(destino, destino.Width * 0.28f))
            using (SolidBrush b = new SolidBrush(ehPasta
                ? Graficos.Cor((int)Math.Round(220 * opLim), 255, 198, 92)
                : Graficos.Cor((int)Math.Round(180 * opLim), 120, 140, 180)))
            {
                g.FillPath(b, p);
            }
            return;
        }

        if (opLim >= 0.99f)
        {
            g.DrawImage(bmp, destino.X, destino.Y, destino.Width, destino.Height);
            return;
        }

        ColorMatrix cm = new ColorMatrix();
        cm.Matrix33 = opLim;
        using (ImageAttributes ia = new ImageAttributes())
        {
            ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            Rectangle destInt = new Rectangle(
                (int)Math.Round(destino.X),
                (int)Math.Round(destino.Y),
                Math.Max(1, (int)Math.Round(destino.Width)),
                Math.Max(1, (int)Math.Round(destino.Height)));
            g.DrawImage(bmp, destInt, 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
        }
    }
}

class ConfigForm : Form
{
    public ConfigForm(GerenciadorBolhas app)
    {
        Text = "Bolha - Configuracoes";
        Size = new Size(430, 565);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        TemaWin11.AplicarEmForm(this);
        bool esc = TemaWin11.UsarEscuroJanelas();
        try { Icon = Win32.CriarIconeBandeja(); } catch { }

        Label tit = new Label();
        tit.Text = "Personalizacao e Sistema";
        tit.Font = new Font("Segoe UI Semibold", 14.5f, FontStyle.Bold);
        tit.Location = new Point(20, 14);
        tit.Size = new Size(375, 28);
        Controls.Add(tit);

        PainelCartaoFluent cardTema = new PainelCartaoFluent();
        cardTema.Location = new Point(20, 50);
        cardTema.Size = new Size(374, 152);
        Controls.Add(cardTema);

        Label lblTema = new Label();
        lblTema.Text = "Tema visual (Windows 11 Fluent):";
        lblTema.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        lblTema.Location = new Point(14, 12);
        lblTema.Size = new Size(340, 20);
        cardTema.Controls.Add(lblTema);

        ComboBox cmbTema = new ComboBox();
        cmbTema.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTema.BackColor = TemaWin11.FundoInput(esc);
        cmbTema.ForeColor = TemaWin11.TextoPrimario(esc);
        cmbTema.Items.AddRange(new object[] {
            "Seguir tema do Windows 11 (Claro / Escuro)",
            "Modo Escuro (Acrilico escuro)",
            "Modo Claro (Acrilico claro)",
            "Cores personalizadas"
        });
        cmbTema.SelectedIndex = Config.ModoTema == "escuro" ? 1 : (Config.ModoTema == "claro" ? 2 : (Config.ModoTema == "personalizado" ? 3 : 0));
        cmbTema.Location = new Point(14, 36);
        cmbTema.Size = new Size(346, 28);
        cardTema.Controls.Add(cmbTema);

        BotaoFluent btnFundo = new BotaoFluent();
        btnFundo.Text = "Cor de fundo...";
        btnFundo.Location = new Point(14, 74);
        btnFundo.Size = new Size(168, 32);
        cardTema.Controls.Add(btnFundo);

        BotaoFluent btnTexto = new BotaoFluent();
        btnTexto.Text = "Cor do texto...";
        btnTexto.Location = new Point(192, 74);
        btnTexto.Size = new Size(168, 32);
        cardTema.Controls.Add(btnTexto);

        BotaoFluent btnPadrao = new BotaoFluent();
        btnPadrao.Text = "Restaurar padrao do sistema";
        btnPadrao.Location = new Point(14, 112);
        btnPadrao.Size = new Size(346, 28);
        cardTema.Controls.Add(btnPadrao);

        PainelCartaoFluent cardSliders = new PainelCartaoFluent();
        cardSliders.Location = new Point(20, 212);
        cardSliders.Size = new Size(374, 214);
        Controls.Add(cardSliders);

        int ys = 12;
        Func<string, Label> addLbl = (t) =>
        {
            Label l = new Label();
            l.Text = t;
            l.Location = new Point(14, ys);
            l.Size = new Size(346, 18);
            cardSliders.Controls.Add(l);
            ys += 20;
            return l;
        };

        addLbl("Opacidade / Acrilico da bolha aberta");
        TrackBar transp = new TrackBar();
        transp.Minimum = 40;
        transp.Maximum = 100;
        transp.TickStyle = TickStyle.None;
        transp.Value = Math.Max(40, Math.Min(100, (int)Math.Round(Config.Transparencia * 100)));
        transp.Location = new Point(14, ys);
        transp.Size = new Size(346, 32);
        transp.BackColor = TemaWin11.FundoCartao(esc);
        cardSliders.Controls.Add(transp);
        ys += 44;

        addLbl("Velocidade da animacao (ms)");
        TrackBar vel = new TrackBar();
        vel.Minimum = 80;
        vel.Maximum = 600;
        vel.TickStyle = TickStyle.None;
        vel.Value = Math.Max(80, Math.Min(600, Config.VelocidadeAnim));
        vel.Location = new Point(14, ys);
        vel.Size = new Size(346, 32);
        vel.BackColor = TemaWin11.FundoCartao(esc);
        cardSliders.Controls.Add(vel);
        ys += 44;

        addLbl("Tamanho dos icones dentro da bolha");
        TrackBar ico = new TrackBar();
        ico.Minimum = 36;
        ico.Maximum = 68;
        ico.TickStyle = TickStyle.None;
        ico.Value = Math.Max(36, Math.Min(68, Config.TamanhoIcone));
        ico.Location = new Point(14, ys);
        ico.Size = new Size(346, 32);
        ico.BackColor = TemaWin11.FundoCartao(esc);
        cardSliders.Controls.Add(ico);

        cmbTema.SelectedIndexChanged += (s, e) =>
        {
            int idx = cmbTema.SelectedIndex;
            Config.ModoTema = idx == 1 ? "escuro" : (idx == 2 ? "claro" : (idx == 3 ? "personalizado" : "sistema"));
            TemaWin11.AplicarEmForm(this);
            app.AplicarConfigTodas();
        };

        btnFundo.Click += (s, e) =>
        {
            using (ColorDialog d = new ColorDialog())
            {
                d.Color = Config.CorFundo;
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    Config.CorFundo = Graficos.Cor(255, d.Color.R, d.Color.G, d.Color.B);
                    Config.ModoTema = "personalizado";
                    cmbTema.SelectedIndex = 3;
                    app.AplicarConfigTodas();
                }
            }
        };

        btnTexto.Click += (s, e) =>
        {
            using (ColorDialog d = new ColorDialog())
            {
                d.Color = Config.CorTexto;
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    Config.CorTexto = Graficos.Cor(255, d.Color.R, d.Color.G, d.Color.B);
                    Config.ModoTema = "personalizado";
                    cmbTema.SelectedIndex = 3;
                    app.AplicarConfigTodas();
                }
            }
        };

        btnPadrao.Click += (s, e) =>
        {
            Config.RestaurarPadrao();
            cmbTema.SelectedIndex = 0;
            transp.Value = (int)Math.Round(Config.Transparencia * 100);
            vel.Value = Config.VelocidadeAnim;
            ico.Value = Config.TamanhoIcone;
            Config.Salvar();
            app.AplicarConfigTodas();
        };

        transp.ValueChanged += (s, e) => { Config.Transparencia = transp.Value / 100.0; app.AplicarConfigTodas(); };
        vel.ValueChanged += (s, e) => Config.VelocidadeAnim = vel.Value;
        ico.ValueChanged += (s, e) => { Config.TamanhoIcone = ico.Value; app.AplicarConfigTodas(); };

        BotaoFluent btnDesinstalar = new BotaoFluent();
        btnDesinstalar.Perigo = true;
        btnDesinstalar.Text = "Desinstalar Bolha...";
        btnDesinstalar.Location = new Point(20, 442);
        btnDesinstalar.Size = new Size(180, 36);
        btnDesinstalar.Click += (s, e) =>
        {
            Config.Salvar();
            Desinstalador.ExecutarComConfirmacao(app);
        };
        Controls.Add(btnDesinstalar);

        BotaoFluent btnSalvar = new BotaoFluent();
        btnSalvar.Primario = true;
        btnSalvar.Text = "Salvar e fechar";
        btnSalvar.Location = new Point(214, 442);
        btnSalvar.Size = new Size(180, 36);
        btnSalvar.Click += (s, e) => { Config.Salvar(); Close(); };
        Controls.Add(btnSalvar);

        FormClosed += (s, e) => Config.Salvar();
    }
}

class ItemDesktop
{
    public string Caminho;
    public bool Pasta;
    public override string ToString()
    {
        return (Pasta ? "[Pasta]  " : "") + (Pasta ? Path.GetFileName(Caminho) : Path.GetFileNameWithoutExtension(Caminho));
    }
}

// Assistente de Primeira Execucao / Criacao de Bolhas + Auto Sorter (move atalhos do Desktop p/ dentro da bolha)
class SetupForm : Form
{
    private string baseDir;
    private TextBox nomeBolha;
    private CheckedListBox programas;
    private Label status;
    private bool bolhaCriadaNestaSessao = false;
    private List<string> pendentesPublicos = new List<string>();

    public SetupForm(string baseDir)
    {
        this.baseDir = baseDir;
        PastaForm.LimparPosicoesOrfas(baseDir);

        Text = "Bolha - Criar e organizar bolhas";
        Size = new Size(545, 625);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        TemaWin11.AplicarEmForm(this);
        bool esc = TemaWin11.UsarEscuroJanelas();
        try { Icon = Win32.CriarIconeBandeja(); } catch { }

        Label titulo = new Label();
        titulo.Text = "Organize sua Area de Trabalho";
        titulo.Font = new Font("Segoe UI Semibold", 16f, FontStyle.Bold);
        titulo.Location = new Point(22, 14);
        titulo.Size = new Size(490, 30);
        Controls.Add(titulo);

        Label sub = new Label();
        sub.Text = "Escolha os itens para guardar numa bolha (eles saem da Area de Trabalho e voltam quando voce tirar) ou use o Auto Sorter.";
        sub.ForeColor = TemaWin11.TextoSecundario(esc);
        sub.Location = new Point(22, 46);
        sub.Size = new Size(490, 38);
        Controls.Add(sub);

        PainelCartaoFluent card = new PainelCartaoFluent();
        card.Location = new Point(22, 90);
        card.Size = new Size(486, 422);
        Controls.Add(card);

        Label rotuloNome = new Label();
        rotuloNome.Text = "Nome da bolha:";
        rotuloNome.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        rotuloNome.Location = new Point(16, 12);
        rotuloNome.Size = new Size(450, 20);
        card.Controls.Add(rotuloNome);

        nomeBolha = new TextBox();
        nomeBolha.Text = "Minha bolha";
        nomeBolha.Font = new Font("Segoe UI", 11f);
        nomeBolha.BackColor = TemaWin11.FundoInput(esc);
        nomeBolha.ForeColor = TemaWin11.TextoPrimario(esc);
        nomeBolha.BorderStyle = BorderStyle.FixedSingle;
        nomeBolha.Location = new Point(16, 35);
        nomeBolha.Size = new Size(454, 28);
        card.Controls.Add(nomeBolha);

        Label rotuloProg = new Label();
        rotuloProg.Text = "Itens da sua Area de Trabalho (marque os que vao entrar nesta bolha):";
        rotuloProg.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        rotuloProg.Location = new Point(16, 74);
        rotuloProg.Size = new Size(454, 20);
        card.Controls.Add(rotuloProg);

        programas = new CheckedListBox();
        programas.Location = new Point(16, 98);
        programas.Size = new Size(454, 256);
        programas.CheckOnClick = true;
        programas.HorizontalScrollbar = true;
        programas.BorderStyle = BorderStyle.FixedSingle;
        programas.BackColor = TemaWin11.FundoInput(esc);
        programas.ForeColor = TemaWin11.TextoPrimario(esc);
        programas.Font = new Font("Segoe UI", 9.5f);

        CarregarListaDesktop();
        card.Controls.Add(programas);

        programas.ItemCheck += (s, e) => BeginInvoke(new Action(SugerirNome));

        BotaoFluent btnAuto = new BotaoFluent();
        btnAuto.Text = "✦  Organizar tudo automaticamente (Auto Sorter)";
        btnAuto.Location = new Point(16, 366);
        btnAuto.Size = new Size(454, 38);
        btnAuto.Click += (s, e) => AutoSorter();
        card.Controls.Add(btnAuto);

        status = new Label();
        status.ForeColor = TemaWin11.DestaqueClaro(esc);
        status.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
        status.Location = new Point(24, 518);
        status.Size = new Size(484, 22);
        Controls.Add(status);

        BotaoFluent btnOutra = new BotaoFluent();
        btnOutra.Text = "Criar e fazer outra bolha";
        btnOutra.Location = new Point(22, 544);
        btnOutra.Size = new Size(234, 38);
        btnOutra.Click += (s, e) =>
        {
            if (CriarBolha(true))
            {
                nomeBolha.Text = "";
                status.Text = "Bolha criada! Monte a proxima ou clique em Concluir e abrir.";
            }
        };
        Controls.Add(btnOutra);

        BotaoFluent btnConcluir = new BotaoFluent();
        btnConcluir.Primario = true;
        btnConcluir.Text = "Concluir e abrir";
        btnConcluir.Location = new Point(274, 544);
        btnConcluir.Size = new Size(234, 38);
        btnConcluir.Click += (s, e) =>
        {
            bool digitouNomeNovo = !bolhaCriadaNestaSessao &&
                nomeBolha.Text.Trim().Length > 0 &&
                !nomeBolha.Text.Trim().Equals("Minha bolha", StringComparison.OrdinalIgnoreCase);

            if (programas.CheckedItems.Count > 0 || digitouNomeNovo || (!bolhaCriadaNestaSessao && Directory.GetDirectories(baseDir).Length == 0))
            {
                if (nomeBolha.Text.Trim().Length > 0)
                {
                    if (!CriarBolha(Directory.GetDirectories(baseDir).Length == 0)) return;
                }
            }
            if (Directory.GetDirectories(baseDir).Length == 0)
            {
                status.Text = "Marque itens para sua bolha ou use o Auto Sorter acima.";
                return;
            }
            RemovedorDesktop.FinalizarRemocaoDesktop(pendentesPublicos);
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(btnConcluir);

        FormClosed += (s, e) =>
        {
            if (pendentesPublicos.Count > 0)
                RemovedorDesktop.FinalizarRemocaoDesktop(pendentesPublicos);
        };

        Shown += (s, e) => { Activate(); BringToFront(); };
    }

    private void CarregarListaDesktop()
    {
        programas.Items.Clear();
        HashSet<string> vistos = new HashSet<string>();
        foreach (string desktop in new string[] {
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory) })
        {
            if (string.IsNullOrEmpty(desktop) || !Directory.Exists(desktop)) continue;
            foreach (string arq in Directory.GetFiles(desktop))
            {
                string nomeArq = Path.GetFileName(arq);
                if (nomeArq.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
                if (nomeArq.Equals("Bolha.lnk", StringComparison.OrdinalIgnoreCase)) continue;
                if (nomeArq.Equals("Bolha.exe", StringComparison.OrdinalIgnoreCase)) continue;
                if (nomeArq.StartsWith("~$")) continue;
                if (vistos.Add(nomeArq.ToLower()))
                    programas.Items.Add(new ItemDesktop { Caminho = arq, Pasta = false });
            }
            foreach (string dir in Directory.GetDirectories(desktop))
            {
                string nomeDir = Path.GetFileName(dir);
                if (nomeDir.Equals("Bolha", StringComparison.OrdinalIgnoreCase)) continue;
                if (vistos.Add(nomeDir.ToLower()))
                    programas.Items.Add(new ItemDesktop { Caminho = dir, Pasta = true });
            }
        }
    }

    private string Categoria(string nome)
    {
        string n = nome.ToLower();
        string[][] regras = new string[][] {
            new string[] { "Emuladores", "duckstation","desmume","ppsspp","pcsx2","rpcs3","dolphin","mgba","melonds","azahar","vita3k","xenia","shadps4","zsnes","emulador" },
            new string[] { "Jogos", "steam","epic","gog","game","jogo","skyrim","witcher","fantasy","gta","grand theft","kingdom hearts","clone hero","quiver","heaven","path of titans","alderon","rethawed","nfs","need for speed","gh3","guitar","heavy rain","minecraft","fortnite","valorant","league" },
            new string[] { "Empresa", "escala","empresa","planilha","atestado","documento","contrato","nota","viva","super goias","estoque","caixa","padaria" },
            new string[] { "Ferramentas", "anydesk","vlc","bambu","vortex","attack shark","webos","dev manager","blender","obs","discord","chrome","edge","firefox","notepad","code","visual studio","7-zip","winrar","acrobat","office","word","excel" },
            new string[] { "Impressao", "impressao","imprimir","arquivos para imp" },
            new string[] { "Backups", "backup","bkp","save" },
        };
        foreach (string[] regra in regras)
            for (int i = 1; i < regra.Length; i++)
                if (n.Contains(regra[i])) return regra[0];
        return "Outros";
    }

    private void SugerirNome()
    {
        Dictionary<string, int> contagem = new Dictionary<string, int>();
        foreach (object item in programas.CheckedItems)
        {
            ItemDesktop it = (ItemDesktop)item;
            string chave = it.Pasta ? Path.GetFileName(it.Caminho) : Path.GetFileNameWithoutExtension(it.Caminho);
            string cat = Categoria(chave);
            contagem[cat] = contagem.ContainsKey(cat) ? contagem[cat] + 1 : 1;
        }
        string melhor = null;
        int maior = 0;
        foreach (KeyValuePair<string, int> par in contagem)
            if (par.Value > maior) { maior = par.Value; melhor = par.Key; }
        if (melhor != null && melhor != "Outros") nomeBolha.Text = melhor;
    }

    private void AutoSorter()
    {
        if (programas.Items.Count == 0)
        {
            status.Text = "Nenhum item restante na Area de Trabalho.";
            return;
        }
        Dictionary<string, List<ItemDesktop>> grupos = new Dictionary<string, List<ItemDesktop>>();
        foreach (object item in programas.Items)
        {
            ItemDesktop it = (ItemDesktop)item;
            string chave = it.Pasta ? Path.GetFileName(it.Caminho) : Path.GetFileNameWithoutExtension(it.Caminho);
            string cat = Categoria(chave);
            if (!grupos.ContainsKey(cat)) grupos[cat] = new List<ItemDesktop>();
            grupos[cat].Add(it);
        }
        int criadas = 0;
        foreach (KeyValuePair<string, List<ItemDesktop>> grupo in grupos)
        {
            string destino = Path.Combine(baseDir, grupo.Key);
            Directory.CreateDirectory(destino);
            foreach (ItemDesktop it in grupo.Value)
            {
                try { RemovedorDesktop.MoverItemParaBolha(it.Caminho, destino, pendentesPublicos); }
                catch { }
            }
            criadas++;
        }
        RemovedorDesktop.FinalizarRemocaoDesktop(pendentesPublicos);
        programas.Items.Clear();
        bolhaCriadaNestaSessao = true;
        nomeBolha.Text = "";
        status.Text = criadas + " bolhas criadas e Area de Trabalho limpa! Clique em Concluir e abrir.";
    }

    private bool CriarBolha(bool exigirItensSePrimeira)
    {
        string nome = nomeBolha.Text.Trim();
        if (nome.Length == 0) { status.Text = "Digite um nome para a bolha."; return false; }
        if (exigirItensSePrimeira && programas.CheckedItems.Count == 0)
        {
            status.Text = "Marque os programas desta bolha ou clique no Auto Sorter.";
            return false;
        }
        foreach (char c in Path.GetInvalidFileNameChars()) nome = nome.Replace(c, '-');
        string destino = Path.Combine(baseDir, nome);
        Directory.CreateDirectory(destino);

        List<ItemDesktop> selecionados = new List<ItemDesktop>();
        foreach (object item in programas.CheckedItems)
            selecionados.Add((ItemDesktop)item);

        foreach (ItemDesktop it in selecionados)
        {
            try
            {
                if (RemovedorDesktop.MoverItemParaBolha(it.Caminho, destino, pendentesPublicos))
                    programas.Items.Remove(it);
            }
            catch { }
        }
        DesktopGrid.AtualizarExplorerDesktop();
        bolhaCriadaNestaSessao = true;
        return true;
    }
}

class GerenciadorBolhas : ApplicationContext
{
    private List<PastaForm> bolhas = new List<PastaForm>();
    private NotifyIcon bandeja;
    private Icon iconeBandeja;
    private ToolStripMenuItem itemVisibilidade;
    private bool bolhasVisiveis = true;
    private string baseDir;
    private UserPreferenceChangedEventHandler handlerTemaSistema;
    private System.Windows.Forms.Timer timerEmpurrarIcones;

    public GerenciadorBolhas(string baseDir)
    {
        this.baseDir = baseDir;
        MontarBandeja();
        SincronizarBolhas();

        handlerTemaSistema = (s, e) => AplicarConfigTodas();
        SystemEvents.UserPreferenceChanged += handlerTemaSistema;
    }

    private void MontarBandeja()
    {
        iconeBandeja = Win32.CriarIconeBandeja();
        bandeja = new NotifyIcon();
        bandeja.Icon = iconeBandeja;
        bandeja.Text = "Bolha";
        bandeja.Visible = true;

        ContextMenuStrip menu = TemaWin11.CriarMenuFluent();
        itemVisibilidade = new ToolStripMenuItem("Ocultar bolhas", null, (s, e) => AlternarVisibilidade());
        menu.Items.Add(itemVisibilidade);
        menu.Items.Add("Nova bolha / Auto Sorter...", null, (s, e) => CriarNovaBolhaInterativa());
        menu.Items.Add("Configuracoes...", null, (s, e) =>
        {
            using (ConfigForm cf = new ConfigForm(this))
                cf.ShowDialog();
        });
        menu.Items.Add("Abrir pasta de dados", null, (s, e) =>
        {
            try { Process.Start("explorer.exe", "\"" + baseDir + "\""); } catch { }
        });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Desinstalar Bolha...", null, (s, e) => Desinstalador.ExecutarComConfirmacao(this));
        menu.Items.Add("Sair", null, (s, e) => SairLimpo());

        bandeja.ContextMenuStrip = menu;
        bandeja.MouseClick += (s, e) =>
        {
            if (e.Button == MouseButtons.Left && !bolhasVisiveis)
                AlternarVisibilidade();
        };
        bandeja.DoubleClick += (s, e) => AlternarVisibilidade();
    }

    private List<Point> PosicoesOcupadasExceto(PastaForm ignorar)
    {
        List<Point> lista = new List<Point>();
        foreach (PastaForm b in bolhas)
        {
            if (b.IsDisposed || b == ignorar) continue;
            lista.Add(b.PosicaoOriginal);
        }
        return lista;
    }

    public void SincronizarBolhas()
    {
        if (!Directory.Exists(baseDir)) Directory.CreateDirectory(baseDir);
        PastaForm.LimparPosicoesOrfas(baseDir);

        string[] pastas = Directory.GetDirectories(baseDir);
        Array.Sort(pastas, StringComparer.CurrentCultureIgnoreCase);

        foreach (string pasta in pastas)
        {
            bool jaAberta = false;
            foreach (PastaForm b in bolhas)
            {
                if (!b.IsDisposed && string.Equals(Path.GetFullPath(b.CaminhoPasta), Path.GetFullPath(pasta), StringComparison.OrdinalIgnoreCase))
                {
                    jaAberta = true;
                    break;
                }
            }
            if (jaAberta) continue;

            string nomePasta = Path.GetFileName(pasta);
            List<Point> ocupadas = PosicoesOcupadasExceto(null);
            Point posSalva;
            Point posInicial;
            bool gravar;

            if (PastaForm.TemPosicaoSalva(nomePasta, out posSalva))
            {
                Point ajustada = DesktopGrid.AjustarNaGrade(posSalva);
                bool colide = false;
                foreach (Point op in ocupadas)
                    if (DesktopGrid.PosicoesColidem(ajustada, op)) { colide = true; break; }

                if (colide)
                {
                    posInicial = DesktopGrid.CelulaVizinhaLivreParaEmpurrar(ajustada, ajustada, ocupadas);
                    gravar = true;
                }
                else
                {
                    posInicial = ajustada;
                    gravar = (posInicial != posSalva);
                }
            }
            else
            {
                // Item 1: Nova bolha nasce sempre do lado direito da Area de Trabalho
                posInicial = DesktopGrid.ProximaPosicaoLivreDireita(ocupadas);
                gravar = true;
            }

            PastaForm form = new PastaForm(this, pasta, posInicial, gravar);
            bolhas.Add(form);
            if (bolhasVisiveis)
            {
                form.Show();
                form.AtualizarCamada();
            }
        }

        EmpurrarIconesDesktopAgora();
        AgendarEmpurrarIconesDesktop(450);
    }

    // Item 3: Empurra qualquer bolha que tenha ficado sob a bolha movida (com cascata se necessario)
    public void ResolverColisoesAposMover(PastaForm movida, Point posAntesDaMovida)
    {
        if (movida == null || movida.IsDisposed) return;

        Queue<KeyValuePair<PastaForm, Point>> fila = new Queue<KeyValuePair<PastaForm, Point>>();
        fila.Enqueue(new KeyValuePair<PastaForm, Point>(movida, posAntesDaMovida));

        int seguranca = 0;
        while (fila.Count > 0 && seguranca < 50)
        {
            seguranca++;
            KeyValuePair<PastaForm, Point> atual = fila.Dequeue();
            PastaForm agressora = atual.Key;
            Point origemMov = atual.Value;

            foreach (PastaForm outra in bolhas)
            {
                if (outra.IsDisposed || outra == agressora) continue;
                if (DesktopGrid.PosicoesColidem(agressora.PosicaoOriginal, outra.PosicaoOriginal))
                {
                    Point antOutra = outra.PosicaoOriginal;
                    List<Point> ocupadas = PosicoesOcupadasExceto(outra);
                    Point novoPonto = DesktopGrid.CelulaVizinhaLivreParaEmpurrar(agressora.PosicaoOriginal, origemMov, ocupadas);
                    outra.EmpurrarPara(novoPonto, true);
                    fila.Enqueue(new KeyValuePair<PastaForm, Point>(outra, antOutra));
                }
            }
        }
    }

    // Item 2: Empurra icones da Area de Trabalho que estejam embaixo de qualquer bolha visivel
    public void EmpurrarIconesDesktopAgora()
    {
        if (!bolhasVisiveis) return;
        List<Rectangle> rects = new List<Rectangle>();
        foreach (PastaForm b in bolhas)
        {
            if (!b.IsDisposed)
                rects.Add(b.RetanguloFechado);
        }
        if (rects.Count > 0)
            DesktopGrid.EmpurrarIconesDesktopSobBolhas(rects);
    }

    public void AgendarEmpurrarIconesDesktop(int atrasoMs)
    {
        if (timerEmpurrarIcones != null)
        {
            timerEmpurrarIcones.Stop();
            timerEmpurrarIcones.Dispose();
        }
        timerEmpurrarIcones = new System.Windows.Forms.Timer();
        timerEmpurrarIcones.Interval = Math.Max(50, atrasoMs);
        timerEmpurrarIcones.Tick += (s, e) =>
        {
            timerEmpurrarIcones.Stop();
            timerEmpurrarIcones.Dispose();
            timerEmpurrarIcones = null;
            EmpurrarIconesDesktopAgora();
        };
        timerEmpurrarIcones.Start();
    }

    public void RecarregarItensTodas()
    {
        foreach (PastaForm b in bolhas)
        {
            if (!b.IsDisposed) { b.CarregarItens(); b.AtualizarCamada(); }
        }
    }

    public void CriarNovaBolhaInterativa()
    {
        using (SetupForm setup = new SetupForm(baseDir))
        {
            if (setup.ShowDialog() == DialogResult.OK)
            {
                Config.PrimeiraConfigConcluida = true;
                Config.Salvar();
                if (!bolhasVisiveis) AlternarVisibilidade();
                SincronizarBolhas();
                RecarregarItensTodas();
            }
        }
    }

    public void AlternarVisibilidade()
    {
        bolhasVisiveis = !bolhasVisiveis;
        itemVisibilidade.Text = bolhasVisiveis ? "Ocultar bolhas" : "Mostrar bolhas";
        foreach (PastaForm b in bolhas)
        {
            if (b.IsDisposed) continue;
            if (!bolhasVisiveis)
            {
                b.FecharImediato();
                b.Hide();
            }
            else
            {
                b.Show();
                b.AtualizarCamada();
            }
        }
        if (bolhasVisiveis) EmpurrarIconesDesktopAgora();
    }

    public void AplicarConfigTodas()
    {
        foreach (PastaForm b in bolhas)
            if (!b.IsDisposed) b.AplicarConfig();
    }

    public void RemoverDaLista(PastaForm b)
    {
        bolhas.Remove(b);
    }

    public void EncerrarParaDesinstalacao()
    {
        if (timerEmpurrarIcones != null)
        {
            timerEmpurrarIcones.Stop();
            timerEmpurrarIcones.Dispose();
            timerEmpurrarIcones = null;
        }
        if (handlerTemaSistema != null)
        {
            try { SystemEvents.UserPreferenceChanged -= handlerTemaSistema; } catch { }
            handlerTemaSistema = null;
        }
        if (bandeja != null)
        {
            bandeja.Visible = false;
            bandeja.Dispose();
            bandeja = null;
        }
        if (iconeBandeja != null)
        {
            iconeBandeja.Dispose();
            iconeBandeja = null;
        }
        foreach (PastaForm b in new List<PastaForm>(bolhas))
        {
            try { if (!b.IsDisposed) b.Close(); } catch { }
        }
        bolhas.Clear();
    }

    public void SairLimpo()
    {
        EncerrarParaDesinstalacao();
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) EncerrarParaDesinstalacao();
        base.Dispose(disposing);
    }
}

static class Program
{
    private static Mutex instanciaUnica;

    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException += (s2, e) =>
        {
            GravarErro(e.Exception);
            MessageBox.Show(e.Exception.Message, "Bolha - erro");
        };

        try
        {
            string arqLimpezaPub;
            if (TemArgComValor(args, "--limpar-publicos", out arqLimpezaPub))
            {
                RemovedorDesktop.ExecutarLimpezaPublicosElevado(arqLimpezaPub);
                return;
            }

            bool flagInstalar = TemArg(args, "--instalar") || TemArg(args, "/instalar");
            bool flagDesinstalar = TemArg(args, "--desinstalar") || TemArg(args, "/desinstalar");
            bool flagPortatil = TemArg(args, "--portatil") || TemArg(args, "/portatil");
            bool flagAssistente = TemArg(args, "--assistente") || TemArg(args, "/assistente");

            Config.Carregar();

            if (flagDesinstalar)
            {
                Desinstalador.ExecutarComConfirmacao(null);
                return;
            }

            if (flagInstalar || (!Config.Instalado && !flagPortatil))
            {
                using (InstaladorForm inst = new InstaladorForm())
                {
                    DialogResult dr = inst.ShowDialog();
                    if (!inst.ModoPortatilEscolhido || dr != DialogResult.Retry)
                        return;
                }
            }

            RodarApp(flagAssistente);
        }
        catch (Exception ex)
        {
            GravarErro(ex);
            MessageBox.Show(ex.Message, "Bolha - erro");
        }
        finally
        {
            if (instanciaUnica != null)
            {
                try { instanciaUnica.ReleaseMutex(); } catch { }
                instanciaUnica.Dispose();
            }
        }
    }

    static bool TemArg(string[] args, string alvo)
    {
        if (args == null) return false;
        foreach (string a in args)
            if (string.Equals(a, alvo, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    static bool TemArgComValor(string[] args, string chave, out string valor)
    {
        valor = null;
        if (args == null) return false;
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], chave, StringComparison.OrdinalIgnoreCase))
            {
                valor = args[i + 1];
                return true;
            }
        }
        return false;
    }

    static void GravarErro(Exception ex)
    {
        try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erro.txt"), ex.ToString()); }
        catch { }
    }

    static bool ExistemBolhasComConteudo(string baseDir)
    {
        if (!Directory.Exists(baseDir)) return false;
        string[] subpastas = Directory.GetDirectories(baseDir);
        if (subpastas.Length == 0) return false;
        if (Config.PrimeiraConfigConcluida) return true;

        foreach (string sub in subpastas)
        {
            foreach (string ent in Directory.GetFileSystemEntries(sub))
            {
                if (!Path.GetFileName(ent).Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
        }
        return false;
    }

    static void RodarApp(bool forcarAssistente)
    {
        bool novaInstancia;
        instanciaUnica = new Mutex(true, "Local\\BolhaDesktopAppMutex", out novaInstancia);
        if (!novaInstancia)
        {
            if (!forcarAssistente) return;
        }

        string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pastas");
        if (!Directory.Exists(baseDir)) Directory.CreateDirectory(baseDir);

        if (forcarAssistente || !ExistemBolhasComConteudo(baseDir))
        {
            using (SetupForm setup = new SetupForm(baseDir))
            {
                if (setup.ShowDialog() != DialogResult.OK && Directory.GetDirectories(baseDir).Length == 0)
                    return;
            }
            Config.PrimeiraConfigConcluida = true;
            Config.Salvar();
        }

        Application.Run(new GerenciadorBolhas(baseDir));
    }
}
