using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

// Bolha - pastas que estouram na tela
// Icone flutuante arrastavel como icone da area de trabalho.
// Clique abre/fecha; arrastar move e salva a posicao.
// Mesma transparencia aberta ou fechada.

static class Config
{
    public static double Transparencia = 0.92;
    public static Color CorFundo = Color.FromArgb(30,30,30);
    public static Color CorTexto = Color.White;
    public static int VelocidadeAnim = 260;
    public static int TamanhoIcone = 56;
    static string arquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.txt");
    public static void Carregar()
    {
        try { if (File.Exists(arquivo)) foreach (string l in File.ReadAllLines(arquivo)) {
            string[] p = l.Split('='); if (p.Length!=2) continue;
            if (p[0]=="transparencia") Transparencia = double.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture);
            if (p[0]=="corFundo") CorFundo = Color.FromArgb(int.Parse(p[1]));
            if (p[0]=="corTexto") CorTexto = Color.FromArgb(int.Parse(p[1]));
            if (p[0]=="velocidade") VelocidadeAnim = int.Parse(p[1]);
            if (p[0]=="icone") TamanhoIcone = int.Parse(p[1]);
        } } catch { }
    }
    public static void Salvar()
    {
        try { File.WriteAllLines(arquivo, new string[] {
            "transparencia=" + Transparencia.ToString(System.Globalization.CultureInfo.InvariantCulture),
            "corFundo=" + CorFundo.ToArgb(), "corTexto=" + CorTexto.ToArgb(),
            "velocidade=" + VelocidadeAnim, "icone=" + TamanhoIcone }); } catch { }
    }
}

