namespace Task1WinForms {
  partial class Task1Page {
    /// <summary>
    /// Обязательная переменная конструктора.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Освободить все используемые ресурсы.
    /// </summary>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором компонентов

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
      this.pnlToolbar = new System.Windows.Forms.FlowLayoutPanel();
      this.lblCount = new System.Windows.Forms.Label();
      this.numCount = new System.Windows.Forms.NumericUpDown();
      this.btnRandom = new System.Windows.Forms.Button();
      this.btnClear = new System.Windows.Forms.Button();
      this.splitMain = new System.Windows.Forms.SplitContainer();
      this.gridMatrix = new System.Windows.Forms.DataGridView();
      this.splitRight = new System.Windows.Forms.SplitContainer();
      this.layoutSearch = new System.Windows.Forms.TableLayoutPanel();
      this.lblAlgorithm = new System.Windows.Forms.Label();
      this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
      this.lblStart = new System.Windows.Forms.Label();
      this.numStart = new System.Windows.Forms.NumericUpDown();
      this.lblFinish = new System.Windows.Forms.Label();
      this.numFinish = new System.Windows.Forms.NumericUpDown();
      this.btnFind = new System.Windows.Forms.Button();
      this.lblResult = new System.Windows.Forms.Label();
      this.boxResult = new System.Windows.Forms.TextBox();
      this.pnlGraph = new System.Windows.Forms.Panel();
      this.graphView = new Task1WinForms.Components.GraphViewControl();
      this.openDialog = new System.Windows.Forms.OpenFileDialog();
      this.saveDialog = new System.Windows.Forms.SaveFileDialog();
      this.layoutMain.SuspendLayout();
      this.pnlToolbar.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
      this.splitMain.Panel1.SuspendLayout();
      this.splitMain.Panel2.SuspendLayout();
      this.splitMain.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridMatrix)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
      this.splitRight.Panel1.SuspendLayout();
      this.splitRight.Panel2.SuspendLayout();
      this.splitRight.SuspendLayout();
      this.layoutSearch.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numStart)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numFinish)).BeginInit();
      this.pnlGraph.SuspendLayout();
      this.SuspendLayout();
      // 
      // layoutMain
      // 
      this.layoutMain.ColumnCount = 1;
      this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.layoutMain.Controls.Add(this.pnlToolbar, 0, 0);
      this.layoutMain.Controls.Add(this.splitMain, 0, 1);
      this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
      this.layoutMain.Location = new System.Drawing.Point(0, 0);
      this.layoutMain.Name = "layoutMain";
      this.layoutMain.Padding = new System.Windows.Forms.Padding(5);
      this.layoutMain.RowCount = 2;
      this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.layoutMain.Size = new System.Drawing.Size(1011, 429);
      this.layoutMain.TabIndex = 0;
      // 
      // pnlToolbar
      // 
      this.pnlToolbar.AutoSize = true;
      this.pnlToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.pnlToolbar.Controls.Add(this.lblCount);
      this.pnlToolbar.Controls.Add(this.numCount);
      this.pnlToolbar.Controls.Add(this.btnRandom);
      this.pnlToolbar.Controls.Add(this.btnClear);
      this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlToolbar.Location = new System.Drawing.Point(5, 5);
      this.pnlToolbar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
      this.pnlToolbar.Name = "pnlToolbar";
      this.pnlToolbar.Size = new System.Drawing.Size(1001, 29);
      this.pnlToolbar.TabIndex = 0;
      // 
      // lblCount
      // 
      this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
      this.lblCount.AutoSize = true;
      this.lblCount.Location = new System.Drawing.Point(3, 8);
      this.lblCount.Name = "lblCount";
      this.lblCount.Size = new System.Drawing.Size(83, 13);
      this.lblCount.TabIndex = 0;
      this.lblCount.Text = "Число вершин:";
      // 
      // numCount
      // 
      this.numCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
      this.numCount.Location = new System.Drawing.Point(92, 4);
      this.numCount.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
      this.numCount.Maximum = new decimal(new int[] {
        20, 0, 0, 0
      });
      this.numCount.Minimum = new decimal(new int[] {
        2, 0, 0, 0
      });
      this.numCount.Name = "numCount";
      this.numCount.Size = new System.Drawing.Size(51, 20);
      this.numCount.TabIndex = 1;
      this.numCount.Value = new decimal(new int[] {
        7, 0, 0, 0
      });
      this.numCount.ValueChanged += new System.EventHandler(this.numCount_ValueChanged);
      // 
      // btnRandom
      // 
      this.btnRandom.Location = new System.Drawing.Point(160, 3);
      this.btnRandom.Name = "btnRandom";
      this.btnRandom.Size = new System.Drawing.Size(103, 23);
      this.btnRandom.TabIndex = 2;
      this.btnRandom.Text = "Случайный граф";
      this.btnRandom.UseVisualStyleBackColor = true;
      this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);
      // 
      // btnClear
      // 
      this.btnClear.Location = new System.Drawing.Point(269, 3);
      this.btnClear.Name = "btnClear";
      this.btnClear.Size = new System.Drawing.Size(77, 23);
      this.btnClear.TabIndex = 3;
      this.btnClear.Text = "Очистить";
      this.btnClear.UseVisualStyleBackColor = true;
      this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
      // 
      // splitMain
      // 
      this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
      this.splitMain.Location = new System.Drawing.Point(5, 37);
      this.splitMain.Margin = new System.Windows.Forms.Padding(0);
      this.splitMain.Name = "splitMain";
      // 
      // splitMain.Panel1
      // 
      this.splitMain.Panel1.Controls.Add(this.gridMatrix);
      this.splitMain.Panel1MinSize = 150;
      // 
      // splitMain.Panel2
      // 
      this.splitMain.Panel2.Controls.Add(this.splitRight);
      this.splitMain.Panel2MinSize = 330;
      this.splitMain.Size = new System.Drawing.Size(1001, 387);
      this.splitMain.SplitterDistance = 402;
      this.splitMain.SplitterWidth = 5;
      this.splitMain.TabIndex = 1;
      // 
      // gridMatrix
      // 
      this.gridMatrix.AllowUserToAddRows = false;
      this.gridMatrix.AllowUserToDeleteRows = false;
      this.gridMatrix.AllowUserToResizeColumns = false;
      this.gridMatrix.AllowUserToResizeRows = false;
      this.gridMatrix.BackgroundColor = System.Drawing.SystemColors.Window;
      this.gridMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.gridMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridMatrix.Location = new System.Drawing.Point(0, 0);
      this.gridMatrix.Name = "gridMatrix";
      this.gridMatrix.RowHeadersWidth = 50;
      this.gridMatrix.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
      this.gridMatrix.Size = new System.Drawing.Size(402, 387);
      this.gridMatrix.TabIndex = 0;
      this.gridMatrix.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMatrix_CellClick);
      this.gridMatrix.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMatrix_CellEndEdit);
      this.gridMatrix.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gridMatrix_KeyDown);
      // 
      // splitRight
      // 
      this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
      this.splitRight.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
      this.splitRight.Location = new System.Drawing.Point(0, 0);
      this.splitRight.Name = "splitRight";
      // 
      // splitRight.Panel1
      // 
      this.splitRight.Panel1.Controls.Add(this.layoutSearch);
      this.splitRight.Panel1MinSize = 170;
      // 
      // splitRight.Panel2
      // 
      this.splitRight.Panel2.Controls.Add(this.pnlGraph);
      this.splitRight.Panel2MinSize = 150;
      this.splitRight.Size = new System.Drawing.Size(594, 387);
      this.splitRight.SplitterDistance = 200;
      this.splitRight.SplitterWidth = 5;
      this.splitRight.TabIndex = 0;
      // 
      // layoutSearch
      // 
      this.layoutSearch.ColumnCount = 2;
      this.layoutSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
      this.layoutSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.layoutSearch.Controls.Add(this.lblAlgorithm, 0, 0);
      this.layoutSearch.Controls.Add(this.cmbAlgorithm, 0, 1);
      this.layoutSearch.Controls.Add(this.lblStart, 0, 2);
      this.layoutSearch.Controls.Add(this.numStart, 1, 2);
      this.layoutSearch.Controls.Add(this.lblFinish, 0, 3);
      this.layoutSearch.Controls.Add(this.numFinish, 1, 3);
      this.layoutSearch.Controls.Add(this.btnFind, 0, 4);
      this.layoutSearch.Controls.Add(this.lblResult, 0, 5);
      this.layoutSearch.Controls.Add(this.boxResult, 0, 6);
      this.layoutSearch.Dock = System.Windows.Forms.DockStyle.Fill;
      this.layoutSearch.Location = new System.Drawing.Point(0, 0);
      this.layoutSearch.Name = "layoutSearch";
      this.layoutSearch.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
      this.layoutSearch.RowCount = 7;
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle());
      this.layoutSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.layoutSearch.Size = new System.Drawing.Size(200, 387);
      this.layoutSearch.TabIndex = 0;
      // 
      // lblAlgorithm
      // 
      this.lblAlgorithm.AutoSize = true;
      this.layoutSearch.SetColumnSpan(this.lblAlgorithm, 2);
      this.lblAlgorithm.Location = new System.Drawing.Point(6, 3);
      this.lblAlgorithm.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
      this.lblAlgorithm.Name = "lblAlgorithm";
      this.lblAlgorithm.Size = new System.Drawing.Size(59, 13);
      this.lblAlgorithm.TabIndex = 0;
      this.lblAlgorithm.Text = "Алгоритм:";
      // 
      // cmbAlgorithm
      // 
      this.cmbAlgorithm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
      this.layoutSearch.SetColumnSpan(this.cmbAlgorithm, 2);
      this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cmbAlgorithm.FormattingEnabled = true;
      this.cmbAlgorithm.Location = new System.Drawing.Point(6, 19);
      this.cmbAlgorithm.Margin = new System.Windows.Forms.Padding(3, 3, 3, 7);
      this.cmbAlgorithm.Name = "cmbAlgorithm";
      this.cmbAlgorithm.Size = new System.Drawing.Size(188, 21);
      this.cmbAlgorithm.TabIndex = 1;
      // 
      // lblStart
      // 
      this.lblStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
      this.lblStart.AutoSize = true;
      this.lblStart.Location = new System.Drawing.Point(6, 53);
      this.lblStart.Name = "lblStart";
      this.lblStart.Size = new System.Drawing.Size(73, 13);
      this.lblStart.TabIndex = 2;
      this.lblStart.Text = "Из вершины:";
      // 
      // numStart
      // 
      this.numStart.Anchor = System.Windows.Forms.AnchorStyles.Right;
      this.numStart.Location = new System.Drawing.Point(143, 50);
      this.numStart.Maximum = new decimal(new int[] {
        7, 0, 0, 0
      });
      this.numStart.Minimum = new decimal(new int[] {
        1, 0, 0, 0
      });
      this.numStart.Name = "numStart";
      this.numStart.Size = new System.Drawing.Size(51, 20);
      this.numStart.TabIndex = 3;
      this.numStart.Value = new decimal(new int[] {
        1, 0, 0, 0
      });
      // 
      // lblFinish
      // 
      this.lblFinish.Anchor = System.Windows.Forms.AnchorStyles.Left;
      this.lblFinish.AutoSize = true;
      this.lblFinish.Location = new System.Drawing.Point(6, 79);
      this.lblFinish.Name = "lblFinish";
      this.lblFinish.Size = new System.Drawing.Size(63, 13);
      this.lblFinish.TabIndex = 4;
      this.lblFinish.Text = "В вершину:";
      // 
      // numFinish
      // 
      this.numFinish.Anchor = System.Windows.Forms.AnchorStyles.Right;
      this.numFinish.Location = new System.Drawing.Point(143, 76);
      this.numFinish.Maximum = new decimal(new int[] {
        7, 0, 0, 0
      });
      this.numFinish.Minimum = new decimal(new int[] {
        1, 0, 0, 0
      });
      this.numFinish.Name = "numFinish";
      this.numFinish.Size = new System.Drawing.Size(51, 20);
      this.numFinish.TabIndex = 5;
      this.numFinish.Value = new decimal(new int[] {
        7, 0, 0, 0
      });
      // 
      // btnFind
      // 
      this.btnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
      this.layoutSearch.SetColumnSpan(this.btnFind, 2);
      this.btnFind.Location = new System.Drawing.Point(6, 106);
      this.btnFind.Margin = new System.Windows.Forms.Padding(3, 7, 3, 7);
      this.btnFind.Name = "btnFind";
      this.btnFind.Size = new System.Drawing.Size(188, 26);
      this.btnFind.TabIndex = 6;
      this.btnFind.Text = "Найти путь";
      this.btnFind.UseVisualStyleBackColor = true;
      this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
      // 
      // lblResult
      // 
      this.lblResult.AutoSize = true;
      this.layoutSearch.SetColumnSpan(this.lblResult, 2);
      this.lblResult.Location = new System.Drawing.Point(6, 139);
      this.lblResult.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
      this.lblResult.Name = "lblResult";
      this.lblResult.Size = new System.Drawing.Size(62, 13);
      this.lblResult.TabIndex = 7;
      this.lblResult.Text = "Результат:";
      // 
      // boxResult
      // 
      this.boxResult.BackColor = System.Drawing.SystemColors.Window;
      this.layoutSearch.SetColumnSpan(this.boxResult, 2);
      this.boxResult.Dock = System.Windows.Forms.DockStyle.Fill;
      this.boxResult.Location = new System.Drawing.Point(6, 158);
      this.boxResult.Multiline = true;
      this.boxResult.Name = "boxResult";
      this.boxResult.ReadOnly = true;
      this.boxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.boxResult.Size = new System.Drawing.Size(188, 226);
      this.boxResult.TabIndex = 8;
      // 
      // pnlGraph
      // 
      this.pnlGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.pnlGraph.Controls.Add(this.graphView);
      this.pnlGraph.Dock = System.Windows.Forms.DockStyle.Fill;
      this.pnlGraph.Location = new System.Drawing.Point(0, 0);
      this.pnlGraph.Name = "pnlGraph";
      this.pnlGraph.Size = new System.Drawing.Size(389, 387);
      this.pnlGraph.TabIndex = 0;
      // 
      // graphView
      // 
      this.graphView.BackColor = System.Drawing.Color.White;
      this.graphView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.graphView.Location = new System.Drawing.Point(0, 0);
      this.graphView.Name = "graphView";
      this.graphView.Size = new System.Drawing.Size(387, 385);
      this.graphView.TabIndex = 0;
      this.graphView.SizeChanged += new System.EventHandler(this.graphView_SizeChanged);
      // 
      // openDialog
      // 
      this.openDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
      this.openDialog.Title = "Загрузить граф";
      // 
      // saveDialog
      // 
      this.saveDialog.DefaultExt = "txt";
      this.saveDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
      this.saveDialog.Title = "Сохранить граф";
      // 
      // Task1Page
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.layoutMain);
      this.MinimumSize = new System.Drawing.Size(446, 260);
      this.Name = "Task1Page";
      this.Size = new System.Drawing.Size(1011, 429);
      this.layoutMain.ResumeLayout(false);
      this.layoutMain.PerformLayout();
      this.pnlToolbar.ResumeLayout(false);
      this.pnlToolbar.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
      this.splitMain.Panel1.ResumeLayout(false);
      this.splitMain.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
      this.splitMain.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridMatrix)).EndInit();
      this.splitRight.Panel1.ResumeLayout(false);
      this.splitRight.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
      this.splitRight.ResumeLayout(false);
      this.layoutSearch.ResumeLayout(false);
      this.layoutSearch.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numStart)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numFinish)).EndInit();
      this.pnlGraph.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel layoutMain;
    private System.Windows.Forms.FlowLayoutPanel pnlToolbar;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.NumericUpDown numCount;
    private System.Windows.Forms.Button btnRandom;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.SplitContainer splitMain;
    private System.Windows.Forms.DataGridView gridMatrix;
    private System.Windows.Forms.SplitContainer splitRight;
    private System.Windows.Forms.TableLayoutPanel layoutSearch;
    private System.Windows.Forms.Label lblAlgorithm;
    private System.Windows.Forms.ComboBox cmbAlgorithm;
    private System.Windows.Forms.Label lblStart;
    private System.Windows.Forms.NumericUpDown numStart;
    private System.Windows.Forms.Label lblFinish;
    private System.Windows.Forms.NumericUpDown numFinish;
    private System.Windows.Forms.Button btnFind;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.TextBox boxResult;
    private System.Windows.Forms.Panel pnlGraph;
    private Task1WinForms.Components.GraphViewControl graphView;
    private System.Windows.Forms.OpenFileDialog openDialog;
    private System.Windows.Forms.SaveFileDialog saveDialog;
  }
}