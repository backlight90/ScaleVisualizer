using System.Numerics;

namespace ScaleVisualizer
{
    public partial class Form1 : Form
    {
        List<string> notes = new List<string>
        {
            "A", "A# / Bb", "B", "C", "C# / Db", "D", "D# / Eb", "E", "F", "F# / Gb",
            "G", "G# / Ab"
        };

        public Form1()
        {
            InitializeComponent();
            Btn_Calculate.Click += Btn_Calculate_Click; 
        }

        private void Btn_Calculate_Click(object? sender, EventArgs e)
        {
           try
            {
                if (Cbb_Tonic.SelectedIndex == -1 || Cbb_Scale.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select to its fullest");
                    return;
                }

                string tonic = Cbb_Tonic.SelectedItem.ToString();
                int scale = Cbb_Scale.SelectedIndex;

                List<string> res = getResultList(tonic, scale);

                Lbl_Result.Text = "Result: ";

                foreach(string s in res) 
                {
                    Lbl_Result.Text += s + " ";
                } 
            }

            catch { }
        }

        private int getIdx(string tonic)
        {
            for (int i = 0; i < notes.Count; i++) 
            {
                if (notes[i] == tonic)
                    return i;
            } 
            return -1;
        }

        private List<string> getResultList(string tonic, int scale)
        {
            List<string> res = new List<string> {tonic};
            int idx = getIdx(tonic);
            List<int> steps;

            if (scale == 0 || scale == 1) //major / minor
            {
                if (scale == 0) //major
                    steps = new List<int> { 2, 2, 1, 2, 2, 2 };

                else //minor
                    steps = new List<int> { 2, 1, 2, 2, 1, 2 };

                for (int i = 0; i < 6; i++)
                {
                    idx = (idx + steps[i]) % 12;
                    res.Add(notes[idx]);
                }    
            }

            else 
            {
                if (scale == 2) //major pentatonic
                    steps = new List<int> { 2, 2, 3, 2 };

                else //minor pentatonic
                    steps = new List<int> { 3, 2, 2, 3 };

                for (int i = 0; i < 4; i++)
                {
                    idx = (idx + steps[i]) % 12;
                    res.Add(notes[idx]);
                }
            }

            return res;
        }
    }
}
