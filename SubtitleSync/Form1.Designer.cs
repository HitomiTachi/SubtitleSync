namespace SubtitleSync
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.TextBox txtStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.TextBox txtEnd;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblResult;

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
            this.components = new System.ComponentModel.Container();
            this.labelStart = new System.Windows.Forms.Label();
            this.txtStart = new System.Windows.Forms.TextBox();
            this.labelEnd = new System.Windows.Forms.Label();
            this.txtEnd = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(450, 220);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Text = "SubtitleSync";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // AcceptButton will be set after btnCalc is initialized

            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(20, 20);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(160, 20);
            this.labelStart.Text = "Thời gian bắt đầu:";

            // 
            // txtStart
            // 
            this.txtStart.Location = new System.Drawing.Point(190, 17);
            this.txtStart.Name = "txtStart";
            this.txtStart.Size = new System.Drawing.Size(230, 27);
            this.txtStart.TabIndex = 0;
            this.txtStart.Text = "";
            this.txtStart.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStart_KeyPress);
            this.txtStart.TextChanged += new System.EventHandler(this.txtStart_TextChanged);

            // 
            // labelEnd
            // 
            this.labelEnd.AutoSize = true;
            this.labelEnd.Location = new System.Drawing.Point(20, 60);
            this.labelEnd.Name = "labelEnd";
            this.labelEnd.Size = new System.Drawing.Size(164, 20);
            this.labelEnd.Text = "Thời gian kết thúc:";

            // 
            // txtEnd
            // 
            this.txtEnd.Location = new System.Drawing.Point(190, 57);
            this.txtEnd.Name = "txtEnd";
            this.txtEnd.Size = new System.Drawing.Size(230, 27);
            this.txtEnd.TabIndex = 1;
            this.txtEnd.Text = "";
            this.txtEnd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEnd_KeyDown);
            this.txtEnd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEnd_KeyPress);
            this.txtEnd.TextChanged += new System.EventHandler(this.txtEnd_TextChanged);

            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(60, 100);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(110, 34);
            this.btnCalc.TabIndex = 2;
            this.btnCalc.Text = "Tính chênh lệch";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);

            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(180, 100);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(110, 34);
            this.btnCopy.TabIndex = 3;
            this.btnCopy.Text = "Copy kết quả";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);

            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(300, 100);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 34);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // 
            // lblResult
            // 
            this.lblResult.AutoSize = false;
            this.lblResult.Location = new System.Drawing.Point(20, 150);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(400, 24);
            this.lblResult.Text = "";
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // 
            // Add controls
            // 
            this.Controls.Add(this.labelStart);
            this.Controls.Add(this.txtStart);
            this.Controls.Add(this.labelEnd);
            this.Controls.Add(this.txtEnd);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lblResult);

            // Set AcceptButton
            this.AcceptButton = this.btnCalc;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