class PastaForm : Form
{
    private string pasta;
    private string nome;
    private bool aberta = false;
    private FlowLayoutPanel grade;
    private Label titulo;
    private TextBox editor;
    private const int LarguraFechada = 92;
    private const int AlturaFechada = 104;
    private Point mouseDownPos;
    private Point formDownPos;
    private bool arrastou = false;
    private Point posicaoOriginal;
    private static string arquivoPosicoes = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "posicoes.txt");

    public PastaForm(string caminho, int x, int y)
    {
        pasta = caminho;
        nome = Path.GetFileName(caminho);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        BackColor = Color.FromArgb(1, 2, 3);
        TransparencyKey = Color.FromArgb(1, 2, 3);
        Opacity = 1;
        StartPosition = FormStartPosition.Manual;
        Location = LerPosicao(nome, x, y);
        posicaoOriginal = Location;
        Size = new Size(LarguraFechada, AlturaFechada);
        DoubleBuffered = true;

        titulo = new Label();
        titulo.Text = nome;
        titulo.ForeColor = Config.CorTexto;
        titulo.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        titulo.TextAlign = ContentAlignment.MiddleCenter;
        titulo.BackColor = Color.Transparent;
        editor = new TextBox();
        editor.Text = nome;
        editor.ForeColor = Config.CorTexto;
        editor.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        editor.TextAlign = HorizontalAlignment.Center;
        editor.BorderStyle = BorderStyle.None;
        editor.Dock = DockStyle.Top;
        editor.Height = 28;
        editor.Visible = false;
        editor.KeyDown += (s2, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Renomear(); }
            if (e.KeyCode == Keys.Escape) { editor.Text = nome; }
        };
        editor.Leave += (s2, e) => { if (aberta && editor.Text != nome) Renomear(); };
        Controls.Add(editor);
        titulo.Dock = DockStyle.Bottom;
        titulo.Height = 28;
        titulo.BackColor = Color.Transparent;
        titulo.Cursor = Cursors.Hand;
        Controls.Add(titulo);

        grade = new FlowLayoutPanel();
        grade.Dock = DockStyle.Fill;
        grade.AutoScroll = true;
        grade.Visible = false;
        grade.Padding = new Padding(16, 20, 16, 16);
        grade.BackColor = Color.Transparent;
        Controls.Add(grade);
        grade.BringToFront();
        titulo.BringToFront();

        // Arrastar como icone: segurar e mover; clique sem mover abre/fecha
        MouseEventHandler down = (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownPos = Cursor.Position;
                formDownPos = Location;
                arrastou = false;
            }
        };
        MouseEventHandler move = (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                int dx = Cursor.Position.X - mouseDownPos.X;
                int dy = Cursor.Position.Y - mouseDownPos.Y;
                if (Math.Abs(dx) > 4 || Math.Abs(dy) > 4)
                {
                    arrastou = true;
                    Location = new Point(formDownPos.X + dx, formDownPos.Y + dy);
                }
            }
        };
        MouseEventHandler up = (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                if (arrastou && !aberta) { SnapGrade(); posicaoOriginal = Location; SalvarPosicao(); }
                else if (!arrastou) Alternar();
            }
        };
        titulo.MouseDown += down; titulo.MouseMove += move; titulo.MouseUp += up;
        MouseDown += down; MouseMove += move; MouseUp += up;

        AllowDrop = true;
        Timer hoverTimer = new Timer();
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
            foreach (string arq in arquivos)
            {
                try
                {
                    string destino = Path.Combine(pasta, Path.GetFileName(arq));
                    if (!string.Equals(Path.GetFullPath(arq), Path.GetFullPath(destino), StringComparison.OrdinalIgnoreCase))
                    {
                        if (File.Exists(destino)) File.Delete(destino);
                        File.Move(arq, destino);
                    }
                } catch { }
            }
            if (aberta) CarregarGrade();
            Invalidate();
        };
        var menuPasta = new ContextMenuStrip();
        menuPasta.Items.Add("Abrir", null, (s2, e) => { if (!aberta) Alternar(); });
        menuPasta.Items.Add("Configuracoes...", null, (s2, e) => new ConfigForm(this).ShowDialog());
        menuPasta.Items.Add("Nova bolha...", null, (s2, e) =>
        {
            string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pastas");
            if (new SetupForm(baseDir).ShowDialog() == DialogResult.OK)
                MessageBox.Show("Bolha criada! Reinicie o Bolha para ela aparecer.", "Bolha");
        });
        menuPasta.Items.Add("Abrir no Explorer", null, (s2, e) => { try { Process.Start("explorer.exe", pasta); } catch { } });
        ContextMenuStrip = menuPasta;
        titulo.ContextMenuStrip = menuPasta;
        Deactivate += (s, e) => { if (aberta && (anim == null || !anim.Enabled)) Alternar(); };
        Paint += Desenhar;
    }

    private Point LerPosicao(string n, int x, int y)
    {
        try
        {
            if (File.Exists(arquivoPosicoes))
                foreach (string linha in File.ReadAllLines(arquivoPosicoes))
                {
                    string[] p = linha.Split(';');
                    if (p.Length == 3 && p[0] == n)
                        return new Point(int.Parse(p[1]), int.Parse(p[2]));
                }
        }
        catch { }
        return new Point(x, y);
    }

    private void SnapGrade()
    {
        // Grade aproximada dos icones da area de trabalho do Windows
        const int gradeX = 92, gradeY = 104, margemX = 12, margemY = 8;
        int col = (int)Math.Round((double)(Location.X - margemX) / gradeX);
        int lin = (int)Math.Round((double)(Location.Y - margemY) / gradeY);
        if (col < 0) col = 0;
        if (lin < 0) lin = 0;
        Location = new Point(margemX + col * gradeX, margemY + lin * gradeY);
    }

    private Form overlay;

    private void MostrarOverlay()
    {
        Rectangle tela = Screen.FromPoint(Location).Bounds;
        overlay = new Form();
        overlay.FormBorderStyle = FormBorderStyle.None;
        overlay.ShowInTaskbar = false;
        overlay.BackColor = Color.Black;
        overlay.Opacity = 0;
        overlay.Bounds = tela;
        overlay.TopMost = false;
        overlay.Click += (s, e) => { if (aberta) Alternar(); };
        overlay.AllowDrop = true;
        overlay.DragEnter += (s, e) => { if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Move; };
        overlay.DragDrop += (s, e) =>
        {
            string[] arquivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            foreach (string arq in arquivos)
            {
                try
                {
                    string destino = Path.Combine(desktop, Path.GetFileName(arq));
                    if (File.Exists(destino)) File.Delete(destino);
                    File.Move(arq, destino);
                } catch { }
            }
            if (aberta) CarregarGrade();
            Invalidate();
        };
        overlay.Show();
        BringToFront();
    }

    private void SalvarPosicao()
    {
        try
        {
            var linhas = new List<string>();
            if (File.Exists(arquivoPosicoes))
                foreach (string linha in File.ReadAllLines(arquivoPosicoes))
                    if (!linha.StartsWith(nome + ";")) linhas.Add(linha);
            linhas.Add(nome + ";" + Location.X + ";" + Location.Y);
            File.WriteAllLines(arquivoPosicoes, linhas.ToArray());
        }
        catch { }
    }

    private void Desenhar(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle caixa = aberta ? ClientRectangle : new Rectangle((Width - 72) / 2, 2, 72, 72);
        if (aberta)
            using (var caminho = Arredondado(caixa, 20))
            using (var pincel = new SolidBrush(Color.FromArgb(55, 255, 255, 255)))
                e.Graphics.FillPath(pincel, caminho);
        if (aberta) return;
        string[] arquivos = Directory.GetFiles(pasta);
        int i = 0;
        foreach (string arq in arquivos)
        {
            if (i >= 4) break;
            try
            {
                Icon icone = Icon.ExtractAssociatedIcon(arq);
                if (icone == null) continue;
                int col = i % 2, lin = i / 2;
                e.Graphics.DrawIcon(icone, new Rectangle(caixa.X + 6 + col * 32, caixa.Y + 6 + lin * 32, 28, 28));
                i++;
            }
            catch { }
        }
    }

    private GraphicsPath Arredondado(Rectangle r, int raio)
    {
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, raio, raio, 180, 90);
        p.AddArc(r.Right - raio, r.Y, raio, raio, 270, 90);
        p.AddArc(r.Right - raio, r.Bottom - raio, raio, raio, 0, 90);
        p.AddArc(r.X, r.Bottom - raio, raio, raio, 90, 90);
        p.CloseFigure();
        return p;
    }

    private Timer anim;
    private Rectangle animDe, animPara;
    private double animT;
    private bool animAbrindo;
    private System.Diagnostics.Stopwatch relogio;

    private void Alternar()
    {
        if (anim != null && anim.Enabled) return;
        animAbrindo = !aberta;
        if (animAbrindo)
        {
            CarregarGrade();
            TransparencyKey = Color.Empty;
            BackColor = Config.CorFundo;
            editor.BackColor = Config.CorFundo;
            editor.Text = nome; editor.Visible = true; titulo.Visible = false;
            Opacity = Config.Transparencia;
            MostrarOverlay();
            animDe = Bounds;
            Rectangle tela = Screen.FromPoint(Location).WorkingArea;
            animPara = new Rectangle(tela.Left + (tela.Width - 560) / 2,
                                     tela.Top + (tela.Height - 460) / 2, 560, 460);
            grade.Visible = false; // aparece no fim, evita reflow bugado
        }
        else
        {
            grade.Visible = false;
            animDe = Bounds;
            Point destino = posicaoOriginal;
            animPara = new Rectangle(destino.X, destino.Y, LarguraFechada, AlturaFechada);
        }
        animT = 0;
        relogio = System.Diagnostics.Stopwatch.StartNew();
        anim = new Timer();
        anim.Interval = 8;
        anim.Tick += (s, e) =>
        {
            double t = Math.Min(1, relogio.ElapsedMilliseconds / (double)Config.VelocidadeAnim);
            double ease = 1 - Math.Pow(1 - t, 3);
            SuspendLayout();
            Bounds = new Rectangle(
                (int)(animDe.X + (animPara.X - animDe.X) * ease),
                (int)(animDe.Y + (animPara.Y - animDe.Y) * ease),
                (int)(animDe.Width + (animPara.Width - animDe.Width) * ease),
                (int)(animDe.Height + (animPara.Height - animDe.Height) * ease));
            ResumeLayout(false);
            if (overlay != null)
                overlay.Opacity = animAbrindo ? 0.55 * ease : 0.55 * (1 - ease);
            Invalidate();
            if (t >= 1)
            {
                anim.Stop();
                aberta = animAbrindo;
                if (aberta) { titulo.Dock = DockStyle.Top; grade.Visible = true; Activate(); BringToFront(); }
                else { titulo.Dock = DockStyle.Bottom; Size = new Size(LarguraFechada, AlturaFechada); BackColor = Color.FromArgb(1, 2, 3); TransparencyKey = Color.FromArgb(1, 2, 3); Opacity = 1; editor.Visible = false; titulo.Visible = true; titulo.Text = nome; if (overlay != null) { overlay.Close(); overlay = null; } }
                Invalidate();
            }
        };
        anim.Start();
    }

    private void Renomear()
    {
        string novo = editor.Text.Trim();
        if (novo.Length == 0 || novo == nome) { editor.Text = nome; return; }
        try
        {
            string destino = Path.Combine(Path.GetDirectoryName(pasta), novo);
            Directory.Move(pasta, destino);
            pasta = destino; nome = novo; titulo.Text = novo; editor.Text = novo;
            SalvarPosicao();
        }
        catch { editor.Text = nome; }
    }

    public void AplicarConfig()
    {
        titulo.ForeColor = Config.CorTexto;
        if (aberta) { BackColor = Config.CorFundo; editor.BackColor = Config.CorFundo; editor.ForeColor = Config.CorTexto; Opacity = Config.Transparencia; CarregarGrade(); }
        Invalidate();
    }

    private void CarregarGrade()
    {
        grade.Controls.Clear();
        foreach (string arq in Directory.GetFiles(pasta))
        {
            string caminho = arq;
            var painel = new Panel();
            painel.Size = new Size(92, 104);
            painel.Cursor = Cursors.Hand;
            painel.BackColor = Color.Transparent;

            var pic = new PictureBox();
            pic.Size = new Size(Config.TamanhoIcone, Config.TamanhoIcone);
            pic.Location = new Point(18, 4);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.Transparent;
            try
            {
                Icon icone = Icon.ExtractAssociatedIcon(arq);
                if (icone != null) pic.Image = icone.ToBitmap();
            }
            catch { }

            var rotulo = new Label();
            rotulo.Text = Path.GetFileNameWithoutExtension(arq);
            rotulo.ForeColor = Config.CorTexto;
            rotulo.Font = new Font("Segoe UI", 8.5f);
            rotulo.TextAlign = ContentAlignment.TopCenter;
            rotulo.Location = new Point(0, 64);
            rotulo.Size = new Size(92, 38);
            rotulo.BackColor = Color.Transparent;

            // Botao direito: abrir local do arquivo / copiar caminho
            var menu = new ContextMenuStrip();
            menu.Items.Add("Abrir", null, (s, e) => Abrir(caminho));
            menu.Items.Add("Abrir local do arquivo", null, (s, e) =>
            {
                try { Process.Start("explorer.exe", "/select,\"" + caminho + "\""); } catch { }
            });
            menu.Items.Add("Copiar caminho", null, (s, e) => Clipboard.SetText(caminho));
            painel.ContextMenuStrip = menu;
            pic.ContextMenuStrip = menu;
            rotulo.ContextMenuStrip = menu;

            EventHandler abrir = (s, e) => Abrir(caminho);
            Point inicioDrag = Point.Empty;
            MouseEventHandler dragDown = (s, e) => { inicioDrag = Cursor.Position; };
            MouseEventHandler dragMove = (s, e) =>
            {
                if (e.Button == MouseButtons.Left &&
                    (Math.Abs(Cursor.Position.X - inicioDrag.X) > 6 || Math.Abs(Cursor.Position.Y - inicioDrag.Y) > 6))
                {
                    var dados = new DataObject(DataFormats.FileDrop, new string[] { caminho });
                    DragDropEffects efeito = DoDragDrop(dados, DragDropEffects.Move | DragDropEffects.Copy);
                    if (efeito == DragDropEffects.Move && !File.Exists(caminho) && aberta) CarregarGrade();
                    else if (efeito != DragDropEffects.None && aberta) CarregarGrade();
                    Invalidate();
                }
            };
            painel.MouseDown += dragDown; painel.MouseMove += dragMove;
            pic.MouseDown += dragDown; pic.MouseMove += dragMove;
            rotulo.MouseDown += dragDown; rotulo.MouseMove += dragMove;
            painel.Click += abrir;
            pic.Click += abrir;
            rotulo.Click += abrir;

            painel.Controls.Add(pic);
            painel.Controls.Add(rotulo);
            grade.Controls.Add(painel);
        }
    }

    private void Abrir(string caminho)
    {
        try { Process.Start(new ProcessStartInfo(caminho) { UseShellExecute = true }); }
        catch { }
        if (aberta) Alternar();
    }
}

