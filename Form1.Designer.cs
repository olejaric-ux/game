namespace GameApp1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            enemyBox = new PictureBox();
            towerBox = new PictureBox();
            timer2 = new System.Windows.Forms.Timer(components);
            arrowBox = new Panel();
            archerBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)enemyBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)towerBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)archerBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Золото:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1452, 12);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 1;
            label2.Text = "HP башни: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 662);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 2;
            label3.Text = "Волна";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 64, 0);
            button1.Location = new Point(1253, 933);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(582, 79);
            button1.TabIndex = 3;
            button1.Text = "Починить башню";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 64, 0);
            button2.Location = new Point(572, 933);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(663, 79);
            button2.TabIndex = 4;
            button2.Text = "Купить лучника 1";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(128, 64, 0);
            button3.Location = new Point(35, 933);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(519, 79);
            button3.TabIndex = 5;
            button3.Text = "Улучшить клик";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick_1;
            // 
            // enemyBox
            // 
            enemyBox.BackColor = SystemColors.MenuHighlight;
            enemyBox.Image = (Image)resources.GetObject("enemyBox.Image");
            enemyBox.Location = new Point(1348, 783);
            enemyBox.Name = "enemyBox";
            enemyBox.Size = new Size(115, 61);
            enemyBox.SizeMode = PictureBoxSizeMode.Zoom;
            enemyBox.TabIndex = 6;
            enemyBox.TabStop = false;
            enemyBox.Click += Form1_Click;
            // 
            // towerBox
            // 
            towerBox.BackColor = SystemColors.ActiveCaptionText;
            towerBox.BackgroundImage = (Image)resources.GetObject("towerBox.BackgroundImage");
            towerBox.BackgroundImageLayout = ImageLayout.Stretch;
            towerBox.Location = new Point(3, 685);
            towerBox.Name = "towerBox";
            towerBox.Size = new Size(104, 192);
            towerBox.TabIndex = 7;
            towerBox.TabStop = false;
            // 
            // arrowBox
            // 
            arrowBox.BackColor = SystemColors.ButtonFace;
            arrowBox.Location = new Point(312, 807);
            arrowBox.Name = "arrowBox";
            arrowBox.Size = new Size(10, 17);
            arrowBox.TabIndex = 9;
            arrowBox.Visible = false;
            // 
            // archerBox2
            // 
            archerBox2.BackColor = Color.Red;
            archerBox2.BackgroundImage = (Image)resources.GetObject("archerBox2.BackgroundImage");
            archerBox2.BackgroundImageLayout = ImageLayout.Zoom;
            archerBox2.Location = new Point(244, 783);
            archerBox2.Name = "archerBox2";
            archerBox2.Size = new Size(62, 61);
            archerBox2.TabIndex = 10;
            archerBox2.TabStop = false;
            archerBox2.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1924, 1055);
            Controls.Add(archerBox2);
            Controls.Add(arrowBox);
            Controls.Add(towerBox);
            Controls.Add(enemyBox);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "геймплей ";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)enemyBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)towerBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)archerBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Button button2;
        private Button button3;
        private System.Windows.Forms.Timer timer1;
        private PictureBox enemyBox;
        private PictureBox towerBox;
        private System.Windows.Forms.Timer timer2;
        private Panel arrowBox;
        private PictureBox archerBox2;
    }
}
