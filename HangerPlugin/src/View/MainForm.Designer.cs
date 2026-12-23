namespace HangerPlugin.View
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            parametersGroupBox = new System.Windows.Forms.GroupBox();
            optionsGroupBox = new System.Windows.Forms.GroupBox();
            threadCheckBox = new System.Windows.Forms.CheckBox();
            threadComboBox = new System.Windows.Forms.ComboBox();
            chamferCheckBox = new System.Windows.Forms.CheckBox();
            chamferSizeTextBox = new System.Windows.Forms.TextBox();
            chamferSizeRangeLabel = new System.Windows.Forms.Label();
            namesGroupBox = new System.Windows.Forms.GroupBox();
            centerDistanceLabel = new System.Windows.Forms.Label();
            baseThicknessLabel = new System.Windows.Forms.Label();
            slotWidthLabel = new System.Windows.Forms.Label();
            frameHoleDiameterLabel = new System.Windows.Forms.Label();
            hangerLengthLabel = new System.Windows.Forms.Label();
            derailleurHoleDiameterLabel = new System.Windows.Forms.Label();
            valuesGroupBox = new System.Windows.Forms.GroupBox();
            centerDistanceTextBox = new System.Windows.Forms.TextBox();
            baseThicknessTextBox = new System.Windows.Forms.TextBox();
            slotWidthTextBox = new System.Windows.Forms.TextBox();
            frameHoleDiameterTextBox = new System.Windows.Forms.TextBox();
            hangerLengthTextBox = new System.Windows.Forms.TextBox();
            derailleurHoleDiameterTextBox = new System.Windows.Forms.TextBox();
            rangesGroupBox = new System.Windows.Forms.GroupBox();
            centerDistanceRangeLabel = new System.Windows.Forms.Label();
            baseThicknessRangeLabel = new System.Windows.Forms.Label();
            slotWidthRangeLabel = new System.Windows.Forms.Label();
            frameHoleDiameterRangeLabel = new System.Windows.Forms.Label();
            hangerLengthRangeLabel = new System.Windows.Forms.Label();
            derailleurHoleDiameterRangeLabel = new System.Windows.Forms.Label();
            buildButton = new System.Windows.Forms.Button();
            schemeGroupBox = new System.Windows.Forms.GroupBox();
            schemePictureBox = new System.Windows.Forms.PictureBox();
            toolTip = new System.Windows.Forms.ToolTip(components);
            parametersGroupBox.SuspendLayout();
            namesGroupBox.SuspendLayout();
            valuesGroupBox.SuspendLayout();
            rangesGroupBox.SuspendLayout();
            schemeGroupBox.SuspendLayout();
            optionsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)schemePictureBox).BeginInit();
            SuspendLayout();
            //
            // parametersGroupBox
            //
            parametersGroupBox.Controls.Add(namesGroupBox);
            parametersGroupBox.Controls.Add(valuesGroupBox);
            parametersGroupBox.Controls.Add(rangesGroupBox);
            parametersGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            parametersGroupBox.Location = new System.Drawing.Point(12, 12);
            parametersGroupBox.Name = "parametersGroupBox";
            parametersGroupBox.Size = new System.Drawing.Size(485, 305);
            parametersGroupBox.TabIndex = 0;
            parametersGroupBox.TabStop = false;
            parametersGroupBox.Text = "1. Параметры детали";
            //
            // namesGroupBox
            //
            namesGroupBox.Controls.Add(centerDistanceLabel);
            namesGroupBox.Controls.Add(baseThicknessLabel);
            namesGroupBox.Controls.Add(slotWidthLabel);
            namesGroupBox.Controls.Add(frameHoleDiameterLabel);
            namesGroupBox.Controls.Add(hangerLengthLabel);
            namesGroupBox.Controls.Add(derailleurHoleDiameterLabel);
            namesGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            namesGroupBox.Location = new System.Drawing.Point(6, 22);
            namesGroupBox.Name = "namesGroupBox";
            namesGroupBox.Size = new System.Drawing.Size(245, 270);
            namesGroupBox.TabIndex = 1;
            namesGroupBox.TabStop = false;
            namesGroupBox.Text = "Наименование параметра";
            //
            // centerDistanceLabel
            //
            centerDistanceLabel.AutoSize = true;
            centerDistanceLabel.Location = new System.Drawing.Point(6, 33);
            centerDistanceLabel.Name = "centerDistanceLabel";
            centerDistanceLabel.Size = new System.Drawing.Size(177, 15);
            centerDistanceLabel.TabIndex = 0;
            centerDistanceLabel.Text = "Межосевое расстояние P1, мм";
            //
            // baseThicknessLabel
            //
            baseThicknessLabel.AutoSize = true;
            baseThicknessLabel.Location = new System.Drawing.Point(6, 73);
            baseThicknessLabel.Name = "baseThicknessLabel";
            baseThicknessLabel.Size = new System.Drawing.Size(177, 15);
            baseThicknessLabel.TabIndex = 1;
            baseThicknessLabel.Text = "Толщина основания P4, мм";
            //
            // slotWidthLabel
            //
            slotWidthLabel.AutoSize = true;
            slotWidthLabel.Location = new System.Drawing.Point(6, 113);
            slotWidthLabel.Name = "slotWidthLabel";
            slotWidthLabel.Size = new System.Drawing.Size(177, 15);
            slotWidthLabel.TabIndex = 2;
            slotWidthLabel.Text = "Ширина открытого паза P3, мм";
            //
            // frameHoleDiameterLabel
            //
            frameHoleDiameterLabel.AutoSize = true;
            frameHoleDiameterLabel.Location = new System.Drawing.Point(6, 153);
            frameHoleDiameterLabel.Name = "frameHoleDiameterLabel";
            frameHoleDiameterLabel.Size = new System.Drawing.Size(177, 15);
            frameHoleDiameterLabel.TabIndex = 3;
            frameHoleDiameterLabel.Text = "Диаметр отверстия под раму d1, мм";
            //
            // hangerLengthLabel
            //
            hangerLengthLabel.AutoSize = true;
            hangerLengthLabel.Location = new System.Drawing.Point(6, 193);
            hangerLengthLabel.Name = "hangerLengthLabel";
            hangerLengthLabel.Size = new System.Drawing.Size(177, 15);
            hangerLengthLabel.TabIndex = 4;
            hangerLengthLabel.Text = "Общая длина держателя L, мм";
            //
            // derailleurHoleDiameterLabel
            //
            derailleurHoleDiameterLabel.AutoSize = true;
            derailleurHoleDiameterLabel.Location = new System.Drawing.Point(6, 233);
            derailleurHoleDiameterLabel.Name = "derailleurHoleDiameterLabel";
            derailleurHoleDiameterLabel.Size = new System.Drawing.Size(177, 15);
            derailleurHoleDiameterLabel.TabIndex = 5;
            derailleurHoleDiameterLabel.Text = "Диаметр отверстия под переключ. d2, мм";
            //
            // valuesGroupBox
            //
            valuesGroupBox.Controls.Add(centerDistanceTextBox);
            valuesGroupBox.Controls.Add(baseThicknessTextBox);
            valuesGroupBox.Controls.Add(slotWidthTextBox);
            valuesGroupBox.Controls.Add(frameHoleDiameterTextBox);
            valuesGroupBox.Controls.Add(hangerLengthTextBox);
            valuesGroupBox.Controls.Add(derailleurHoleDiameterTextBox);
            valuesGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            valuesGroupBox.Location = new System.Drawing.Point(257, 22);
            valuesGroupBox.Name = "valuesGroupBox";
            valuesGroupBox.Size = new System.Drawing.Size(110, 270);
            valuesGroupBox.TabIndex = 2;
            valuesGroupBox.TabStop = false;
            valuesGroupBox.Text = "Значение";
            //
            // centerDistanceTextBox
            //
            centerDistanceTextBox.Location = new System.Drawing.Point(13, 30);
            centerDistanceTextBox.Name = "centerDistanceTextBox";
            centerDistanceTextBox.Size = new System.Drawing.Size(84, 23);
            centerDistanceTextBox.TabIndex = 6;
            centerDistanceTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // baseThicknessTextBox
            //
            baseThicknessTextBox.Location = new System.Drawing.Point(13, 70);
            baseThicknessTextBox.Name = "baseThicknessTextBox";
            baseThicknessTextBox.Size = new System.Drawing.Size(84, 23);
            baseThicknessTextBox.TabIndex = 7;
            baseThicknessTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // slotWidthTextBox
            //
            slotWidthTextBox.Location = new System.Drawing.Point(13, 110);
            slotWidthTextBox.Name = "slotWidthTextBox";
            slotWidthTextBox.Size = new System.Drawing.Size(84, 23);
            slotWidthTextBox.TabIndex = 8;
            slotWidthTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // frameHoleDiameterTextBox
            //
            frameHoleDiameterTextBox.Location = new System.Drawing.Point(13, 150);
            frameHoleDiameterTextBox.Name = "frameHoleDiameterTextBox";
            frameHoleDiameterTextBox.Size = new System.Drawing.Size(84, 23);
            frameHoleDiameterTextBox.TabIndex = 9;
            frameHoleDiameterTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // hangerLengthTextBox
            //
            hangerLengthTextBox.Location = new System.Drawing.Point(13, 190);
            hangerLengthTextBox.Name = "hangerLengthTextBox";
            hangerLengthTextBox.Size = new System.Drawing.Size(84, 23);
            hangerLengthTextBox.TabIndex = 10;
            hangerLengthTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // derailleurHoleDiameterTextBox
            //
            derailleurHoleDiameterTextBox.Location = new System.Drawing.Point(13, 230);
            derailleurHoleDiameterTextBox.Name = "derailleurHoleDiameterTextBox";
            derailleurHoleDiameterTextBox.Size = new System.Drawing.Size(84, 23);
            derailleurHoleDiameterTextBox.TabIndex = 11;
            derailleurHoleDiameterTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // rangesGroupBox
            //
            rangesGroupBox.Controls.Add(centerDistanceRangeLabel);
            rangesGroupBox.Controls.Add(baseThicknessRangeLabel);
            rangesGroupBox.Controls.Add(slotWidthRangeLabel);
            rangesGroupBox.Controls.Add(frameHoleDiameterRangeLabel);
            rangesGroupBox.Controls.Add(hangerLengthRangeLabel);
            rangesGroupBox.Controls.Add(derailleurHoleDiameterRangeLabel);
            rangesGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            rangesGroupBox.Location = new System.Drawing.Point(373, 22);
            rangesGroupBox.Name = "rangesGroupBox";
            rangesGroupBox.Size = new System.Drawing.Size(100, 270);
            rangesGroupBox.TabIndex = 3;
            rangesGroupBox.TabStop = false;
            rangesGroupBox.Text = "Диапазон, мм";
            //
            // centerDistanceRangeLabel
            //
            centerDistanceRangeLabel.AutoSize = true;
            centerDistanceRangeLabel.Location = new System.Drawing.Point(15, 33);
            centerDistanceRangeLabel.Name = "centerDistanceRangeLabel";
            centerDistanceRangeLabel.Size = new System.Drawing.Size(57, 15);
            centerDistanceRangeLabel.TabIndex = 12;
            centerDistanceRangeLabel.Text = "20-60 мм";
            //
            // baseThicknessRangeLabel
            //
            baseThicknessRangeLabel.AutoSize = true;
            baseThicknessRangeLabel.Location = new System.Drawing.Point(15, 73);
            baseThicknessRangeLabel.Name = "baseThicknessRangeLabel";
            baseThicknessRangeLabel.Size = new System.Drawing.Size(57, 15);
            baseThicknessRangeLabel.TabIndex = 13;
            baseThicknessRangeLabel.Text = "3-10 мм";
            //
            // slotWidthRangeLabel
            //
            slotWidthRangeLabel.AutoSize = true;
            slotWidthRangeLabel.Location = new System.Drawing.Point(15, 113);
            slotWidthRangeLabel.Name = "slotWidthRangeLabel";
            slotWidthRangeLabel.Size = new System.Drawing.Size(57, 15);
            slotWidthRangeLabel.TabIndex = 14;
            slotWidthRangeLabel.Text = "5-12 мм";
            //
            // frameHoleDiameterRangeLabel
            //
            frameHoleDiameterRangeLabel.AutoSize = true;
            frameHoleDiameterRangeLabel.Location = new System.Drawing.Point(15, 153);
            frameHoleDiameterRangeLabel.Name = "frameHoleDiameterRangeLabel";
            frameHoleDiameterRangeLabel.Size = new System.Drawing.Size(57, 15);
            frameHoleDiameterRangeLabel.TabIndex = 15;
            frameHoleDiameterRangeLabel.Text = "8-12 мм";
            //
            // hangerLengthRangeLabel
            //
            hangerLengthRangeLabel.AutoSize = true;
            hangerLengthRangeLabel.Location = new System.Drawing.Point(15, 193);
            hangerLengthRangeLabel.Name = "hangerLengthRangeLabel";
            hangerLengthRangeLabel.Size = new System.Drawing.Size(57, 15);
            hangerLengthRangeLabel.TabIndex = 16;
            hangerLengthRangeLabel.Text = "25-65 мм";
            //
            // derailleurHoleDiameterRangeLabel
            //
            derailleurHoleDiameterRangeLabel.AutoSize = true;
            derailleurHoleDiameterRangeLabel.Location = new System.Drawing.Point(15, 233);
            derailleurHoleDiameterRangeLabel.Name = "derailleurHoleDiameterRangeLabel";
            derailleurHoleDiameterRangeLabel.Size = new System.Drawing.Size(57, 15);
            derailleurHoleDiameterRangeLabel.TabIndex = 17;
            derailleurHoleDiameterRangeLabel.Text = "8-14 мм";
            //
            // optionsGroupBox
            //
            optionsGroupBox.Controls.Add(threadCheckBox);
            optionsGroupBox.Controls.Add(threadComboBox);
            optionsGroupBox.Controls.Add(chamferCheckBox);
            optionsGroupBox.Controls.Add(chamferSizeTextBox);
            optionsGroupBox.Controls.Add(chamferSizeRangeLabel);
            optionsGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            optionsGroupBox.Location = new System.Drawing.Point(12, 323);
            optionsGroupBox.Name = "optionsGroupBox";
            optionsGroupBox.Size = new System.Drawing.Size(485, 95);
            optionsGroupBox.TabIndex = 1;
            optionsGroupBox.TabStop = false;
            optionsGroupBox.Text = "3. Дополнительно";
            //
            // threadCheckBox
            //
            threadCheckBox.AutoSize = true;
            threadCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            threadCheckBox.Location = new System.Drawing.Point(12, 26);
            threadCheckBox.Name = "threadCheckBox";
            threadCheckBox.TabIndex = 18;
            threadCheckBox.Text = "Нарезать резьбу в отверстии d2";
            threadCheckBox.CheckedChanged += new System.EventHandler(ThreadCheckBox_CheckedChanged);
            //
            // threadComboBox
            //
            threadComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            threadComboBox.Enabled = false;
            threadComboBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            threadComboBox.Location = new System.Drawing.Point(270, 24);
            threadComboBox.Name = "threadComboBox";
            threadComboBox.Size = new System.Drawing.Size(84, 23);
            threadComboBox.TabIndex = 19;
            threadComboBox.SelectedIndexChanged += new System.EventHandler(ThreadComboBox_SelectedIndexChanged);
            //
            // chamferCheckBox
            //
            chamferCheckBox.AutoSize = true;
            chamferCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            chamferCheckBox.Location = new System.Drawing.Point(12, 61);
            chamferCheckBox.Name = "chamferCheckBox";
            chamferCheckBox.TabIndex = 20;
            chamferCheckBox.Text = "Фаски на отверстиях, катет C, мм";
            chamferCheckBox.CheckedChanged += new System.EventHandler(ChamferCheckBox_CheckedChanged);
            //
            // chamferSizeTextBox
            //
            chamferSizeTextBox.Enabled = false;
            chamferSizeTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            chamferSizeTextBox.Location = new System.Drawing.Point(270, 59);
            chamferSizeTextBox.Name = "chamferSizeTextBox";
            chamferSizeTextBox.Size = new System.Drawing.Size(84, 23);
            chamferSizeTextBox.TabIndex = 21;
            chamferSizeTextBox.Validating += new System.ComponentModel.CancelEventHandler(TextBox_Validating);
            //
            // chamferSizeRangeLabel
            //
            chamferSizeRangeLabel.AutoSize = true;
            chamferSizeRangeLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            chamferSizeRangeLabel.Location = new System.Drawing.Point(388, 63);
            chamferSizeRangeLabel.Name = "chamferSizeRangeLabel";
            chamferSizeRangeLabel.TabIndex = 22;
            //
            // buildButton
            //
            buildButton.Location = new System.Drawing.Point(567, 355);
            buildButton.Name = "buildButton";
            buildButton.Size = new System.Drawing.Size(150, 40);
            buildButton.TabIndex = 2;
            buildButton.Text = "Построить";
            buildButton.UseVisualStyleBackColor = true;
            buildButton.Click += new System.EventHandler(BuildButton_Click);
            //
            // schemeGroupBox
            //
            schemeGroupBox.Controls.Add(schemePictureBox);
            schemeGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            schemeGroupBox.Location = new System.Drawing.Point(500, 12);
            schemeGroupBox.Name = "schemeGroupBox";
            schemeGroupBox.Size = new System.Drawing.Size(273, 305);
            schemeGroupBox.TabIndex = 3;
            schemeGroupBox.TabStop = false;
            schemeGroupBox.Text = "2. Схема детали";
            //
            // schemePictureBox
            //
            schemePictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            schemePictureBox.Image = Properties.Resources.Scheme;
            schemePictureBox.Location = new System.Drawing.Point(3, 19);
            schemePictureBox.Name = "schemePictureBox";
            schemePictureBox.Size = new System.Drawing.Size(267, 283);
            schemePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            schemePictureBox.TabIndex = 0;
            schemePictureBox.TabStop = false;
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(785, 430);
            Controls.Add(schemeGroupBox);
            Controls.Add(optionsGroupBox);
            Controls.Add(buildButton);
            Controls.Add(parametersGroupBox);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Плагин «Держатель заднего переключателя»";
            parametersGroupBox.ResumeLayout(false);
            namesGroupBox.ResumeLayout(false);
            valuesGroupBox.ResumeLayout(false);
            rangesGroupBox.ResumeLayout(false);
            schemeGroupBox.ResumeLayout(false);
            optionsGroupBox.ResumeLayout(false);
            optionsGroupBox.PerformLayout();
            namesGroupBox.PerformLayout();
            valuesGroupBox.PerformLayout();
            rangesGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)schemePictureBox).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox parametersGroupBox;
        private System.Windows.Forms.GroupBox namesGroupBox;
        private System.Windows.Forms.GroupBox valuesGroupBox;
        private System.Windows.Forms.GroupBox rangesGroupBox;
        private System.Windows.Forms.GroupBox schemeGroupBox;
        private System.Windows.Forms.Label centerDistanceLabel;
        private System.Windows.Forms.Label baseThicknessLabel;
        private System.Windows.Forms.Label slotWidthLabel;
        private System.Windows.Forms.Label frameHoleDiameterLabel;
        private System.Windows.Forms.Label hangerLengthLabel;
        private System.Windows.Forms.Label derailleurHoleDiameterLabel;
        private System.Windows.Forms.TextBox centerDistanceTextBox;
        private System.Windows.Forms.TextBox baseThicknessTextBox;
        private System.Windows.Forms.TextBox slotWidthTextBox;
        private System.Windows.Forms.TextBox frameHoleDiameterTextBox;
        private System.Windows.Forms.TextBox hangerLengthTextBox;
        private System.Windows.Forms.TextBox derailleurHoleDiameterTextBox;
        private System.Windows.Forms.Label centerDistanceRangeLabel;
        private System.Windows.Forms.Label baseThicknessRangeLabel;
        private System.Windows.Forms.Label slotWidthRangeLabel;
        private System.Windows.Forms.Label frameHoleDiameterRangeLabel;
        private System.Windows.Forms.Label hangerLengthRangeLabel;
        private System.Windows.Forms.Label derailleurHoleDiameterRangeLabel;
        private System.Windows.Forms.Button buildButton;
        private System.Windows.Forms.PictureBox schemePictureBox;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.GroupBox optionsGroupBox;
        private System.Windows.Forms.CheckBox threadCheckBox;
        private System.Windows.Forms.ComboBox threadComboBox;
        private System.Windows.Forms.CheckBox chamferCheckBox;
        private System.Windows.Forms.TextBox chamferSizeTextBox;
        private System.Windows.Forms.Label chamferSizeRangeLabel;
    }
}
