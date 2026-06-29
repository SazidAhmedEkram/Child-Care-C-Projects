namespace DayCare
{
    partial class CareTakerCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.feePerHour = new System.Windows.Forms.Label();
            this.TimeAvailable = new System.Windows.Forms.Label();
            this.profilepic = new System.Windows.Forms.PictureBox();
            this.BookButton = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.caretakersName = new System.Windows.Forms.Label();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profilepic)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.52109F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69.47891F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 141F));
            this.tableLayoutPanel2.Controls.Add(this.BookButton, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.TimeAvailable, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.caretakersName, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.feePerHour, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 224);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 111F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(545, 248);
            this.tableLayoutPanel2.TabIndex = 47;
            // 
            // feePerHour
            // 
            this.feePerHour.AutoSize = true;
            this.feePerHour.Font = new System.Drawing.Font("Segoe UI Semibold", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feePerHour.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.feePerHour.Location = new System.Drawing.Point(126, 58);
            this.feePerHour.Name = "feePerHour";
            this.feePerHour.Size = new System.Drawing.Size(223, 36);
            this.feePerHour.TabIndex = 48;
            this.feePerHour.Text = "Fee: 500 BDT. /hr";
            // 
            // TimeAvailable
            // 
            this.TimeAvailable.AutoSize = true;
            this.TimeAvailable.Font = new System.Drawing.Font("Segoe UI Semibold", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimeAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TimeAvailable.Location = new System.Drawing.Point(126, 94);
            this.TimeAvailable.Name = "TimeAvailable";
            this.TimeAvailable.Size = new System.Drawing.Size(258, 37);
            this.TimeAvailable.TabIndex = 49;
            this.TimeAvailable.Text = "Time: 10 AM - 4 AM";
            // 
            // profilepic
            // 
            this.profilepic.Image = global::DayCare.Properties.Resources.user;
            this.profilepic.Location = new System.Drawing.Point(175, 77);
            this.profilepic.Name = "profilepic";
            this.profilepic.Size = new System.Drawing.Size(160, 141);
            this.profilepic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.profilepic.TabIndex = 46;
            this.profilepic.TabStop = false;
            // 
            // BookButton
            // 
            this.BookButton.Location = new System.Drawing.Point(126, 140);
            this.BookButton.Name = "BookButton";
            this.BookButton.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(174)))), ((int)(((byte)(244)))));
            this.BookButton.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(142)))), ((int)(((byte)(254)))));
            this.BookButton.OverrideDefault.Back.ColorAngle = 45F;
            this.BookButton.OverrideDefault.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(174)))), ((int)(((byte)(244)))));
            this.BookButton.OverrideDefault.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(142)))), ((int)(((byte)(254)))));
            this.BookButton.OverrideDefault.Border.ColorAngle = 45F;
            this.BookButton.OverrideDefault.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.BookButton.OverrideDefault.Border.GraphicsHint = ComponentFactory.Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            this.BookButton.OverrideDefault.Border.Rounding = 20;
            this.BookButton.OverrideDefault.Border.Width = 1;
            this.BookButton.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.BookButton.Size = new System.Drawing.Size(254, 80);
            this.BookButton.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(174)))), ((int)(((byte)(244)))));
            this.BookButton.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(142)))), ((int)(((byte)(254)))));
            this.BookButton.StateCommon.Back.ColorAngle = 45F;
            this.BookButton.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(174)))), ((int)(((byte)(244)))));
            this.BookButton.StateCommon.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(142)))), ((int)(((byte)(254)))));
            this.BookButton.StateCommon.Border.ColorAngle = 45F;
            this.BookButton.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.BookButton.StateCommon.Border.GraphicsHint = ComponentFactory.Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            this.BookButton.StateCommon.Border.Rounding = 20;
            this.BookButton.StateCommon.Border.Width = 1;
            this.BookButton.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.BookButton.StateCommon.Content.ShortText.Color2 = System.Drawing.Color.White;
            this.BookButton.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BookButton.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(145)))), ((int)(((byte)(198)))));
            this.BookButton.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(121)))), ((int)(((byte)(206)))));
            this.BookButton.StatePressed.Back.ColorAngle = 135F;
            this.BookButton.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(145)))), ((int)(((byte)(198)))));
            this.BookButton.StatePressed.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(121)))), ((int)(((byte)(206)))));
            this.BookButton.StatePressed.Border.ColorAngle = 135F;
            this.BookButton.StatePressed.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.BookButton.StatePressed.Border.Rounding = 20;
            this.BookButton.StatePressed.Border.Width = 1;
            this.BookButton.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(142)))), ((int)(((byte)(254)))));
            this.BookButton.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(174)))), ((int)(((byte)(244)))));
            this.BookButton.StateTracking.Back.ColorAngle = 45F;
            this.BookButton.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(174)))), ((int)(((byte)(244)))));
            this.BookButton.StateTracking.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(142)))), ((int)(((byte)(254)))));
            this.BookButton.StateTracking.Border.ColorAngle = 45F;
            this.BookButton.StateTracking.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.BookButton.StateTracking.Border.GraphicsHint = ComponentFactory.Krypton.Toolkit.PaletteGraphicsHint.AntiAlias;
            this.BookButton.StateTracking.Border.Rounding = 20;
            this.BookButton.StateTracking.Border.Width = 1;
            this.BookButton.TabIndex = 50;
            this.BookButton.Values.Text = "Book Now";
            this.BookButton.Click += new System.EventHandler(this.BookButton_Click_1);
            // 
            // caretakersName
            // 
            this.caretakersName.AutoSize = true;
            this.caretakersName.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.caretakersName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.caretakersName.Location = new System.Drawing.Point(126, 0);
            this.caretakersName.Name = "caretakersName";
            this.caretakersName.Size = new System.Drawing.Size(250, 50);
            this.caretakersName.TabIndex = 47;
            this.caretakersName.Text = "Sazid Ahmed";
            // 
            // CareTakerCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.profilepic);
            this.Margin = new System.Windows.Forms.Padding(10);
            this.MinimumSize = new System.Drawing.Size(250, 200);
            this.Name = "CareTakerCard";
            this.Size = new System.Drawing.Size(545, 472);
            this.Load += new System.EventHandler(this.CareTakerCard_Load);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profilepic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label TimeAvailable;
        private System.Windows.Forms.Label feePerHour;
        private System.Windows.Forms.PictureBox profilepic;
        private ComponentFactory.Krypton.Toolkit.KryptonButton BookButton;
        private System.Windows.Forms.Label caretakersName;
    }
}
