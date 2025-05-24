using SLAE.Utils;

namespace SLAE.Services {
    public class FileService {
        private SlaeData _data;
        public FileService(SlaeData data) {
            _data = data;
        }

        private string BuildReportString() {
            string answer = "";
            answer += "Matrix of coefficients (A):\n";
            answer += _data.Input.Coefs.ToString(_data.Input.Accuracy) + "\n";
            answer += "---------------------------------------------------------\n";
            answer += "Matrix of constants (B):\n";
            answer += _data.Input.Consts.ToString(_data.Input.Accuracy) + "\n";
            answer += "---------------------------------------------------------\n";
            answer += "Resulting Matrix (X):\n";
            answer += _data.Output.Roots.ToString(_data.Input.Accuracy) + "\n";
            answer += "---------------------------------------------------------\n";
            answer += $"Chosen method is {StringUtils.GetMethodNameByValue(_data.Input.Method)}\n";
            answer += $"Total time of algorithm is {_data.Output.Time.TotalMilliseconds.ToString("G")} ms\n";
            answer += $"Total quantity of iterations is {_data.Output.Iterations}\n";
            answer += $"Total quantity of comparisons is {_data.Output.Comparisons}";
            return answer;
        }

        public void Save(string filePath) {
            using (StreamWriter writer = new StreamWriter(filePath)) writer.Write(BuildReportString());
        }
    }
}