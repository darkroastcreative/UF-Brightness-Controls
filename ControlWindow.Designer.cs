namespace UF_Brightness_Controls
{
    partial class ControlWindow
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
            staticRadioButton = new RadioButton();
            dynamicRadioButton = new RadioButton();
            controlMethodGroupBox = new GroupBox();
            controlMethodGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // staticRadioButton
            // 
            staticRadioButton.AutoSize = true;
            staticRadioButton.Font = new Font("Segoe UI", 9F);
            staticRadioButton.Location = new Point(6, 30);
            staticRadioButton.Name = "staticRadioButton";
            staticRadioButton.Size = new Size(79, 29);
            staticRadioButton.TabIndex = 1;
            staticRadioButton.TabStop = true;
            staticRadioButton.Text = "Static";
            staticRadioButton.UseVisualStyleBackColor = true;
            // 
            // dynamicRadioButton
            // 
            dynamicRadioButton.AutoSize = true;
            dynamicRadioButton.Font = new Font("Segoe UI", 9F);
            dynamicRadioButton.Location = new Point(6, 65);
            dynamicRadioButton.Name = "dynamicRadioButton";
            dynamicRadioButton.Size = new Size(106, 29);
            dynamicRadioButton.TabIndex = 2;
            dynamicRadioButton.TabStop = true;
            dynamicRadioButton.Text = "Dynamic";
            dynamicRadioButton.UseVisualStyleBackColor = true;
            // 
            // controlMethodGroupBox
            // 
            controlMethodGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            controlMethodGroupBox.Controls.Add(staticRadioButton);
            controlMethodGroupBox.Controls.Add(dynamicRadioButton);
            controlMethodGroupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            controlMethodGroupBox.Location = new Point(12, 12);
            controlMethodGroupBox.Name = "controlMethodGroupBox";
            controlMethodGroupBox.Size = new Size(776, 103);
            controlMethodGroupBox.TabIndex = 3;
            controlMethodGroupBox.TabStop = false;
            controlMethodGroupBox.Text = "Control Method:";
            // 
            // ControlWindow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(controlMethodGroupBox);
            Name = "ControlWindow";
            Text = "UF Brightness Controls";
            controlMethodGroupBox.ResumeLayout(false);
            controlMethodGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton staticRadioButton;
        private RadioButton dynamicRadioButton;
        private GroupBox controlMethodGroupBox;
        private Label label1;
    }
}