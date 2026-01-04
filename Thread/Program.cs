namespace Thread
{
    public class Program
    {
        static List<Student>GetStudentData() =>
            Enumerable.Range(1, 10).Select(i => new Student
            {
                Id = i,
                Name = $"Student - {i}"
            }).ToList();

        static async Task<int>ProcessStudentAsync(Student student)
        {
            await Task.Delay(100);
            Console.WriteLine($"Processing data for {student.Name}");
            return student.Id * 2;

        }
        static async Task Main()
        {
            var students = GetStudentData();
            var results = await Task.WhenAll(students.Select(ProcessStudentAsync));
            Console.WriteLine($"Total processed data: {results.Sum()}");
        }
    }
}
