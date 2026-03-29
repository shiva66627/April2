namespace Student_filtering_system
{
    class Student
    {
        public int Marks;
        public int Age;
        public String Name;
        public Student(int Marks,int Age,String Name)
        {
            this.Marks = Marks;
            this.Age = Age;
            this.Name = Name;
        } 

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> st = new List<Student>()
            {
                new Student(15,22,"shiva"),
                new Student(16,19,"chava"),
                new Student(76,09,"shivaji"),
                new Student(89,1,"Anaji"),
                new Student(11,32,"shambaji"),
                new Student(19,100,"yuvaraj")
            };
            Predicate<Student> marksabove60 = s => s.Marks > 60;
            Predicate<Student> Agebelow18 = s => s.Age < 18;
            Predicate<Student> nameStartswithA = s => s.Name.StartsWith("A");
            var highmarks = st.FindAll(marksabove60);
            var Age = st.FindAll(Agebelow18);
            var names = st.FindAll(nameStartswithA);
            Console.WriteLine("------Students with marks above 60 :------");
            foreach(var s in highmarks)
            {
                Console.WriteLine(s.Name);
            }
            Console.WriteLine("-------Students with Age above 18 :-----");
            foreach (var s in Age)
            {
                Console.WriteLine(s.Name);
            }
            Console.WriteLine("----Students with name Starts with A :--------");
            foreach (var s in names)
            {
                Console.WriteLine(s.Name);
            }

            Console.WriteLine("Students having marks marks>60"+st.Exists(marksabove60));
            Console.WriteLine("Students having age less than 18" + st.Exists(Agebelow18));
            Console.WriteLine("Students with names starts with A" + st.Exists(nameStartswithA));



        }
    }
}
