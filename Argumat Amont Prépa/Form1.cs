using Microsoft.Office.Interop.Excel;
using System;
using System.Windows;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.NetworkInformation;
using System.Threading;
using System.Reflection;
using System.Media;
using System.Runtime.Remoting.Lifetime;
using System.Web;
using System.Collections.Generic;
using System.Security.Policy;
using System.Runtime.Remoting.Contexts;

namespace Argumat_Amont_Prépa
{
    public partial class Form1 : Form
    {
        int recordCount;
        int counter;
        string filename;
        string cheminComplet;
        string nomDossier;
        //string pathes = "C:\\Users\\moumo\\Desktop\\Steco Excel(ence)\\Bibliothequ"; // path de la bibliothèque Argumat
        //string pathes = "C:\\Users\\moumo\\Desktop\\Test Argumat\\Test\\Bibliothèque";
        // string pathes = "C:\\Users\\moumo\\Desktop\\0 ----- TEST\\Bibliothèque";
        //string pathes = @"O:\3_Standards_Clients\Argumat\Bibliotheque"; // l'adresse de la bibliothèque, à changer ou à ajouter si besoin
        string pathes;
        string resultatPDF;
        string resultatDXF;
        string[] nomduDXF;
        string[] nomduPDF;
        string[] resultat;
        string ouilvaPDF;
        string ouilvaDXF;
        int nombredossier;
        int nombrePDF;
        int nombreDXF;
        int nombreligne;

        public Form1()
        {
            InitializeComponent();
            colonne.SelectedIndex = 1;
            DXF.SelectedIndex = 1;
            PDF.SelectedIndex = 1;
            


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            readExcel();
        }

        public static int GetTableRows(string fileName)
        {
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();

            var xlWorkbook = xlApp.Workbooks.Open(@fileName);

            Microsoft.Office.Interop.Excel._Worksheet xlWorksheet = xlWorkbook.Sheets[1];
            Microsoft.Office.Interop.Excel.Range xlRange = xlWorksheet.UsedRange;
            int rowCount = xlRange.Rows.Count;
            return rowCount;
        }

        public void killprocess()
        {

            Process[] prc = Process.GetProcesses();

            for (int i = 0, loopTo = prc.Length - 1; i <= loopTo; i++)
            {
                if (prc[i].ProcessName == "EXCEL")
                {
                    prc[i].Kill();
                }
            }
            return;
        }

        private void readExcel()
        {
            OFD1.Filter = "Données|*.xlsx||*.xls";
            OFD1.FileName = "";
            OFD1.Title = "Chargement du doc Excel";
            OFD1.ShowDialog();
            if (OFD1.FileName != "")
            {
                killprocess();
                StreamReader sr = new StreamReader(OFD1.FileName);
                infonomenclature.ForeColor = Color.Green;
                infonomenclature.Text = Path.GetFileName(OFD1.FileName);
                sr.Close();
                ouvrirdossier.Enabled = true;
                ouvrirnomenclature.Enabled = true;
                return;
            }
            else
            {
                return;
            }
        }

        private void ouvrirdossier_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folder = new FolderBrowserDialog())
            {
                if (infonomenclature.Text != "")
                {
                    // Restaurer le dernier chemin utilisé si disponible
                    if (!string.IsNullOrEmpty(cheminComplet) && Directory.Exists(cheminComplet))
                    {
                        folder.SelectedPath = cheminComplet;
                    }

                    if (folder.ShowDialog() == DialogResult.OK)
                    {
                        infodossier.ForeColor = Color.Green;
                        cheminComplet = folder.SelectedPath;
                        nomDossier = new DirectoryInfo(cheminComplet).Name;
                        infodossier.Text = nomDossier;
                        dispatcher.Enabled = true;
                    }
                }
            }

