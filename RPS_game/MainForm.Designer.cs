namespace RPS_game
{
    partial class RPS_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            buttonROCK = new Button();
            buttonPAPER = new Button();
            buttonSCISSORS = new Button();
            startButton = new Button();
            statusLabel = new Label();
            label3 = new Label();
            label4 = new Label();
            imageList1 = new ImageList(components);
            openScoreboard = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Jokerman", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Purple;
            label1.Location = new Point(278, 26);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(579, 82);
            label1.TabIndex = 0;
            label1.Text = "Rock Paper Scissors";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Location = new Point(57, 249);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(349, 413);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.Fixed3D;
            pictureBox2.Location = new Point(733, 249);
            pictureBox2.Margin = new Padding(4, 3, 4, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(365, 413);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // buttonROCK
            // 
            buttonROCK.BackColor = Color.RoyalBlue;
            buttonROCK.FlatStyle = FlatStyle.Popup;
            buttonROCK.ForeColor = Color.White;
            buttonROCK.Location = new Point(475, 280);
            buttonROCK.Margin = new Padding(4, 3, 4, 3);
            buttonROCK.Name = "buttonROCK";
            buttonROCK.Size = new Size(190, 66);
            buttonROCK.TabIndex = 3;
            buttonROCK.Text = "ROCK";
            buttonROCK.UseVisualStyleBackColor = false;
            buttonROCK.Click += buttonROCK_Click;
            // 
            // buttonPAPER
            // 
            buttonPAPER.BackColor = Color.RoyalBlue;
            buttonPAPER.FlatStyle = FlatStyle.Popup;
            buttonPAPER.ForeColor = Color.WhiteSmoke;
            buttonPAPER.Location = new Point(475, 400);
            buttonPAPER.Margin = new Padding(4, 3, 4, 3);
            buttonPAPER.Name = "buttonPAPER";
            buttonPAPER.Size = new Size(190, 63);
            buttonPAPER.TabIndex = 4;
            buttonPAPER.Text = "PAPER";
            buttonPAPER.UseVisualStyleBackColor = false;
            buttonPAPER.Click += buttonPAPER_Click;
            // 
            // buttonSCISSORS
            // 
            buttonSCISSORS.BackColor = Color.RoyalBlue;
            buttonSCISSORS.FlatStyle = FlatStyle.Popup;
            buttonSCISSORS.ForeColor = Color.White;
            buttonSCISSORS.Location = new Point(475, 513);
            buttonSCISSORS.Margin = new Padding(4, 3, 4, 3);
            buttonSCISSORS.Name = "buttonSCISSORS";
            buttonSCISSORS.Size = new Size(190, 63);
            buttonSCISSORS.TabIndex = 5;
            buttonSCISSORS.Text = "SCISSORS";
            buttonSCISSORS.UseVisualStyleBackColor = false;
            buttonSCISSORS.Click += buttonSCISSORS_Click;
            // 
            // startButton
            // 
            startButton.BackColor = Color.YellowGreen;
            startButton.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            startButton.ForeColor = Color.Black;
            startButton.Location = new Point(436, 123);
            startButton.Margin = new Padding(4, 3, 4, 3);
            startButton.Name = "startButton";
            startButton.Size = new Size(269, 80);
            startButton.TabIndex = 6;
            startButton.Text = "START";
            startButton.UseVisualStyleBackColor = false;
            startButton.Click += startButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.BackColor = Color.Transparent;
            statusLabel.Font = new Font("Trebuchet MS", 16F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            statusLabel.ForeColor = Color.Lavender;
            statusLabel.Location = new Point(57, 740);
            statusLabel.Margin = new Padding(4, 0, 4, 0);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(128, 40);
            statusLabel.TabIndex = 7;
            statusLabel.Text = "STATUS";
            statusLabel.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(151, 201);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(107, 27);
            label3.TabIndex = 8;
            label3.Text = "PLAYER:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.MediumPurple;
            label4.Font = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(839, 201);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(134, 27);
            label4.TabIndex = 9;
            label4.Text = "PROGRAM:";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // openScoreboard
            // 
            openScoreboard.BackColor = Color.CornflowerBlue;
            openScoreboard.FlatStyle = FlatStyle.Popup;
            openScoreboard.Location = new Point(894, 40);
            openScoreboard.Name = "openScoreboard";
            openScoreboard.Size = new Size(204, 68);
            openScoreboard.TabIndex = 10;
            openScoreboard.Text = "Scoreboard";
            openScoreboard.UseVisualStyleBackColor = false;
            openScoreboard.Click += openScoreboard_Click;
            // 
            // RPS_Form
            // 
            AutoScaleDimensions = new SizeF(12F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumPurple;
            ClientSize = new Size(1157, 869);
            Controls.Add(openScoreboard);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(statusLabel);
            Controls.Add(startButton);
            Controls.Add(buttonSCISSORS);
            Controls.Add(buttonPAPER);
            Controls.Add(buttonROCK);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Font = new Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "RPS_Form";
            Text = "RPS";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button buttonROCK;
        private Button buttonPAPER;
        private Button buttonSCISSORS;
        private Button startButton;
        private Label statusLabel;
        private Label label3;
        private Label label4;
        private ImageList imageList1;
        private Button openScoreboard;
    }
}