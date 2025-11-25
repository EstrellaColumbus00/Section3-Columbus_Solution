using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Section3_Columbus_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.CancelButton = btnExit;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        public class TextStatsProcessor
        {
            // Regex for words: allows alphanumeric and hyphenated words
            private static readonly Regex WordRegex = new Regex(@"\b[A-Za-z0-9]+(?:-[A-Za-z0-9]+)*\b", RegexOptions.Compiled);

            // Regex for sentence delimiters
            private static readonly Regex SentenceRegex = new Regex(@"[.!?]+", RegexOptions.Compiled);

            public List<string> GetWords(string text)
            {
                return WordRegex.Matches(text)
                                .Cast<Match>()
                                .Select(m => m.Value.ToLowerInvariant())
                                .Where(w => !Regex.IsMatch(w, @"^\d+$")) // exclude pure numbers
                                .ToList();
            }

            public int CountSentences(string text)
            {
                return SentenceRegex.Matches(text).Count;
            }

            public double AverageWordLength(string text)
            {
                List<string> words = GetWords(text);
                return words.Count == 0 ? 0 : words.Average(w => w.Length);
            }

            public double AverageUniqueWordLength(string text)
            {
                List<string> uniqueWords = GetWords(text).Distinct().ToList();
                return uniqueWords.Count == 0 ? 0 : uniqueWords.Average(w => w.Length);
            }

            public Dictionary<string, int> Frequency(IEnumerable<string> words)
            {
                return words.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            }

            public List<string> TwoWordPairs(List<string> words)
            {
                List<string> pairs = new List<string>();
                for (int i = 0; i < words.Count - 1; i++)
                {
                    pairs.Add(words[i] + " " + words[i + 1]);
                }
                return pairs;
            }
        }

      

        private void rdoShowUniqueWordList_CheckedChanged(object sender, EventArgs e)
        {
            // Enable frequency checkbox only when Unique Word List is selected
            chkFrequency.Enabled = rdoShowUniqueWordList.Checked;
            if (!rdoShowUniqueWordList.Checked)
            {
                chkFrequency.Checked = false;
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter text before processing.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var processor = new TextStatsProcessor();
            var words = processor.GetWords(input);
            var uniqueWords = words.Distinct().ToList();
            var pairs = processor.TwoWordPairs(words);

            // Update stats
            txtSentence.Text = processor.CountSentences(input).ToString();
            txtWord.Text = words.Count.ToString();
            txtUnique.Text = uniqueWords.Count.ToString();
            txtTwo.Text = pairs.Count.ToString();
            txtCharacter.Text = input.Length.ToString();
            txtAvgWord.Text = processor.AverageWordLength(input).ToString("F2");
            txtAvgUnique.Text = processor.AverageUniqueWordLength(input).ToString("F2");

            // Update list display based on radio selection
            WordList.Items.Clear();

            if (rdoShowWordList.Checked)
            {
                foreach (var w in words.OrderBy(w => w))
                    WordList.Items.Add(w);
            }
            else if (rdoShowUniqueWordList.Checked)
            {
                if (chkFrequency.Checked)
                {
                    var freq = processor.Frequency(words);
                    foreach (var w in uniqueWords.OrderBy(w => w))
                        WordList.Items.Add($"{w} ({freq[w]})");
                }
                else
                {
                    foreach (var w in uniqueWords.OrderBy(w => w))
                        WordList.Items.Add(w);
                }
            }
            else if (rdoShowTwoWord.Checked)
            {
                foreach (var p in pairs.OrderBy(p => p))
                    WordList.Items.Add(p);
            }

            // Optional: update chart with word frequencies
            if (chkFrequency.Checked)
            {
                UpdateChart(processor.Frequency(words));
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear main input
            txtInput.Text = "";

            // Clear word list output
            WordList.Items.Clear();

            // Reset stats displays
            txtSentence.Text = "0";
            txtWord.Text = "0";
            txtUnique.Text = "0";
            txtTwo.Text = "0";
            txtCharacter.Text = "0";
            txtAvgWord.Text = "0";
            txtAvgUnique.Text = "0";

            // Reset radio buttons
            rdoShowWordList.Checked = true;
            rdoShowUniqueWordList.Checked = false;
            rdoShowTwoWord.Checked = false;

            // Reset frequency checkbox
            chkFrequency.Checked = false;
            chkFrequency.Enabled = false;

            // Clear chart if present
            chartFrequency.Series.Clear(); 
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?",
                                  "Confirm Exit",
                                  MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        
       
        private void UpdateChart(Dictionary<string, int> freq)
        {
            chartFrequency.Series.Clear(); 
            var series = new Series("Word Frequency") 
            {
                ChartType = SeriesChartType.Column 
            };

            foreach (var kvp in freq.OrderByDescending(k => k.Value).Take(10)) // top 10 words
            {
                series.Points.AddXY(kvp.Key, kvp.Value);
            }

            chartFrequency.Series.Add(series); 
        }
    }
        //
       
    }