            if (infonomenclature.Text == "en attente...")
            {
                string message = "Choisis une nomenclature en 1-.";
                string title = "Erreur";
                MessageBox.Show(message, title);
            }
        }


        private void dispatcher_Click(object sender, EventArgs e)
        {
            pathes = BiblioAdresse.Text; 
            StreamReader sr = new StreamReader(OFD1.FileName);
            string filePath = Path.GetFullPath(OFD1.FileName);
            int nombredeligne = GetTableRows(filePath); //recherche du nombre de lignes
            recordCount = nombredeligne; //nombre de lignes/cellules à dumper
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application(); // pour travailler Excel
            Workbook wb; // adresse du document Excel
            Worksheet ws; // page du document Excel
            wb = excel.Workbooks.Open(filePath);
            ws = wb.Worksheets[1]; // feuille 1 
            nombredossier = 0;
            nombreDXF = 0;
            nombrePDF = 0;
            nombreligne = 0;
            int counter = 1;

            while (counter <= recordCount)
            {
                Range cell = ws.Range[colonne.Text + counter];
                Range cellDXF = ws.Range[DXF.Text + counter];
                Range cellPDF = ws.Range[PDF.Text + counter];
                nombreligne = nombreligne + 1;

                // Vérification que la cellule principale (cell) contient une valeur non vide
                if (cell != null && cell.Value != null && cell.Value.ToString() != "")
                {
                    string valeurCell = cell.Value.ToString();

                    // Si on atteint une ligne de séparation, on arrête la boucle
                    if (valeurCell == "-----")
                        return;

                    // Si la valeur a une longueur suffisante, on extrait les 6 derniers caractères
                    if (valeurCell.Length >= 6)
                    {
                        valeurCell = valeurCell.Substring(valeurCell.Length - 6, 6);

                        // Nettoyage des caractères non conformes
                        string valeurCellNettoyee = string.Concat(valeurCell.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));

                        string dossierCible = Path.Combine(pathes, valeurCellNettoyee);

                        // === Partie DXF ===
                        if (cellDXF != null && cellDXF.Value != null && cellDXF.Value.ToString().Length >= 10)
                        {
                            string nomDXF = cellDXF.Value.ToString();
                            string[] fichiersDXF = Directory.GetFiles(cheminComplet, nomDXF, SearchOption.AllDirectories);

                            if (fichiersDXF.Length > 0)
                            {
                                string sourceDXF = fichiersDXF[0];
                                string destinationDXF = Path.Combine(dossierCible, nomDXF);

                                if (!Directory.Exists(dossierCible))
                                {
                                    Directory.CreateDirectory(dossierCible);
                                    nombredossier = nombredossier + 1;
                                }

                                File.Copy(sourceDXF, destinationDXF, true);
                                nombreDXF = nombreDXF + 1;
                            }
                        }

                        // === Partie PDF ===
                        if (cellPDF != null && cellPDF.Value != null && cellPDF.Value.ToString().Length >= 10)
                        {
                            string nomPDF = cellPDF.Value.ToString();
                            string[] fichiersPDF = Directory.GetFiles(cheminComplet, nomPDF, SearchOption.AllDirectories);

                            if (fichiersPDF.Length > 0)
                            {
                                string sourcePDF = fichiersPDF[0];
                                string destinationPDF = Path.Combine(dossierCible, nomPDF);

                                if (!Directory.Exists(dossierCible))
                                {  
                                    Directory.CreateDirectory(dossierCible);
                                nombredossier = nombredossier + 1;
                                  }

                                File.Copy(sourcePDF, destinationPDF, true);
                                nombrePDF = nombrePDF + 1;
                            }
                        }
                    }
                }
                infodispatcher.ForeColor = Color.Green;
                infodispatcher.Text = "Nombre de lignes traitées : " + nombreligne + "\nNombre de nouveaux dossiers en bibliothèque : " + nombredossier + "\nNombre de PDF clients placés en bibliothèque : " + nombrePDF + "\nNombre de DXF clients placés en bibliothèque : " + nombreDXF;

                counter++; // Incrémentation de la ligne
            }
            if (counter >= recordCount)
            { }
            stopWatch.Stop();
            TimeSpan ts = stopWatch.Elapsed;
            string elapsedTime = String.Format("{0:00}min {1:00}s", ts.Minutes, ts.Seconds); //définition du chrono
            MessageBox.Show("PDF et DXF déplacés en :\n" + elapsedTime, "Argumat Prépa, Amont");
            infodispatcher.ForeColor = Color.Green;
            infodispatcher.Text = "Nombre de lignes traitées : " + nombreligne + "\nNombre de nouveaux dossiers en bibliothèque : " + nombredossier + "\nNombre de PDF clients placés en bibliothèque : " + nombrePDF + "\nNombre de DXF clients placés en bibliothèque : " + nombreDXF;
        }

        private void infodossier_Click(object sender, EventArgs e)
        {

        }
    }


        
                    
        }


    

