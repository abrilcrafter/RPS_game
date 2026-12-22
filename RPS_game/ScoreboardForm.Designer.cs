namespace RPS_game
{
    partial class ScoreboardForm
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
            label1 = new Label();
            label2 = new Label();
            playerlabel = new Label();
            computerlabel = new Label();
            label5 = new Label();
            tempErrorLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            label1.ForeColor = Color.CornflowerBlue;
            label1.Location = new Point(123, 133);
            label1.Name = "label1";
            label1.Size = new Size(99, 27);
            label1.TabIndex = 0;
            label1.Text = "PLAYER";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            label2.ForeColor = Color.IndianRed;
            label2.Location = new Point(520, 133);
            label2.Name = "label2";
            label2.Size = new Size(137, 27);
            label2.TabIndex = 1;
            label2.Text = "COMPUTER";
            // 
            // playerlabel
            // 
            playerlabel.AutoSize = true;
            playerlabel.Font = new Font("Segoe UI", 16F);
            playerlabel.ForeColor = SystemColors.ButtonFace;
            playerlabel.Location = new Point(148, 237);
            playerlabel.Name = "playerlabel";
            playerlabel.Size = new Size(37, 45);
            playerlabel.TabIndex = 2;
            playerlabel.Text = "0";
            // 
            // computerlabel
            // 
            computerlabel.AutoSize = true;
            computerlabel.Font = new Font("Segoe UI", 16F);
            computerlabel.ForeColor = SystemColors.ButtonFace;
            computerlabel.Location = new Point(580, 237);
            computerlabel.Name = "computerlabel";
            computerlabel.Size = new Size(37, 45);
            computerlabel.TabIndex = 3;
            computerlabel.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Matura MT Script Capitals", 23F);
            label5.ForeColor = Color.FromArgb(139, 232, 203);
            label5.Location = new Point(34, 32);
            label5.Name = "label5";
            label5.Size = new Size(257, 61);
            label5.TabIndex = 4;
            label5.Text = "Scoreboard";
            // 
            // tempErrorLabel
            // 
            tempErrorLabel.AutoSize = true;
            tempErrorLabel.BackColor = Color.IndianRed;
            tempErrorLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tempErrorLabel.ForeColor = SystemColors.ButtonHighlight;
            tempErrorLabel.Location = new Point(44, 433);
            tempErrorLabel.Name = "tempErrorLabel";
            tempErrorLabel.Size = new Size(78, 32);
            tempErrorLabel.TabIndex = 5;
            tempErrorLabel.Text = "label3";
            tempErrorLabel.Visible = false;
            // 
            // ScoreboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(48, 54, 51);
            ClientSize = new Size(784, 534);
            Controls.Add(tempErrorLabel);
            Controls.Add(label5);
            Controls.Add(computerlabel);
            Controls.Add(playerlabel);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ScoreboardForm";
            Text = "ScoreboardForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label playerlabel;
        private Label computerlabel;
        private Label label5;
        private Label tempErrorLabel;
    }
}