namespace AppWinUi {
partial class Main {
  /// <summary>
  /// Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer components = null;

  /// <summary>
  /// Clean up any resources being used.
  /// </summary>
  /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
  protected override void Dispose(bool disposing) {
    if (disposing && (components != null)) {
      components.Dispose();
    }
    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  /// <summary>
  /// Required method for Designer support - do not modify
  /// the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent() {
    this.menu = new System.Windows.Forms.MenuStrip();
    this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
    this.menuOpen = new System.Windows.Forms.ToolStripMenuItem();
    this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
    this.menuSeparator = new System.Windows.Forms.ToolStripSeparator();
    this.menuInfo = new System.Windows.Forms.ToolStripMenuItem();
    this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
    this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
    this.body = new System.Windows.Forms.Panel();
    this.menu.SuspendLayout();
    this.SuspendLayout();
    // 
    // menu
    // 
    this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
      this.menuFile, this.menuInfo
    });
    this.menu.Location = new System.Drawing.Point(0, 0);
    this.menu.Name = "menu";
    this.menu.Size = new System.Drawing.Size(900, 24);
    this.menu.TabIndex = 0;
    // 
    // menuFile
    // 
    this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
      this.menuOpen, this.menuSave, this.menuSeparator
    });
    this.menuFile.Name = "menuFile";
    this.menuFile.Size = new System.Drawing.Size(48, 20);
    this.menuFile.Text = "Файл";
    // 
    // menuOpen
    // 
    this.menuOpen.Name = "menuOpen";
    this.menuOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
    this.menuOpen.Size = new System.Drawing.Size(212, 22);
    this.menuOpen.Text = "Открыть граф...";
    this.menuOpen.Click += new System.EventHandler(this.menuOpen_Click);
    // 
    // menuSave
    // 
    this.menuSave.Name = "menuSave";
    this.menuSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
    this.menuSave.Size = new System.Drawing.Size(212, 22);
    this.menuSave.Text = "Сохранить граф...";
    this.menuSave.Click += new System.EventHandler(this.menuSave_Click);
    // 
    // menuSeparator
    // 
    this.menuSeparator.Name = "menuSeparator";
    this.menuSeparator.Size = new System.Drawing.Size(209, 6);
    // 
    // menuInfo
    // 
    this.menuInfo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
      this.menuHelp, this.menuAbout
    });
    this.menuInfo.Name = "menuInfo";
    this.menuInfo.Size = new System.Drawing.Size(65, 20);
    this.menuInfo.Text = "Справка";
    // 
    // menuHelp
    // 
    this.menuHelp.Name = "menuHelp";
    this.menuHelp.ShortcutKeys = System.Windows.Forms.Keys.F1;
    this.menuHelp.Size = new System.Drawing.Size(149, 22);
    this.menuHelp.Text = "Помощь";
    this.menuHelp.Click += new System.EventHandler(this.menuHelp_Click);
    // 
    // menuAbout
    // 
    this.menuAbout.Name = "menuAbout";
    this.menuAbout.Size = new System.Drawing.Size(149, 22);
    this.menuAbout.Text = "О программе";
    this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
    // 
    // body
    // 
    this.body.Dock = System.Windows.Forms.DockStyle.Fill;
    this.body.Location = new System.Drawing.Point(0, 24);
    this.body.Name = "body";
    this.body.Size = new System.Drawing.Size(900, 576);
    this.body.TabIndex = 1;
    // 
    // Main
    // 
    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
    this.ClientSize = new System.Drawing.Size(900, 600);
    this.Controls.Add(this.body);
    this.Controls.Add(this.menu);
    this.MainMenuStrip = this.menu;
    this.MinimumSize = new System.Drawing.Size(900, 600);
    this.Name = "Main";
    this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
    this.Text = "Курсовой проект. Программная реализация задачи о путях во взвешенных ориентирован" + "ных графах";
    this.menu.ResumeLayout(false);
    this.menu.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  #endregion

  private System.Windows.Forms.MenuStrip menu;
  private System.Windows.Forms.ToolStripMenuItem menuFile;
  private System.Windows.Forms.ToolStripMenuItem menuOpen;
  private System.Windows.Forms.ToolStripMenuItem menuSave;
  private System.Windows.Forms.ToolStripSeparator menuSeparator;
  private System.Windows.Forms.ToolStripMenuItem menuInfo;
  private System.Windows.Forms.ToolStripMenuItem menuHelp;
  private System.Windows.Forms.ToolStripMenuItem menuAbout;
  private System.Windows.Forms.Panel body;
}
}
