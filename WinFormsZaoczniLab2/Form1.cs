using WinFormsZaoczniLab2.Models;

namespace WinFormsZaoczniLab2
{
    public partial class Form1 : Form
    {

        private Student _student;

        private List<Student> _students = new();
        //private List<Student> _students = new List<Student>();

        public Form1()
        {
            InitializeComponent();
            //button1.Click += new System.EventHandler(label1_Click);
            //_students = new List<Student>();

        }

        private void buttonOK_Click(object sender, EventArgs e)
        {


            //var p1 = new Person();

            //p1.Name = textBoxName.Text;
            ////p1.Name2 = textBoxName.Text; 

            //string txt = "Mama";
            //labelStatus.Text = $"Wprowadzono imie: {p1.Name} ," +
            //    $" data urodzenia: {dateTimeDateBirth.Value.ToLongDateString()}," +
            //    $"  wyswietlona data w podstawowy sposob: {dateTimeDateBirth.Value}";
            ////string txt2 = "asdas " + txt + " asdjkas ";
            ///
            string text = "";
            //foreach (var item in _students)
            //{
            //    if (item.Height > 20)
            //    {
            //        text += item.Name;

            //    }
            //}

            //_students
            //    .Where(item => item.Height > 20)
            //    .ToList()
            //    .ForEach(item => text += item.Name);

            using (var context = new StudntsContext())
            {
                context.Students
                    .Where(item => item.Height > 20)
                    .Select(item => new PersonDTO() {
                        Name= item.Name + item.Surname, 
                        Height = item.Height,
                        FinalMarkValue = item.FinalMark.Value
                    })
                    .ToList()
                    .ForEach(item => text += " " +item.FinalMarkValue);
            }

            labelStatus.Text = text;



        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            var s1 = new Student()
            {
                Name = textBoxName.Text,
                Surname = textBoxSurname.Text,
                DateBirth = dateTimeDateBirth.Value,
                Height = (int)numericUpDownHeight.Value,
                FinalMark = new Mark() { Value = (int)numericUpDownMark.Value },
                IndexNumber = textBoxIndexNumber.Text,
            };
            //s1.Name = textBoxName.Text;


            //List<Student> _students = new List<Student>();
            //_students.Add(s1);


            using (var context = new StudntsContext())
            {
                context.Students.Add(s1);
                context.SaveChanges();
            }





            labelStatus.Text = s1.ShowInfo;

        }

    }
}
