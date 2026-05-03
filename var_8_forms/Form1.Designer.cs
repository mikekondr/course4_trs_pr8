namespace var_8_forms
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
            progressBar1 = new ProgressBar();
            lstLogs = new ListBox();
            startAsync = new Button();
            startSync = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(700, 103);
            progressBar1.MarqueeAnimationSpeed = 30;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(525, 46);
            progressBar1.TabIndex = 0;
            // 
            // lstLogs
            // 
            lstLogs.FormattingEnabled = true;
            lstLogs.Location = new Point(12, 12);
            lstLogs.Name = "lstLogs";
            lstLogs.Size = new Size(645, 708);
            lstLogs.TabIndex = 1;
            // 
            // startAsync
            // 
            startAsync.Location = new Point(753, 37);
            startAsync.Name = "startAsync";
            startAsync.Size = new Size(183, 46);
            startAsync.TabIndex = 2;
            startAsync.Text = "Асинхронно";
            startAsync.UseVisualStyleBackColor = true;
            startAsync.Click += startAsync_Click;
            // 
            // startSync
            // 
            startSync.Location = new Point(998, 37);
            startSync.Name = "startSync";
            startSync.Size = new Size(183, 46);
            startSync.TabIndex = 3;
            startSync.Text = "Синхронно";
            startSync.UseVisualStyleBackColor = true;
            startSync.Click += startSync_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(700, 189);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(525, 129);
            lblStatus.TabIndex = 4;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1253, 729);
            Controls.Add(lblStatus);
            Controls.Add(startSync);
            Controls.Add(startAsync);
            Controls.Add(lstLogs);
            Controls.Add(progressBar1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ProgressBar progressBar1;
        private ListBox lstLogs;
        private Button startAsync;
        private Button startSync;
        private Label lblStatus;
    }
}