class ConfigForm : Form
{
    public ConfigForm(PastaForm origem)
    {
        Text = "Bolha - Configuracoes";
        Size = new Size(380, 420);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        int y = 20;
        Func<string, Label> rotulo = (t) => { var l = new Label(); l.Text = t; l.Location = new Point(20, y); l.Size = new Size(320, 20); Controls.Add(l); y += 24; return l; };

        rotulo("Transparencia da pasta aberta");
        var transp = new TrackBar(); transp.Minimum = 30; transp.Maximum = 100;
        transp.Value = (int)(Config.Transparencia * 100);
        transp.Location = new Point(20, y); transp.Size = new Size(320, 30); Controls.Add(transp); y += 44;
        transp.ValueChanged += (s, e) => { Config.Transparencia = transp.Value / 100.0; origem.AplicarConfig(); };

        rotulo("Velocidade da animacao (ms)");
        var vel = new TrackBar(); vel.Minimum = 80; vel.Maximum = 600;
        vel.Value = Config.VelocidadeAnim;
        vel.Location = new Point(20, y); vel.Size = new Size(320, 30); Controls.Add(vel); y += 44;
        vel.ValueChanged += (s, e) => Config.VelocidadeAnim = vel.Value;

        rotulo("Tamanho dos icones dentro da pasta");
        var ico = new TrackBar(); ico.Minimum = 32; ico.Maximum = 80;
        ico.Value = Config.TamanhoIcone;
        ico.Location = new Point(20, y); ico.Size = new Size(320, 30); Controls.Add(ico); y += 44;
        ico.ValueChanged += (s, e) => { Config.TamanhoIcone = ico.Value; origem.AplicarConfig(); };

        var btnFundo = new Button(); btnFundo.Text = "Cor de fundo da pasta aberta";
        btnFundo.Location = new Point(20, y); btnFundo.Size = new Size(320, 34); Controls.Add(btnFundo); y += 44;
        btnFundo.Click += (s, e) => { var d = new ColorDialog(); d.Color = Config.CorFundo;
            if (d.ShowDialog() == DialogResult.OK) { Config.CorFundo = d.Color; origem.AplicarConfig(); } };

        var btnTexto = new Button(); btnTexto.Text = "Cor do texto";
        btnTexto.Location = new Point(20, y); btnTexto.Size = new Size(320, 34); Controls.Add(btnTexto); y += 44;
        btnTexto.Click += (s, e) => { var d = new ColorDialog(); d.Color = Config.CorTexto;
            if (d.ShowDialog() == DialogResult.OK) { Config.CorTexto = d.Color; origem.AplicarConfig(); } };

        var btnSalvar = new Button(); btnSalvar.Text = "Salvar e fechar";
        btnSalvar.Location = new Point(20, y); btnSalvar.Size = new Size(320, 38); Controls.Add(btnSalvar);
        btnSalvar.Click += (s, e) => { Config.Salvar(); Close(); };
        FormClosed += (s, e) => Config.Salvar();
    }
}


