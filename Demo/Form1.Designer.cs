
namespace Demo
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
            buttonLoadDbc = new System.Windows.Forms.Button();
            textBoxPath = new System.Windows.Forms.TextBox();
            label1 = new System.Windows.Forms.Label();
            textBoxNodes = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            dataGridViewMsg = new System.Windows.Forms.DataGridView();
            label3 = new System.Windows.Forms.Label();
            dataGridViewSig = new System.Windows.Forms.DataGridView();
            richTextBoxLog = new System.Windows.Forms.RichTextBox();
            label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMsg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSig).BeginInit();
            SuspendLayout();
            // 
            // buttonLoadDbc
            // 
            buttonLoadDbc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            buttonLoadDbc.Location = new System.Drawing.Point(869, 27);
            buttonLoadDbc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            buttonLoadDbc.Name = "buttonLoadDbc";
            buttonLoadDbc.Size = new System.Drawing.Size(129, 33);
            buttonLoadDbc.TabIndex = 0;
            buttonLoadDbc.Text = "Load DBC";
            buttonLoadDbc.UseVisualStyleBackColor = true;
            buttonLoadDbc.Click += buttonLoadDbc_Click;
            // 
            // textBoxPath
            // 
            textBoxPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBoxPath.Location = new System.Drawing.Point(14, 28);
            textBoxPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            textBoxPath.Name = "textBoxPath";
            textBoxPath.Size = new System.Drawing.Size(845, 27);
            textBoxPath.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(13, 75);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(55, 20);
            label1.TabIndex = 3;
            label1.Text = "Nodes:";
            // 
            // textBoxNodes
            // 
            textBoxNodes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBoxNodes.Location = new System.Drawing.Point(13, 99);
            textBoxNodes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            textBoxNodes.Name = "textBoxNodes";
            textBoxNodes.Size = new System.Drawing.Size(983, 27);
            textBoxNodes.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(13, 145);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(76, 20);
            label2.TabIndex = 5;
            label2.Text = "Messages:";
            // 
            // dataGridViewMsg
            // 
            dataGridViewMsg.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dataGridViewMsg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMsg.Location = new System.Drawing.Point(13, 171);
            dataGridViewMsg.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dataGridViewMsg.Name = "dataGridViewMsg";
            dataGridViewMsg.RowHeadersWidth = 51;
            dataGridViewMsg.RowTemplate.Height = 25;
            dataGridViewMsg.Size = new System.Drawing.Size(984, 168);
            dataGridViewMsg.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(13, 348);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(59, 20);
            label3.TabIndex = 7;
            label3.Text = "Signals:";
            // 
            // dataGridViewSig
            // 
            dataGridViewSig.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dataGridViewSig.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSig.Location = new System.Drawing.Point(13, 372);
            dataGridViewSig.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            dataGridViewSig.Name = "dataGridViewSig";
            dataGridViewSig.RowHeadersWidth = 51;
            dataGridViewSig.RowTemplate.Height = 25;
            dataGridViewSig.Size = new System.Drawing.Size(984, 391);
            dataGridViewSig.TabIndex = 8;
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            richTextBoxLog.Location = new System.Drawing.Point(12, 805);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.Size = new System.Drawing.Size(982, 153);
            richTextBoxLog.TabIndex = 10;
            richTextBoxLog.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(15, 782);
            label4.Name = "labelLog";
            label4.Size = new System.Drawing.Size(37, 20);
            label4.TabIndex = 11;
            label4.Text = "Log:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1010, 971);
            Controls.Add(label4);
            Controls.Add(richTextBoxLog);
            Controls.Add(dataGridViewSig);
            Controls.Add(label3);
            Controls.Add(dataGridViewMsg);
            Controls.Add(label2);
            Controls.Add(textBoxNodes);
            Controls.Add(label1);
            Controls.Add(textBoxPath);
            Controls.Add(buttonLoadDbc);
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMsg).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSig).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonLoadDbc;
        private System.Windows.Forms.TextBox textBoxPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxNodes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridViewMsg;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridViewSig;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
        private System.Windows.Forms.Label label4;
    }
}

