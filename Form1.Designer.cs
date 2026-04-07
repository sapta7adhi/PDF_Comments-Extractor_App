namespace PDF_Comments_Extractor_App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox_FileLoader = new GroupBox();
            progressBar_Extract = new ProgressBar();
            btnExtract = new Button();
            textBox_FilePath = new TextBox();
            btnBrowse = new Button();
            label2 = new Label();
            richTextBox_LogStream = new RichTextBox();
            menuStrip1 = new MenuStrip();
            toolStrip_File = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            groupBox_Outputfile = new GroupBox();
            btnCopyFile = new Button();
            btnOpenFolder = new Button();
            btnOpenFile = new Button();
            textBox_OutputFile = new TextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label3 = new Label();
            groupBox_FileLoader.SuspendLayout();
            menuStrip1.SuspendLayout();
            groupBox_Outputfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox_FileLoader
            // 
            groupBox_FileLoader.Controls.Add(progressBar_Extract);
            groupBox_FileLoader.Controls.Add(btnExtract);
            groupBox_FileLoader.Controls.Add(textBox_FilePath);
            groupBox_FileLoader.Controls.Add(btnBrowse);
            groupBox_FileLoader.Location = new Point(12, 36);
            groupBox_FileLoader.Name = "groupBox_FileLoader";
            groupBox_FileLoader.Size = new Size(776, 95);
            groupBox_FileLoader.TabIndex = 0;
            groupBox_FileLoader.TabStop = false;
            groupBox_FileLoader.Text = "PDF File Loader";
            groupBox_FileLoader.Enter += groupBox1_Enter;
            // 
            // progressBar_Extract
            // 
            progressBar_Extract.Location = new Point(87, 60);
            progressBar_Extract.Name = "progressBar_Extract";
            progressBar_Extract.Size = new Size(683, 23);
            progressBar_Extract.Style = ProgressBarStyle.Continuous;
            progressBar_Extract.TabIndex = 3;
            // 
            // btnExtract
            // 
            btnExtract.Location = new Point(6, 60);
            btnExtract.Name = "btnExtract";
            btnExtract.Size = new Size(75, 23);
            btnExtract.TabIndex = 2;
            btnExtract.Text = "Extract";
            btnExtract.UseVisualStyleBackColor = true;
            // 
            // textBox_FilePath
            // 
            textBox_FilePath.Location = new Point(87, 23);
            textBox_FilePath.Name = "textBox_FilePath";
            textBox_FilePath.Size = new Size(683, 23);
            textBox_FilePath.TabIndex = 1;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(6, 22);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(75, 23);
            btnBrowse.TabIndex = 0;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 19F);
            label2.Location = new Point(12, 243);
            label2.Name = "label2";
            label2.Size = new Size(776, 122);
            label2.TabIndex = 5;
            label2.Text = "This tool works as comment(s) extractor from PDF document.\r\nThe output is standard formatted excel file.\r\nApplicable for any review comments round-trip on PDF document.";
            // 
            // richTextBox_LogStream
            // 
            richTextBox_LogStream.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox_LogStream.BackColor = Color.Beige;
            richTextBox_LogStream.BorderStyle = BorderStyle.FixedSingle;
            richTextBox_LogStream.ForeColor = Color.Sienna;
            richTextBox_LogStream.Location = new Point(807, 64);
            richTextBox_LogStream.Name = "richTextBox_LogStream";
            richTextBox_LogStream.ReadOnly = true;
            richTextBox_LogStream.Size = new Size(304, 229);
            richTextBox_LogStream.TabIndex = 0;
            richTextBox_LogStream.Text = "";
            richTextBox_LogStream.UseWaitCursor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStrip_File });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1123, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStrip_File
            // 
            toolStrip_File.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            toolStrip_File.Name = "toolStrip_File";
            toolStrip_File.Size = new Size(37, 20);
            toolStrip_File.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(92, 22);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // groupBox_Outputfile
            // 
            groupBox_Outputfile.Controls.Add(btnCopyFile);
            groupBox_Outputfile.Controls.Add(btnOpenFolder);
            groupBox_Outputfile.Controls.Add(btnOpenFile);
            groupBox_Outputfile.Controls.Add(textBox_OutputFile);
            groupBox_Outputfile.Location = new Point(12, 137);
            groupBox_Outputfile.Name = "groupBox_Outputfile";
            groupBox_Outputfile.Size = new Size(776, 94);
            groupBox_Outputfile.TabIndex = 2;
            groupBox_Outputfile.TabStop = false;
            groupBox_Outputfile.Text = "Output file";
            // 
            // btnCopyFile
            // 
            btnCopyFile.Location = new Point(87, 60);
            btnCopyFile.Name = "btnCopyFile";
            btnCopyFile.Size = new Size(75, 23);
            btnCopyFile.TabIndex = 3;
            btnCopyFile.Text = "Copy file";
            btnCopyFile.UseVisualStyleBackColor = true;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(689, 22);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(81, 23);
            btnOpenFolder.TabIndex = 2;
            btnOpenFolder.Text = "Open folder";
            btnOpenFolder.UseVisualStyleBackColor = true;
            // 
            // btnOpenFile
            // 
            btnOpenFile.Location = new Point(6, 60);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(75, 23);
            btnOpenFile.TabIndex = 1;
            btnOpenFile.Text = "Open file";
            btnOpenFile.UseVisualStyleBackColor = true;
            // 
            // textBox_OutputFile
            // 
            textBox_OutputFile.Location = new Point(6, 22);
            textBox_OutputFile.Name = "textBox_OutputFile";
            textBox_OutputFile.ReadOnly = true;
            textBox_OutputFile.Size = new Size(677, 23);
            textBox_OutputFile.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1011, 315);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(876, 347);
            label1.Name = "label1";
            label1.Size = new Size(129, 15);
            label1.TabIndex = 4;
            label1.Text = "Neways copyright 2026";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(807, 46);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 5;
            label3.Text = "Process log";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1123, 371);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(richTextBox_LogStream);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox_Outputfile);
            Controls.Add(groupBox_FileLoader);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Comments extractor from PDF document";
            groupBox_FileLoader.ResumeLayout(false);
            groupBox_FileLoader.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox_Outputfile.ResumeLayout(false);
            groupBox_Outputfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox_FileLoader;
        private Button btnBrowse;
        private Button btnExtract;
        private TextBox textBox_FilePath;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStrip_File;
        // openFileToolStripMenuItem removed
        private ToolStripMenuItem exitToolStripMenuItem;
        private ProgressBar progressBar_Extract;
        private GroupBox groupBox_Outputfile;
        private Button btnCopyFile;
        private Button btnOpenFolder;
        private Button btnOpenFile;
        private TextBox textBox_OutputFile;
        private RichTextBox richTextBox_LogStream;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
