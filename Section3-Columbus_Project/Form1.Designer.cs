namespace Section3_Columbus_Project
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.WordList = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rdoShowWordList = new System.Windows.Forms.RadioButton();
            this.rdoShowUniqueWordList = new System.Windows.Forms.RadioButton();
            this.rdoShowTwoWord = new System.Windows.Forms.RadioButton();
            this.chkFrequency = new System.Windows.Forms.CheckBox();
            this.lblSentence = new System.Windows.Forms.Label();
            this.lblWord = new System.Windows.Forms.Label();
            this.lblUnique = new System.Windows.Forms.Label();
            this.lblTwo = new System.Windows.Forms.Label();
            this.lblCharacter = new System.Windows.Forms.Label();
            this.lblAvgWord = new System.Windows.Forms.Label();
            this.lblAvgUnique = new System.Windows.Forms.Label();
            this.txtSentence = new System.Windows.Forms.TextBox();
            this.txtWord = new System.Windows.Forms.TextBox();
            this.txtUnique = new System.Windows.Forms.TextBox();
            this.txtTwo = new System.Windows.Forms.TextBox();
            this.txtCharacter = new System.Windows.Forms.TextBox();
            this.txtAvgWord = new System.Windows.Forms.TextBox();
            this.txtAvgUnique = new System.Windows.Forms.TextBox();
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.chartFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFrequency)).BeginInit();
            this.SuspendLayout();
            // 
            // txtInput
            // 
            this.txtInput.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInput.Location = new System.Drawing.Point(31, 40);
            this.txtInput.Multiline = true;
            this.txtInput.Name = "txtInput";
            this.txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInput.Size = new System.Drawing.Size(188, 311);
            this.txtInput.TabIndex = 0;
            // 
            // WordList
            // 
            this.WordList.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WordList.FormattingEnabled = true;
            this.WordList.ItemHeight = 17;
            this.WordList.Location = new System.Drawing.Point(235, 40);
            this.WordList.Name = "WordList";
            this.WordList.ScrollAlwaysVisible = true;
            this.WordList.Size = new System.Drawing.Size(133, 310);
            this.WordList.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtAvgUnique);
            this.groupBox1.Controls.Add(this.txtAvgWord);
            this.groupBox1.Controls.Add(this.txtCharacter);
            this.groupBox1.Controls.Add(this.txtTwo);
            this.groupBox1.Controls.Add(this.txtUnique);
            this.groupBox1.Controls.Add(this.txtWord);
            this.groupBox1.Controls.Add(this.txtSentence);
            this.groupBox1.Controls.Add(this.lblAvgUnique);
            this.groupBox1.Controls.Add(this.lblAvgWord);
            this.groupBox1.Controls.Add(this.lblCharacter);
            this.groupBox1.Controls.Add(this.lblTwo);
            this.groupBox1.Controls.Add(this.lblUnique);
            this.groupBox1.Controls.Add(this.lblWord);
            this.groupBox1.Controls.Add(this.lblSentence);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(341, 396);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(348, 295);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Text Statistics";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdoShowTwoWord);
            this.groupBox2.Controls.Add(this.rdoShowUniqueWordList);
            this.groupBox2.Controls.Add(this.rdoShowWordList);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(34, 371);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 116);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Display Options";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "Enter or paste your text below:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // rdoShowWordList
            // 
            this.rdoShowWordList.AutoSize = true;
            this.rdoShowWordList.Location = new System.Drawing.Point(7, 25);
            this.rdoShowWordList.Name = "rdoShowWordList";
            this.rdoShowWordList.Size = new System.Drawing.Size(116, 21);
            this.rdoShowWordList.TabIndex = 0;
            this.rdoShowWordList.TabStop = true;
            this.rdoShowWordList.Text = "Show Word List";
            this.rdoShowWordList.UseVisualStyleBackColor = true;
            // 
            // rdoShowUniqueWordList
            // 
            this.rdoShowUniqueWordList.AutoSize = true;
            this.rdoShowUniqueWordList.Location = new System.Drawing.Point(7, 61);
            this.rdoShowUniqueWordList.Name = "rdoShowUniqueWordList";
            this.rdoShowUniqueWordList.Size = new System.Drawing.Size(161, 21);
            this.rdoShowUniqueWordList.TabIndex = 1;
            this.rdoShowUniqueWordList.TabStop = true;
            this.rdoShowUniqueWordList.Text = "Show Unique Word List";
            this.rdoShowUniqueWordList.UseVisualStyleBackColor = true;
            // 
            // rdoShowTwoWord
            // 
            this.rdoShowTwoWord.AutoSize = true;
            this.rdoShowTwoWord.Location = new System.Drawing.Point(7, 93);
            this.rdoShowTwoWord.Name = "rdoShowTwoWord";
            this.rdoShowTwoWord.Size = new System.Drawing.Size(170, 21);
            this.rdoShowTwoWord.TabIndex = 2;
            this.rdoShowTwoWord.TabStop = true;
            this.rdoShowTwoWord.Text = "Show Two-Word Pair List";
            this.rdoShowTwoWord.UseVisualStyleBackColor = true;
            // 
            // chkFrequency
            // 
            this.chkFrequency.AutoSize = true;
            this.chkFrequency.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkFrequency.Location = new System.Drawing.Point(41, 508);
            this.chkFrequency.Name = "chkFrequency";
            this.chkFrequency.Size = new System.Drawing.Size(86, 21);
            this.chkFrequency.TabIndex = 5;
            this.chkFrequency.Text = "Frequency";
            this.chkFrequency.UseVisualStyleBackColor = true;
            // 
            // lblSentence
            // 
            this.lblSentence.AutoSize = true;
            this.lblSentence.Location = new System.Drawing.Point(6, 30);
            this.lblSentence.Name = "lblSentence";
            this.lblSentence.Size = new System.Drawing.Size(98, 17);
            this.lblSentence.TabIndex = 0;
            this.lblSentence.Text = "Sentence Count";
            // 
            // lblWord
            // 
            this.lblWord.AutoSize = true;
            this.lblWord.Location = new System.Drawing.Point(6, 67);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(78, 17);
            this.lblWord.TabIndex = 1;
            this.lblWord.Text = "Word Count";
            this.lblWord.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblUnique
            // 
            this.lblUnique.AutoSize = true;
            this.lblUnique.Location = new System.Drawing.Point(6, 107);
            this.lblUnique.Name = "lblUnique";
            this.lblUnique.Size = new System.Drawing.Size(91, 17);
            this.lblUnique.TabIndex = 2;
            this.lblUnique.Text = "Unique Words";
            // 
            // lblTwo
            // 
            this.lblTwo.AutoSize = true;
            this.lblTwo.Location = new System.Drawing.Point(6, 146);
            this.lblTwo.Name = "lblTwo";
            this.lblTwo.Size = new System.Drawing.Size(100, 17);
            this.lblTwo.TabIndex = 3;
            this.lblTwo.Text = "Two-Word Pairs";
            // 
            // lblCharacter
            // 
            this.lblCharacter.AutoSize = true;
            this.lblCharacter.Location = new System.Drawing.Point(6, 182);
            this.lblCharacter.Name = "lblCharacter";
            this.lblCharacter.Size = new System.Drawing.Size(102, 17);
            this.lblCharacter.TabIndex = 4;
            this.lblCharacter.Text = "Character Count";
            // 
            // lblAvgWord
            // 
            this.lblAvgWord.AutoSize = true;
            this.lblAvgWord.Location = new System.Drawing.Point(6, 221);
            this.lblAvgWord.Name = "lblAvgWord";
            this.lblAvgWord.Size = new System.Drawing.Size(109, 17);
            this.lblAvgWord.TabIndex = 5;
            this.lblAvgWord.Text = "Avg Word Length";
            // 
            // lblAvgUnique
            // 
            this.lblAvgUnique.AutoSize = true;
            this.lblAvgUnique.Location = new System.Drawing.Point(6, 257);
            this.lblAvgUnique.Name = "lblAvgUnique";
            this.lblAvgUnique.Size = new System.Drawing.Size(118, 17);
            this.lblAvgUnique.TabIndex = 6;
            this.lblAvgUnique.Text = "Avg Unique Length";
            // 
            // txtSentence
            // 
            this.txtSentence.Location = new System.Drawing.Point(201, 30);
            this.txtSentence.Name = "txtSentence";
            this.txtSentence.Size = new System.Drawing.Size(100, 25);
            this.txtSentence.TabIndex = 7;
            // 
            // txtWord
            // 
            this.txtWord.Location = new System.Drawing.Point(201, 67);
            this.txtWord.Name = "txtWord";
            this.txtWord.Size = new System.Drawing.Size(100, 25);
            this.txtWord.TabIndex = 8;
            // 
            // txtUnique
            // 
            this.txtUnique.Location = new System.Drawing.Point(201, 104);
            this.txtUnique.Name = "txtUnique";
            this.txtUnique.Size = new System.Drawing.Size(100, 25);
            this.txtUnique.TabIndex = 9;
            // 
            // txtTwo
            // 
            this.txtTwo.Location = new System.Drawing.Point(201, 141);
            this.txtTwo.Name = "txtTwo";
            this.txtTwo.Size = new System.Drawing.Size(100, 25);
            this.txtTwo.TabIndex = 10;
            // 
            // txtCharacter
            // 
            this.txtCharacter.Location = new System.Drawing.Point(201, 178);
            this.txtCharacter.Name = "txtCharacter";
            this.txtCharacter.Size = new System.Drawing.Size(100, 25);
            this.txtCharacter.TabIndex = 11;
            // 
            // txtAvgWord
            // 
            this.txtAvgWord.Location = new System.Drawing.Point(201, 215);
            this.txtAvgWord.Name = "txtAvgWord";
            this.txtAvgWord.Size = new System.Drawing.Size(100, 25);
            this.txtAvgWord.TabIndex = 12;
            // 
            // txtAvgUnique
            // 
            this.txtAvgUnique.Location = new System.Drawing.Point(201, 252);
            this.txtAvgUnique.Name = "txtAvgUnique";
            this.txtAvgUnique.Size = new System.Drawing.Size(100, 25);
            this.txtAvgUnique.TabIndex = 13;
            // 
            // btnProcess
            // 
            this.btnProcess.BackColor = System.Drawing.Color.Tomato;
            this.btnProcess.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcess.Location = new System.Drawing.Point(41, 544);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(75, 30);
            this.btnProcess.TabIndex = 6;
            this.btnProcess.Text = "&Process";
            this.btnProcess.UseVisualStyleBackColor = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Tomato;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(41, 589);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Tomato;
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(41, 634);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // chartFrequency
            // 
            chartArea2.Name = "ChartArea1";
            this.chartFrequency.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartFrequency.Legends.Add(legend2);
            this.chartFrequency.Location = new System.Drawing.Point(389, 40);
            this.chartFrequency.Name = "chartFrequency";
            this.chartFrequency.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Light;
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartFrequency.Series.Add(series2);
            this.chartFrequency.Size = new System.Drawing.Size(300, 310);
            this.chartFrequency.TabIndex = 9;
            this.chartFrequency.Text = "Word Frequency Anlysis";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(715, 711);
            this.Controls.Add(this.chartFrequency);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.chkFrequency);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.WordList);
            this.Controls.Add(this.txtInput);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prcessor";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFrequency)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.ListBox WordList;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdoShowTwoWord;
        private System.Windows.Forms.RadioButton rdoShowUniqueWordList;
        private System.Windows.Forms.RadioButton rdoShowWordList;
        private System.Windows.Forms.Label lblAvgUnique;
        private System.Windows.Forms.Label lblAvgWord;
        private System.Windows.Forms.Label lblCharacter;
        private System.Windows.Forms.Label lblTwo;
        private System.Windows.Forms.Label lblUnique;
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.Label lblSentence;
        private System.Windows.Forms.CheckBox chkFrequency;
        private System.Windows.Forms.TextBox txtAvgUnique;
        private System.Windows.Forms.TextBox txtAvgWord;
        private System.Windows.Forms.TextBox txtCharacter;
        private System.Windows.Forms.TextBox txtTwo;
        private System.Windows.Forms.TextBox txtUnique;
        private System.Windows.Forms.TextBox txtWord;
        private System.Windows.Forms.TextBox txtSentence;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFrequency;
    }
}