class ItemDesktop
{
    public string Caminho;
    public bool Pasta;
    public override string ToString()
    {
        return (Pasta ? "[pasta] " : "") + Path.GetFileNameWithoutExtension(Caminho);
    }
}

class SetupForm : Form
{
    private string baseDir;
    private TextBox nomeBolha;
    private CheckedListBox programas;
    private Label status;

    public SetupForm(string baseDir)
    {
        this.baseDir = baseDir;
        Text = "Bolha - primeira configuracao";
        Size = new Size(460, 590);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;

        var titulo = new Label();
        titulo.Text = "Crie sua primeira bolha";
        titulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        titulo.Location = new Point(20, 16); titulo.Size = new Size(400, 30);
        Controls.Add(titulo);

        var sub = new Label();
        sub.Text = "De um nome e escolha quais programas vao ficar dentro dela. Voce pode criar quantas bolhas quiser e mudar tudo depois arrastando icones.";
        sub.Location = new Point(20, 50); sub.Size = new Size(400, 42);
        Controls.Add(sub);

        var rotuloNome = new Label();
        rotuloNome.Text = "Nome da bolha:";
        rotuloNome.Location = new Point(20, 100); rotuloNome.Size = new Size(400, 20);
        Controls.Add(rotuloNome);

        nomeBolha = new TextBox();
        nomeBolha.Text = "Minha bolha";
        nomeBolha.Font = new Font("Segoe UI", 12);
        nomeBolha.Location = new Point(20, 122); nomeBolha.Size = new Size(400, 28);
        Controls.Add(nomeBolha);

        var rotuloProg = new Label();
        rotuloProg.Text = "Programas da sua area de trabalho:";
        rotuloProg.Location = new Point(20, 162); rotuloProg.Size = new Size(400, 20);
        Controls.Add(rotuloProg);

        programas = new CheckedListBox();
        programas.Location = new Point(20, 186); programas.Size = new Size(400, 240);
        programas.CheckOnClick = true;
        var vistos = new System.Collections.Generic.HashSet<string>();
        foreach (string desktop in new string[] {
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory) })
        {
            if (!Directory.Exists(desktop)) continue;
            foreach (string arq in Directory.GetFiles(desktop))
            {
                string nomeArq = Path.GetFileName(arq);
                if (nomeArq.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
                if (vistos.Add(nomeArq.ToLower()))
                    programas.Items.Add(new ItemDesktop { Caminho = arq, Pasta = false });
            }
            foreach (string dir in Directory.GetDirectories(desktop))
            {
                if (Path.GetFileName(dir).Equals("Bolha", StringComparison.OrdinalIgnoreCase)) continue;
                if (vistos.Add(Path.GetFileName(dir).ToLower()))
                    programas.Items.Add(new ItemDesktop { Caminho = dir, Pasta = true });
            }
        }
        Controls.Add(programas);

        programas.ItemCheck += (s, e) => BeginInvoke(new Action(SugerirNome));

        var btnAuto = new Button();
        btnAuto.Text = "Organizar automaticamente (auto sorter)";
        btnAuto.Location = new Point(20, 432); btnAuto.Size = new Size(400, 34);
        btnAuto.Click += (s, e) => AutoSorter();
        Controls.Add(btnAuto);

        status = new Label();
        status.Location = new Point(20, 470); status.Size = new Size(400, 20);
        Controls.Add(status);

        var btnOutra = new Button();
        btnOutra.Text = "Criar e fazer outra bolha";
        btnOutra.Location = new Point(20, 494); btnOutra.Size = new Size(195, 40);
        btnOutra.Click += (s, e) => { if (CriarBolha()) { nomeBolha.Text = ""; status.Text = "Bolha criada! Faca a proxima ou conclua."; } };
        Controls.Add(btnOutra);

        var btnConcluir = new Button();
        btnConcluir.Text = "Concluir e abrir";
        btnConcluir.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnConcluir.Location = new Point(225, 494); btnConcluir.Size = new Size(195, 40);
        btnConcluir.Click += (s, e) =>
        {
            if (nomeBolha.Text.Trim().Length > 0 && !CriarBolha()) return;
            if (Directory.GetDirectories(baseDir).Length == 0) { status.Text = "Crie pelo menos uma bolha."; return; }
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(btnConcluir);
    }

    private void CopiarPasta(string origem, string destino)
    {
        Directory.CreateDirectory(destino);
        foreach (string arq in Directory.GetFiles(origem))
            try { File.Copy(arq, Path.Combine(destino, Path.GetFileName(arq)), true); } catch { }
        foreach (string dir in Directory.GetDirectories(origem))
            CopiarPasta(dir, Path.Combine(destino, Path.GetFileName(dir)));
    }

    // Auto sorter: categoria por palavras-chave no nome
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
        var contagem = new System.Collections.Generic.Dictionary<string, int>();
        foreach (object item in programas.CheckedItems)
        {
            string cat = Categoria(Path.GetFileNameWithoutExtension(((ItemDesktop)item).Caminho));
            contagem[cat] = contagem.ContainsKey(cat) ? contagem[cat] + 1 : 1;
        }
        string melhor = null; int maior = 0;
        foreach (var par in contagem) if (par.Value > maior) { maior = par.Value; melhor = par.Key; }
        if (melhor != null && melhor != "Outros") nomeBolha.Text = melhor;
    }

