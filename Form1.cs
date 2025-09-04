using System;
using System.Windows.Forms;

namespace L0002B_uppgift3
{
    /// <summary>
    /// Huvudformulär för personregistrering
    /// Hanterar inmatning av personuppgifter och validering av personnummer
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Konstruktor som initierar formuläret och sätter upp meny och händelsehanterare
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            SetupMenu();
            SetupEventHandlers();
        }

        /// <summary>
        /// Skapar och konfigurerar programmets menyrad
        /// </summary>
        private void SetupMenu()
        {
            // Skapa huvudmenyn
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Arkiv");
            ToolStripMenuItem registerItem = new ToolStripMenuItem("Registrera person", null, RegisterPerson_Click);
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Avsluta", null, Exit_Click);

            // Lägg till menyalternativ
            fileMenu.DropDownItems.Add(registerItem);
            fileMenu.DropDownItems.Add(exitItem);
            menuStrip.Items.Add(fileMenu);

            // Koppla menyn till formuläret
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        /// <summary>
        /// Konfigurerar händelsehanterare för knappar
        /// </summary>
        private void SetupEventHandlers()
        {
            buttonOK.Click += ButtonOK_Click;
            buttonAvsluta.Click += Exit_Click;
        }

        /// <summary>
        /// Hanterar klick på OK-knappen
        /// </summary>
        private void ButtonOK_Click(object sender, EventArgs e)
        {
            ValidateAndDisplayResult();
        }

        /// <summary>
        /// Validerar inmatad information och visar resultatet
        /// Kontrollerar att alla fält är ifyllda och att personnumret är giltigt
        /// </summary>
        private void ValidateAndDisplayResult()
        {
            // Skapa person-objekt med inmatad data
            Person person = new Person
            {
                Förnamn = textBox1.Text.Trim(),
                Efternamn = textBox2.Text.Trim(),
                Personnummer = textBox3.Text.Trim()
            };

            // Kontrollera att alla fält är ifyllda
            if (string.IsNullOrWhiteSpace(person.Förnamn) || 
                string.IsNullOrWhiteSpace(person.Efternamn) || 
                string.IsNullOrWhiteSpace(person.Personnummer))
            {
                MessageBox.Show("Alla fält måste fyllas i!", "Fel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validera personnummer och bestäm kön
            bool isValid = person.ValidatePersonnummer();
            string gender = person.GetGender();

            // Uppdatera resultatlabels
            lblFörnamn.Text = "Förnamn: " + person.Förnamn;
            lblEfternamn.Text = "Efternamn: " + person.Efternamn;
            lblPersonnummer.Text = "Personnummer: " + (isValid ? person.Personnummer : "Felaktigt");
            lblKön.Text = "Kön: " + (isValid ? gender : "-");
        }

        /// <summary>
        /// Hanterar klick på "Registrera person" i menyn
        /// Återställer formuläret för ny inmatning
        /// </summary>
        private void RegisterPerson_Click(object sender, EventArgs e)
        {
            // Rensa tidigare inmatning och resultat
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            lblFörnamn.Text = "Förnamn:";
            lblEfternamn.Text = "Efternamn:";
            lblPersonnummer.Text = "Personnummer:";
            lblKön.Text = "Kön:";

            // Fokusera formuläret
            this.BringToFront();
        }

        /// <summary>
        /// Hanterar klick på Avsluta-knappen eller menyalternativet
        /// </summary>
        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
