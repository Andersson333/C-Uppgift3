namespace L0002B_uppgift3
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            buttonOK = new Button();
            buttonAvsluta = new Button();
            lblFörnamninput = new Label();
            lblEfternamninput = new Label();
            lblPersonnummerinput = new Label();
            label4 = new Label();
            label5 = new Label();
            grpResultat = new GroupBox();
            lblFörnamn = new Label();
            lblEfternamn = new Label();
            lblPersonnummer = new Label();
            lblKön = new Label();
            grpResultat.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(246, 106);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(246, 160);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(246, 209);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 2;
            // 
            // buttonOK
            // 
            buttonOK.Location = new Point(257, 253);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(75, 23);
            buttonOK.TabIndex = 3;
            buttonOK.Text = "Ok";
            buttonOK.UseVisualStyleBackColor = true;
            // 
            // buttonAvsluta
            // 
            buttonAvsluta.Location = new Point(257, 291);
            buttonAvsluta.Name = "buttonAvsluta";
            buttonAvsluta.Size = new Size(75, 23);
            buttonAvsluta.TabIndex = 4;
            buttonAvsluta.Text = "Avsluta";
            buttonAvsluta.UseVisualStyleBackColor = true;
            // 
            // lblFörnamninput
            // 
            lblFörnamninput.AutoSize = true;
            lblFörnamninput.Location = new Point(173, 106);
            lblFörnamninput.Name = "lblFörnamninput";
            lblFörnamninput.Size = new Size(58, 15);
            lblFörnamninput.TabIndex = 5;
            lblFörnamninput.Text = "Förnamn:";
            // 
            // lblEfternamninput
            // 
            lblEfternamninput.AutoSize = true;
            lblEfternamninput.Location = new Point(173, 160);
            lblEfternamninput.Name = "lblEfternamninput";
            lblEfternamninput.Size = new Size(65, 15);
            lblEfternamninput.TabIndex = 6;
            lblEfternamninput.Text = "Efternamn:";
            // 
            // lblPersonnummerinput
            // 
            lblPersonnummerinput.AutoSize = true;
            lblPersonnummerinput.Location = new Point(173, 209);
            lblPersonnummerinput.Name = "lblPersonnummerinput";
            lblPersonnummerinput.Size = new Size(57, 15);
            lblPersonnummerinput.TabIndex = 7;
            lblPersonnummerinput.Text = "Personnr:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 19F);
            label4.ForeColor = Color.Crimson;
            label4.Location = new Point(216, 9);
            label4.Name = "label4";
            label4.Size = new Size(156, 36);
            label4.TabIndex = 8;
            label4.Text = "Välkommen!";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.No;
            label5.Location = new Point(207, 45);
            label5.Name = "label5";
            label5.Size = new Size(180, 15);
            label5.TabIndex = 9;
            label5.Text = "Ange namn och personnummer:";
            // 
            // grpResultat
            // 
            grpResultat.Controls.Add(lblKön);
            grpResultat.Controls.Add(lblPersonnummer);
            grpResultat.Controls.Add(lblEfternamn);
            grpResultat.Controls.Add(lblFörnamn);
            grpResultat.Location = new Point(426, 124);
            grpResultat.Name = "grpResultat";
            grpResultat.Size = new Size(200, 100);
            grpResultat.TabIndex = 10;
            grpResultat.TabStop = false;
            grpResultat.Text = "Resultat:";
            // 
            // lblFörnamn
            // 
            lblFörnamn.AutoSize = true;
            lblFörnamn.Location = new Point(6, 19);
            lblFörnamn.Name = "lblFörnamn";
            lblFörnamn.Size = new Size(58, 15);
            lblFörnamn.TabIndex = 0;
            lblFörnamn.Text = "Förnamn:";
            // 
            // lblEfternamn
            // 
            lblEfternamn.AutoSize = true;
            lblEfternamn.Location = new Point(6, 39);
            lblEfternamn.Name = "lblEfternamn";
            lblEfternamn.Size = new Size(65, 15);
            lblEfternamn.TabIndex = 1;
            lblEfternamn.Text = "Efternamn:";
            // 
            // lblPersonnummer
            // 
            lblPersonnummer.AutoSize = true;
            lblPersonnummer.Location = new Point(6, 58);
            lblPersonnummer.Name = "lblPersonnummer";
            lblPersonnummer.Size = new Size(92, 15);
            lblPersonnummer.TabIndex = 2;
            lblPersonnummer.Text = "Personnummer:";
            // 
            // lblKön
            // 
            lblKön.AutoSize = true;
            lblKön.Location = new Point(6, 82);
            lblKön.Name = "lblKön";
            lblKön.Size = new Size(28, 15);
            lblKön.TabIndex = 3;
            lblKön.Text = "Kön";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpResultat);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblPersonnummerinput);
            Controls.Add(lblEfternamninput);
            Controls.Add(lblFörnamninput);
            Controls.Add(buttonAvsluta);
            Controls.Add(buttonOK);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            grpResultat.ResumeLayout(false);
            grpResultat.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button buttonOK;
        private Button buttonAvsluta;
        private Label lblFörnamninput;
        private Label lblEfternamninput;
        private Label lblPersonnummerinput;
        private Label label4;
        private Label label5;
        private GroupBox grpResultat;
        private Label lblKön;
        private Label lblPersonnummer;
        private Label lblEfternamn;
        private Label lblFörnamn;
    }
}