    private void AutoSorter()
    {
        var grupos = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<ItemDesktop>>();
        foreach (object item in programas.Items)
        {
            ItemDesktop it = (ItemDesktop)item;
            string cat = Categoria(Path.GetFileNameWithoutExtension(it.Caminho));
            if (!grupos.ContainsKey(cat)) grupos[cat] = new System.Collections.Generic.List<ItemDesktop>();
            grupos[cat].Add(it);
        }
        int criadas = 0;
        foreach (var grupo in grupos)
        {
            string destino = Path.Combine(baseDir, grupo.Key);
            Directory.CreateDirectory(destino);
            foreach (ItemDesktop it in grupo.Value)
            {
                try
                {
                    if (it.Pasta) CopiarPasta(it.Caminho, Path.Combine(destino, Path.GetFileName(it.Caminho)));
                    else File.Copy(it.Caminho, Path.Combine(destino, Path.GetFileName(it.Caminho)), true);
                } catch { }
            }
            criadas++;
        }
        status.Text = criadas + " bolhas criadas automaticamente! Clique em Concluir.";
        nomeBolha.Text = "";
    }

    private bool CriarBolha()
    {
        string nome = nomeBolha.Text.Trim();
        if (nome.Length == 0) { status.Text = "De um nome para a bolha."; return false; }
        foreach (char c in Path.GetInvalidFileNameChars()) nome = nome.Replace(c, '-');
        string destino = Path.Combine(baseDir, nome);
        Directory.CreateDirectory(destino);
        foreach (object item in programas.CheckedItems)
        {
            ItemDesktop it = (ItemDesktop)item;
            try
            {
                if (it.Pasta) CopiarPasta(it.Caminho, Path.Combine(destino, Path.GetFileName(it.Caminho)));
                else File.Copy(it.Caminho, Path.Combine(destino, Path.GetFileName(it.Caminho)), true);
            } catch { }
        }
        for (int i = 0; i < programas.Items.Count; i++) programas.SetItemChecked(i, false);
        return true;
    }
}

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.ThreadException += (s2, e) =>
        {
            try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erro.txt"), e.Exception.ToString()); } catch { }
            MessageBox.Show(e.Exception.Message, "Bolha - erro");
        };
        try { Rodar(); }
        catch (Exception ex)
        {
            try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erro.txt"), ex.ToString()); } catch { }
            MessageBox.Show(ex.Message, "Bolha - erro");
        }
    }

    static void Rodar()
    {
        Config.Carregar();
        string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pastas");
        if (!Directory.Exists(baseDir)) Directory.CreateDirectory(baseDir);
        string[] pastas = Directory.GetDirectories(baseDir);
        Array.Sort(pastas);
        int x = 30;
        foreach (string pasta in pastas)
        {
            var form = new PastaForm(pasta, x, 30);
            form.Show();
            x += 130;
        }
        if (pastas.Length == 0)
        {
            var setup = new SetupForm(baseDir);
            if (setup.ShowDialog() != DialogResult.OK) return;
            pastas = Directory.GetDirectories(baseDir);
            Array.Sort(pastas);
            x = 30;
            foreach (string pasta in pastas)
            {
                var form = new PastaForm(pasta, x, 30);
                form.Show();
                x += 130;
            }
        }
        Application.Run();
    }
}
