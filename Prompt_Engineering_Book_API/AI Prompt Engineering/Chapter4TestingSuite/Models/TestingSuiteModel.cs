namespace Chapter4TestingSuite.Models
{
    // Models/TestResult.cs
    public class TestResult
    {
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public string ActualOutput { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public TimeSpan ExecutionTime { get; set; }
    }

    // Models/TestSuiteResult.cs
    public class TestSuiteResult
    {
        public DateTime RunDate { get; set; } = DateTime.UtcNow;
        public List<TestResult> TestResults { get; set; } = new();
        public int TotalTests => TestResults.Count;
        public int PassedTests => TestResults.Count(r => r.Passed);
        public int FailedTests => TestResults.Count(r => !r.Passed);
        public double SuccessRate => TotalTests > 0 ? (double)PassedTests / TotalTests * 100 : 0;
    }

    // Models/TestCase.cs
    public class TestCase
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
    }
}
