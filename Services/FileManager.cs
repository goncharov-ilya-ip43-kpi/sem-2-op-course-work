namespace SLAE.Services {
    public class FileService {
        private Matrix coef;
        private Matrix consts;
        private AlgorithmData data;
        public FileService(Matrix coef, Matrix consts, AlgorithmData data) {
            this.coef = coef;
            this.consts = consts;
            this.data = data;
        }

        private string GetString() {
            string answer = "";
            answer += "Matrix of coefficients (A):\n";
            answer += coef.ToString() + "\n";
            answer += "---------------------------------------------------------\n";
            answer += "Matrix of constants (B):\n";
            answer += consts.ToString() + "\n";
            answer += "---------------------------------------------------------\n";
            answer += "Resulting Matrix (X):\n";
            answer += data.result.ToString() + "\n";
            answer += "---------------------------------------------------------\n";
            answer += $"Total time of algorithm is {data.Time.ElapsedMilliseconds} ms\n";
            answer += $"Total quantity of comparisons is {data.Comparisons}\n";
            answer += $"Total quantity of iterations is {data.IterationsQuantity}\n";
            answer += $"All iterations list (to {data.MaxIterations}):\n";
            for (int i = 0; i < data.IterationsList.Count; i++) answer += $"{i+1}: {data.IterationsList[i]}\n";
            return answer;
        }

        public void Save(string path) {
            using (StreamWriter writer = new StreamWriter(path)) writer.Write(GetString());
        }
    }
}